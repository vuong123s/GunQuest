using UnityEngine;

/// <summary>
/// Cầu nối đồng bộ trạng thái vũ khí, góc ngắm và sống/chết sang Animator nhân vật nữ (2 tầng: FullBody & UpperBody)
/// mà không làm xáo trộn logic chiến đấu trong PlayerWeapons.
/// </summary>
[DefaultExecutionOrder(100)]
public class FemaleAnimationDriver : MonoBehaviour
{
    [SerializeField] private Animator characterAnimator;
    private PlayerWeapons weapons;
    private PlayerHealth health;
    private PlayerLook look;
    public Animator CharacterAnimator => characterAnimator;

    private void Start()
    {
        weapons = GetComponent<PlayerWeapons>();
        health = GetComponent<PlayerHealth>();
        look = GetComponent<PlayerLook>();
        if (weapons != null) { weapons.Changed += RefreshWeapon; weapons.Attacked += OnAttack; }
        RefreshWeapon();
    }

    /// <summary>Đặt lại Layer thân trên về tư thế Ready và cập nhật cờ loại vũ khí khi đổi slot.</summary>
    private void RefreshWeapon()
    {
        if (characterAnimator == null || weapons == null || weapons.Current == null) return;
        if (characterAnimator.isInitialized && characterAnimator.layerCount > 1)
        {
            characterAnimator.ResetTrigger("Reload");
            characterAnimator.ResetTrigger("Shoot");
            characterAnimator.Play("Ready", 1, 0f);
        }
        characterAnimator.SetBool("IsRifle", weapons.Current.automatic);
        characterAnimator.SetBool("IsMeleeWeapon", weapons.Current.melee);
    }

    /// <summary>Kích hoạt trigger bắn hoặc vung cận chiến khi nhận sự kiện Attacked từ PlayerWeapons.</summary>
    private void OnAttack()
    {
        if (characterAnimator != null && weapons.Current != null)
        {
            if (weapons.Current.melee) characterAnimator.SetTrigger("Melee");
            else characterAnimator.SetTrigger("Shoot");
        }
    }

    private void Update()
    {
        if (characterAnimator == null) return;
        // Điều chỉnh tốc độ phát hoạt ảnh chạy/đi/ngồi theo tư thế hiện tại
        bool dead = health != null && health.IsDead; characterAnimator.SetFloat("MoveRate", characterAnimator.GetBool("IsCrouching") ? 0.5f : characterAnimator.GetBool("IsSprinting") ? 1.35f : 0.85f);
        characterAnimator.SetBool("IsDead", dead);
        // Nếu đang thực hiện hành động toàn thân (tag FullBody) hoặc đã chết thì tắt trọng số Layer 1 để không bị ghi đè tay súng
        var state = characterAnimator.GetCurrentAnimatorStateInfo(0);
        bool action = state.IsTag("FullBody");
        if (characterAnimator.layerCount > 1)
            characterAnimator.SetLayerWeight(1, dead || action ? 0f : 1f);
        // Chuẩn hóa góc ngắm dọc [-85°, +85°] về [-1, +1] cho Blend Tree nâng/hạ tay
        if (look != null) characterAnimator.SetFloat("AimPitch", -look.Pitch / 85f);
    }

    /// <summary>Kích hoạt tùy chọn một trigger hoạt ảnh bổ trợ theo tên (có kiểm tra an toàn trước khi gọi).</summary>
    public void PlayAction(string trigger)
    {
        if (characterAnimator == null || (health != null && health.IsDead)) return;
        foreach (var p in characterAnimator.parameters)
            if (p.name == trigger && p.type == AnimatorControllerParameterType.Trigger)
            { characterAnimator.SetTrigger(trigger); return; }
        Debug.LogWarning("Unknown Female animation trigger: " + trigger, this);
    }

    private void OnDestroy()
    {
        if (weapons != null) { weapons.Changed -= RefreshWeapon; weapons.Attacked -= OnAttack; }
    }
}
