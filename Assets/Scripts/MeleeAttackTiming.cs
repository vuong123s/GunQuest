using UnityEngine;

/// <summary>
/// Value Object bất biến (readonly struct) lưu thời điểm gây sát thương (ImpactTime) và tổng thời lượng (Duration)
/// dùng chung cho logic tính sát thương cận chiến và nhịp chuyển động góc nhìn thứ nhất.
/// </summary>
public readonly struct MeleeAttackTiming
{
    /// <summary>Mốc thời gian (giây) tính từ lúc bấm đánh đến khi đòn vung thực sự chạm mục tiêu.</summary>
    public readonly float ImpactTime;
    /// <summary>Tổng thời lượng (giây) của toàn bộ pha vung vũ khí.</summary>
    public readonly float Duration;

    public MeleeAttackTiming(float impactTime, float duration)
    {
        Duration = Mathf.Max(0.05f, duration);
        ImpactTime = Mathf.Clamp(impactTime, 0f, Duration);
    }

    public static readonly MeleeAttackTiming Bat = new MeleeAttackTiming(0.22f, 0.65f);
    public static readonly MeleeAttackTiming Shovel = new MeleeAttackTiming(0.33f, 0.85f);
    public static readonly MeleeAttackTiming Quick = new MeleeAttackTiming(0.12f, 0.4f);
    public static MeleeAttackTiming ForWeapon(bool shovel) => shovel ? Shovel : Bat;
}
