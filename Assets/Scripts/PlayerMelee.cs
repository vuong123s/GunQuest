using UnityEngine;

/// <summary>
/// Xử lý tấn công cận chiến (gậy bóng chày & cận chiến nhanh phím F) theo đúng mốc thời gian ImpactTime,
/// dùng SphereCastAll kết hợp sắp xếp khoảng cách để chống đánh xuyên tường/vật cản.
/// </summary>
public class PlayerMelee : MonoBehaviour
{
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackRadius = 0.65f;
    [SerializeField] private float damage = 35f;
    [SerializeField] private float attackCooldown = 0.55f;
    [SerializeField] private LayerMask targetMask = ~0;
    private float nextAttackTime;
    private float attackStartedAt;
    private float strikeDamage, strikeRange;
    private bool impactApplied;
    private MeleeAttackTiming timing;
    private PlayerHealth health;
    public bool IsAttacking { get; private set; }
    public float AttackElapsed => IsAttacking ? Mathf.Max(0f, Time.time - attackStartedAt) : 0f;

    private void Awake() => health = GetComponent<PlayerHealth>();

    /// <summary>Cập nhật sát thương (đã nhân nâng cấp), hồi chiêu và tầm đánh từ PlayerWeapons.</summary>
    public void Configure(float attackDamage, float cooldown, float range)
    {
        damage = attackDamage; attackCooldown = cooldown; attackRange = range;
    }

    public bool Attack() => Attack(MeleeAttackTiming.Quick);

    /// <summary>Khởi động chu kỳ vung vũ khí cận chiến theo mốc timing tương ứng (Bat hoặc Quick).</summary>
    public bool Attack(MeleeAttackTiming attackTiming)
    {
        if (!isActiveAndEnabled || !ContractGame.ControlsAllowed || (health != null && health.IsDead) ||
            IsAttacking || Time.time < nextAttackTime) return false;
        timing = attackTiming;
        attackStartedAt = Time.time;
        // Chụp sẵn sát thương & tầm đánh ngay thời điểm vung để không bị lệch nếu đổi trạng thái giữa chừng
        strikeDamage = damage; strikeRange = attackRange;
        nextAttackTime = attackStartedAt + Mathf.Max(attackCooldown, timing.Duration);
        impactApplied = false; IsAttacking = true;
        return true;
    }

    private void Update()
    {
        if (!IsAttacking) return;
        if (health != null && health.IsDead) { CancelAttack(); return; }
        if (!ContractGame.ControlsAllowed)
        {
            // Khi Pause giữ nguyên đòn đánh đang chờ; khi kết thúc màn hoặc quay về bảng thì hủy hẳn
            if (ContractGame.Instance == null || ContractGame.Instance.State != ContractGame.Phase.Paused) CancelAttack();
            return;
        }
        if (Time.timeScale <= 0f) return;
        float elapsed = AttackElapsed;
        // Chỉ gây sát thương đúng 1 lần duy nhất tại mốc thời điểm chạm đòn ImpactTime
        if (!impactApplied && elapsed >= timing.ImpactTime)
        {
            impactApplied = true;
            ApplyImpact();
        }
        if (elapsed >= timing.Duration) IsAttacking = false;
    }

    /// <summary>Quét hình cầu theo hướng Camera, sắp xếp theo khoảng cách và dừng ở vật cản gần nhất.</summary>
    private void ApplyImpact()
    {
        var camera = Camera.main;
        Vector3 origin = camera != null ? camera.transform.position : transform.position + Vector3.up;
        Vector3 direction = camera != null ? camera.transform.forward : transform.forward;
        var hits = Physics.SphereCastAll(origin, attackRadius * 0.4f, direction, strikeRange, targetMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (var hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            // Vật cản hoặc thân quái gần nhất sẽ chặn nhát vung -> không thể đánh xuyên đá/tường
            var enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(strikeDamage, hit.point);
            break;
        }
    }

    /// <summary>Hủy ngang đòn đánh cận chiến đang thực hiện (gọi khi đổi vũ khí, chết hoặc tắt component).</summary>
    public void CancelAttack()
    {
        IsAttacking = false; impactApplied = false;
    }

    private void OnDisable() => CancelAttack();
}
