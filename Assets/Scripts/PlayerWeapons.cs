using System;
using System.Collections;
using UnityEngine;

/// <summary>Phân loại hành vi của từng slot trong kho đồ 4 ô.</summary>
public enum SlotKind
{
    Gun,
    Melee,
    Consumable
}

/// <summary>
/// Trung tâm quản lý kho đồ 4 slot (Súng lục, Súng trường, Gậy bóng chày, Bình máu),
/// tách bạch băng đạn / đạn dự trữ, xử lý nạp đạn, cận chiến nhanh và hồi máu.
/// </summary>
[RequireComponent(typeof(PlayerShoot), typeof(PlayerMelee), typeof(PlayerMotor))]
public class PlayerWeapons : MonoBehaviour
{
    [Serializable]
    public class Slot
    {
        public string label;
        public GameObject model;
        public Transform muzzle;
        public bool melee;
        public bool automatic;
        public SlotKind kind = SlotKind.Gun;
        public int count = 3;
        public int maxCount = 5;
        public GameObject itemPrefab;
        [Min(1f)] public float damage = 15f;
        [Min(0.05f)] public float cooldown = 0.25f;
        [Min(0.1f)] public float range = 100f;
    }

    [SerializeField] private Slot[] slots = new Slot[0];
    [SerializeField] private int startingSlot;
    private PlayerShoot shoot;
    private PlayerMelee melee;
    private PlayerMotor motor;
    private PlayerHealth health;
    // Lưu độc lập số đạn trong băng và kho đạn dự trữ cho từng slot (không bao giờ lẫn Pistol & Rifle)
    private int[] magazines, reserves;
    private ContractProgress progress = new ContractProgress();
    private Coroutine reloadRoutine;
    private float lastUseTime = -999f;
    private static AudioClip healSound;

    public int SelectedIndex { get; private set; } = -1;
    public int Count => slots.Length;
    public Slot Current => SelectedIndex >= 0 && SelectedIndex < slots.Length ? slots[SelectedIndex] : null;
    public SlotKind CurrentKind => Current != null ? GetKind(Current) : SlotKind.Gun;

    public int Ammo
    {
        get
        {
            if (Current == null) return 0;
            var k = GetKind(Current);
            if (k == SlotKind.Gun) return magazines != null && SelectedIndex < magazines.Length ? magazines[SelectedIndex] : 0;
            return k == SlotKind.Consumable ? Current.count : 0;
        }
    }

    public int Reserve
    {
        get
        {
            if (Current == null) return 0;
            var k = GetKind(Current);
            if (k == SlotKind.Gun) return reserves != null && SelectedIndex < reserves.Length ? reserves[SelectedIndex] : 0;
            return k == SlotKind.Consumable ? Current.maxCount : 0;
        }
    }

    public bool IsReloading { get; private set; }
    public bool IsMeleeAttacking => melee != null && melee.IsAttacking;
    public MeleeAttackTiming CurrentMeleeTiming => MeleeAttackTiming.Bat;
    // Các sự kiện Observer thông báo tới PlayerCameraFollow, FemaleAnimationDriver và ContractUI
    public event Action Changed;
    public event Action Attacked;
    public event Action QuickMeleeStarted;
    public event Action<string, Color> StatusMessage;

    public static SlotKind GetKind(Slot s)
    {
        if (s == null) return SlotKind.Gun;
        if (s.kind != SlotKind.Gun) return s.kind;
        return s.melee ? SlotKind.Melee : SlotKind.Gun;
    }

    public SlotKind GetKind(int index) => (index >= 0 && index < slots.Length) ? GetKind(slots[index]) : SlotKind.Gun;
    public int GetCount(int index) => (index >= 0 && index < slots.Length) ? slots[index].count : 0;
    public string GetLabel(int index) => index >= 0 && index < slots.Length ? slots[index].label : "";

    private void Awake()
    {
        shoot = GetComponent<PlayerShoot>(); melee = GetComponent<PlayerMelee>();
        motor = GetComponent<PlayerMotor>(); health = GetComponent<PlayerHealth>();
        magazines = new int[slots.Length]; reserves = new int[slots.Length];
        progress = ContractProgress.Load();
        ResetAmmo();
    }

    private void Start() { if (slots.Length > 0) Equip(Mathf.Clamp(startingSlot, 0, slots.Length - 1)); }

    /// <summary>Tính sức chứa băng đạn theo cấp nâng cấp: Pistol = 12 + 2*Lv, Rifle = 30 + 5*Lv.</summary>
    public int Capacity(int index)
    {
        if (index < 0 || index >= slots.Length) return 0;
        var k = GetKind(slots[index]);
        if (k == SlotKind.Melee) return 0;
        if (k == SlotKind.Consumable) return slots[index].count;
        return slots[index].automatic ? 30 + progress.magazineLevel * 5 : 12 + progress.magazineLevel * 2;
    }

    private void ResetAmmo()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            var k = GetKind(slots[i]);
            if (k == SlotKind.Gun)
            {
                magazines[i] = Capacity(i);
                reserves[i] = progress != null ? (slots[i].automatic ? progress.rifleAmmoReserve : progress.pistolAmmoReserve) : (slots[i].automatic ? 120 : 60);
            }
            else if (k == SlotKind.Consumable) slots[i].count = progress != null ? progress.healthPotionCount : 3;
            else { magazines[i] = 0; reserves[i] = 0; }
        }
    }

    /// <summary>Nạp lại toàn bộ chỉ số & làm đầy băng đạn khi bắt đầu một màn chơi mới.</summary>
    public void ApplyProgress(ContractProgress value)
    {
        progress = value;
        CancelReload();
        if (melee != null) melee.CancelAttack();
        ResetAmmo();
        if (Current != null) ConfigureCurrent();
        Changed?.Invoke();
    }

    /// <summary>Đồng bộ vật phẩm/nâng cấp vừa mua từ Cửa hàng giữa trận mà không reset đạn đang bắn dở trong băng.</summary>
    public void SyncPurchase(ContractProgress updatedProgress)
    {
        progress = updatedProgress;
        int potionIdx = PotionSlotIndex;
        if (potionIdx >= 0) slots[potionIdx].count = progress.healthPotionCount;

        int pistolIdx = PistolSlotIndex;
        if (pistolIdx >= 0 && reserves != null && pistolIdx < reserves.Length)
            reserves[pistolIdx] = progress.pistolAmmoReserve;

        int rifleIdx = RifleSlotIndex;
        if (rifleIdx >= 0 && reserves != null && rifleIdx < reserves.Length)
            reserves[rifleIdx] = progress.rifleAmmoReserve;

        for (int i = 0; i < slots.Length; i++)
        {
            var k = GetKind(slots[i]);
            if (k == SlotKind.Gun && magazines != null && i < magazines.Length)
            {
                magazines[i] = Mathf.Clamp(magazines[i], 0, Capacity(i));
            }
        }
        if (Current != null) ConfigureCurrent();
        Changed?.Invoke();
    }

    public int PistolSlotIndex
    {
        get
        {
            for (int i = 0; slots != null && i < slots.Length; i++)
                if (slots[i] != null && GetKind(slots[i]) == SlotKind.Gun && !slots[i].automatic) return i;
            return -1;
        }
    }

    public int RifleSlotIndex
    {
        get
        {
            for (int i = 0; slots != null && i < slots.Length; i++)
                if (slots[i] != null && GetKind(slots[i]) == SlotKind.Gun && slots[i].automatic) return i;
            return -1;
        }
    }

    public int PotionSlotIndex
    {
        get
        {
            for (int i = 0; slots != null && i < slots.Length; i++)
                if (slots[i] != null && slots[i].kind == SlotKind.Consumable) return i;
            return -1;
        }
    }

    public int PotionCount => PotionSlotIndex >= 0 ? slots[PotionSlotIndex].count : (progress != null ? progress.healthPotionCount : 0);
    public int PistolReserve
    {
        get
        {
            int idx = PistolSlotIndex;
            return (reserves != null && idx >= 0 && idx < reserves.Length) ? reserves[idx] : (progress != null ? progress.pistolAmmoReserve : 0);
        }
    }
    public int RifleReserve
    {
        get
        {
            int idx = RifleSlotIndex;
            return (reserves != null && idx >= 0 && idx < reserves.Length) ? reserves[idx] : (progress != null ? progress.rifleAmmoReserve : 0);
        }
    }

    private void ConfigureCurrent()
    {
        Slot selected = Current;
        if (selected == null) return;
        bool isGun = GetKind(selected) == SlotKind.Gun;
        shoot.Configure(selected.muzzle, selected.damage * progress.DamageMultiplier, selected.cooldown, selected.range, isGun);
        melee.Configure((selected.melee ? selected.damage : 35f) * progress.DamageMultiplier,
            selected.melee ? selected.cooldown : 0.55f, selected.melee ? selected.range : 2f);
    }

    /// <summary>Chuyển đổi sang slot vũ khí mới; tự động hủy nạp đạn và đòn cận chiến cũ để chống gian lận.</summary>
    public bool Equip(int index)
    {
        if (index < 0 || index >= slots.Length || index == SelectedIndex || (health != null && health.IsDead) || slots[index].model == null) return false;
        CancelReload();
        if (melee != null) melee.CancelAttack();
        motor.SetFiring(false);
        for (int i = 0; i < slots.Length; i++) if (slots[i].model != null) slots[i].model.SetActive(i == index);
        SelectedIndex = index; ConfigureCurrent(); Changed?.Invoke(); return true;
    }

    /// <summary>Thực hiện hành động chính của slot đang cầm (bắn súng / vung gậy / uống bình máu).</summary>
    public bool Attack()
    {
        if (!ContractGame.ControlsAllowed || Current == null || IsReloading || IsMeleeAttacking || (health != null && health.IsDead)) return false;
        motor.FaceCameraDirection();

        var k = GetKind(Current);
        if (k == SlotKind.Consumable) return UseConsumable();
        if (k == SlotKind.Gun)
        {
            // Hết đạn trong băng -> tự động chuyển sang nạp đạn
            if (Ammo <= 0) { Reload(); return false; }
            if (!shoot.Shoot()) return false;
            magazines[SelectedIndex]--;
        }
        else
        {
            if (!melee.Attack(CurrentMeleeTiming)) return false;
            motor.PlayMeleeAnimation();
        }

        Attacked?.Invoke();
        return true;
    }

    /// <summary>Sử dụng bình máu hồi 50 HP, lưu lại số lượng còn lại và kích hoạt VFX/SFX hồi phục.</summary>
    private bool UseConsumable()
    {
        if (Current.count <= 0)
        {
            StatusMessage?.Invoke("Đã hết bình máu!", new Color(1f, 0.4f, 0.4f));
            return false;
        }
        if (Time.time - lastUseTime < Current.cooldown) return false;
        lastUseTime = Time.time;

        float healAmount = Current.damage > 0 ? Current.damage : 50f;
        if (health != null)
        {
            if (health.GetCurrentHealth() >= health.maxHealth)
            {
                StatusMessage?.Invoke("Máu đã đầy!", new Color(1f, 0.85f, 0.3f));
                return false;
            }
            health.RestoreHealth(healAmount);
        }

        Current.count--;
        if (progress != null)
        {
            progress.healthPotionCount = Current.count;
            progress.Save();
        }

        GameObject vfxPrefab = Current.itemPrefab != null ? Current.itemPrefab : Resources.Load<GameObject>("VFX/vfx_Heal_01");
        if (vfxPrefab != null)
        {
            GameObject vfx = Instantiate(vfxPrefab, transform.position + Vector3.up * 0.1f, Quaternion.identity, transform);
            Destroy(vfx, 3.5f);
        }

        PlayHealSound();
        StatusMessage?.Invoke("+" + Mathf.CeilToInt(healAmount) + " HP", new Color(0.2f, 1f, 0.5f));
        motor.PlayMeleeAnimation();
        Changed?.Invoke();
        Attacked?.Invoke();
        return true;
    }

    private static void PlayHealSound()
    {
        if (healSound == null) healSound = CreateHealSound();
        float vol = GameSettings.Instance != null ? GameSettings.Instance.sfxVolume : 0.9f;
        AudioSource.PlayClipAtPoint(healSound, Camera.main != null ? Camera.main.transform.position : Vector3.zero, vol);
    }

    /// <summary>Tổng hợp âm thanh hồi máu dạng PCM 44.1kHz (quét tần số 440Hz -> 880Hz kèm họa âm bậc 2).</summary>
    private static AudioClip CreateHealSound()
    {
        const int sampleRate = 44100;
        const float duration = 0.55f;
        int sampleCount = Mathf.CeilToInt(sampleRate * duration);
        float[] samples = new float[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            float t = i / (float)sampleRate;
            float freq = Mathf.Lerp(440f, 880f, t / duration);
            float env = Mathf.Sin(Mathf.PI * (t / duration));
            samples[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.7f + Mathf.Sin(4f * Mathf.PI * freq * t) * 0.3f) * env * 0.6f;
        }
        AudioClip clip = AudioClip.Create("HealSound", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    /// <summary>Tung đòn cận chiến nhanh (phím F) ngay cả khi đang trang bị súng lục hoặc súng trường.</summary>
    public bool QuickMelee()
    {
        if (Current != null && Current.melee) return Attack();
        if (!ContractGame.ControlsAllowed || Current == null || IsReloading || IsMeleeAttacking ||
            (health != null && health.IsDead) || !melee.Attack(MeleeAttackTiming.Quick)) return false;
        motor.SetFiring(false); motor.FaceCameraDirection(); motor.PlayMeleeAnimation();
        QuickMeleeStarted?.Invoke();
        return true;
    }

    /// <summary>Bắt đầu nạp đạn cho súng đang cầm (1.4s cho súng lục, 2.0s cho súng trường).</summary>
    public bool Reload()
    {
        if (!ContractGame.ControlsAllowed || Current == null || GetKind(Current) != SlotKind.Gun || IsReloading || IsMeleeAttacking ||
            (health != null && health.IsDead) || Ammo >= Capacity(SelectedIndex) || Reserve <= 0) return false;
        IsReloading = true; motor.SetFiring(false); motor.Reload();
        reloadRoutine = StartCoroutine(ReloadMagazine(SelectedIndex, Current.automatic ? 2f : 1.4f));
        return true;
    }

    /// <summary>Coroutine chờ nạp đạn (WaitForSeconds tự đóng băng khi Pause) rồi chỉ bù đúng số viên còn thiếu.</summary>
    private IEnumerator ReloadMagazine(int index, float duration)
    {
        yield return new WaitForSeconds(duration);
        if (health == null || !health.IsDead)
        {
            int amount = Mathf.Min(Capacity(index) - magazines[index], reserves[index]);
            magazines[index] += amount;
            reserves[index] -= amount;
            if (progress != null)
            {
                if (slots[index].automatic) progress.rifleAmmoReserve = reserves[index];
                else progress.pistolAmmoReserve = reserves[index];
                progress.Save();
            }
        }
        IsReloading = false;
        reloadRoutine = null;
        Changed?.Invoke();
    }

    private void CancelReload()
    {
        if (reloadRoutine != null) StopCoroutine(reloadRoutine);
        reloadRoutine = null; IsReloading = false;
    }

    private void OnDisable()
    {
        CancelReload();
        if (melee != null) melee.CancelAttack();
    }
}
