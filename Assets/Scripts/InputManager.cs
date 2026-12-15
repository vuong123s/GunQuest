using UnityEngine;
using UnityEngine.InputSystem;
using InputActions = GunQuest.Input.PlayerInput;

/// <summary>
/// Quản lý đầu vào bàn phím & chuột thông qua Unity New Input System (Action Map OnFoot)
/// và điều phối sang các phân hệ di chuyển, xoay camera, vũ khí và cận chiến.
/// </summary>
[RequireComponent(typeof(PlayerMotor))]
public class InputManager : MonoBehaviour
{
    // Ánh xạ 4 phím số 1–4 tương ứng 4 slot trang bị (Súng lục, Súng trường, Gậy, Bình máu)
    private static readonly Key[] SlotKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

    private InputActions input;
    private InputActions.OnFootActions onFoot;
    private PlayerMotor motor;
    private PlayerLook look;
    private PlayerMelee melee;
    private PlayerWeapons weapons;
    private PlayerHealth health;
    private bool firing;

    public InputActions.OnFootActions OnFoot => onFoot;
    // Chỉ cho phép nhận thao tác khi game đang ở pha chiến đấu (Hunting/Extracting) và nhân vật còn sống
    private bool CanAct => ContractGame.ControlsAllowed && (health == null || !health.IsDead);

    private void Awake()
    {
        input = new InputActions();
        onFoot = input.OnFoot;

        // Vô hiệu hóa binding chuột phải mặc định trên action Melee để tránh đánh cận chiến nhầm (chỉ giữ phím F)
        for (int i = 0; i < onFoot.Melee.bindings.Count; i++)
            if (onFoot.Melee.bindings[i].path == "<Mouse>/rightButton")
                onFoot.Melee.ApplyBindingOverride(i, string.Empty);

        motor = GetComponent<PlayerMotor>();
        look = GetComponentInChildren<PlayerLook>();
        melee = GetComponent<PlayerMelee>();
        weapons = GetComponent<PlayerWeapons>();
        health = GetComponent<PlayerHealth>();

        // Đăng ký các sự kiện hành động theo mô hình Event-Driven
        onFoot.Jump.performed += _ => { if (CanAct) motor.Jump(); };
        onFoot.Crouch.performed += _ => { if (CanAct) motor.Crouch(); };
        onFoot.Sprint.started += _ => { if (CanAct) motor.SetSprinting(true); };
        onFoot.Sprint.canceled += _ => motor.SetSprinting(false);
        onFoot.Melee.performed += _ =>
        {
            if (!CanAct) return;
            // Ngắt trạng thái đang xả súng trước khi tung đòn cận chiến nhanh
            firing = false;
            motor.SetFiring(false);
            if (weapons != null) weapons.QuickMelee();
            else if (melee != null && melee.Attack()) motor.PlayMeleeAnimation();
        };
        onFoot.Reload.performed += _ => { if (CanAct) { firing = false; weapons?.Reload(); } };
        onFoot.Fire.started += _ => SetFiring(true);
        onFoot.Fire.canceled += _ => SetFiring(false);
    }

    private void Update()
    {
        if (!CanAct || weapons == null) return;

        // Đổi slot trang bị trực tiếp bằng phím số 1–4
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            for (int i = 0; i < SlotKeys.Length; i++)
                if (keyboard[SlotKeys[i]].wasPressedThisFrame && weapons.Equip(i)) { SetFiring(false); break; }
        }

        // Cuộn chuột đổi slot vòng tròn (+ Count trước khi chia dư để tránh chỉ số âm khi lùi từ slot 0)
        var mouse = Mouse.current;
        if (mouse != null && weapons.Count > 0)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0.5f) weapons.Equip((weapons.SelectedIndex - 1 + weapons.Count) % weapons.Count);
            else if (scroll < -0.5f) weapons.Equip((weapons.SelectedIndex + 1) % weapons.Count);
        }

        // Súng tự động (Rifle) tiếp tục gọi Attack() mỗi frame khi giữ chuột trái (tốc độ bắn do cooldown khống chế)
        if (firing && weapons.Current != null && weapons.Current.automatic) weapons.Attack();
    }

    // Đồng bộ di chuyển với chu kỳ vật lý cố định
    private void FixedUpdate() { if (CanAct) motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>()); }
    // Xoay góc nhìn ở LateUpdate ngay trước khi PlayerCameraFollow định vị Camera
    private void LateUpdate() { if (CanAct) look?.ProcessLook(onFoot.Look.ReadValue<Vector2>()); }
    private void OnEnable() { if (input != null) onFoot.Enable(); }
    private void OnDisable()
    {
        // Reset toàn bộ trạng thái giữ phím khi mở menu/tạm dừng để tránh kẹt chạy hoặc kẹt bắn
        firing = false;
        motor?.SetFiring(false);
        motor?.SetSprinting(false);
        if (input != null) onFoot.Disable();
    }
    private void OnDestroy() { if (input != null && input.Asset != null) Destroy(input.Asset); }

    /// <summary>Cập nhật trạng thái giữ cò và kích hoạt ngay phát bắn đầu tiên.</summary>
    private void SetFiring(bool value)
    {
        firing = value && CanAct;
        motor.SetFiring(firing && weapons != null && weapons.Current != null && !weapons.Current.melee && !weapons.IsMeleeAttacking);
        if (firing) weapons?.Attack();
    }
}
