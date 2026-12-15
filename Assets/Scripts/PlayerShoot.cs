using UnityEngine;

/// <summary>
/// Xử lý cơ chế bắn súng tức thời (Hitscan Raycast) từ tâm Camera với bộ đệm RaycastNonAlloc không sinh rác GC.
/// </summary>
public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private Camera aimCamera;
    [SerializeField] private float fireRate = 0.18f;
    [SerializeField] private float damage = 15f;
    [SerializeField] private float aimDistance = 100f;
    [SerializeField] private LayerMask aimMask = ~0;

    // Mảng đệm cố định dùng lại mỗi lần bắn (Zero Garbage Collection)
    private readonly RaycastHit[] hits = new RaycastHit[16];
    private WeaponEffects effects;
    private float nextFireTime;
    private bool canShoot = true;

    /// <summary>Nạp thông số đầu nòng, sát thương, tốc độ bắn và tầm bắn từ PlayerWeapons khi đổi súng hoặc nâng cấp.</summary>
    public void Configure(Transform muzzle, float shotDamage, float interval, float range, bool ranged)
    {
        firePoint = muzzle;
        damage = shotDamage;
        fireRate = interval;
        aimDistance = range;
        canShoot = ranged;
        effects.Initialize(muzzle);
    }

    private void Awake()
    {
        aimCamera = aimCamera != null ? aimCamera : GetComponentInChildren<Camera>();
        if (aimCamera == null) aimCamera = Camera.main;
        firePoint = firePoint != null ? firePoint : FindFirePoint();
        effects = GetComponent<WeaponEffects>();
        if (effects == null) effects = gameObject.AddComponent<WeaponEffects>();
        effects.Initialize(firePoint);
    }

    /// <summary>Bắn 1 phát đạn nếu hết hồi chiêu, gây sát thương cho quái trúng đích và kích hoạt VFX/SFX.</summary>
    public bool Shoot()
    {
        if (!ContractGame.ControlsAllowed || !canShoot || Time.time < nextFireTime) return false;
        nextFireTime = Time.time + fireRate;
        Transform origin = firePoint != null ? firePoint : aimCamera != null ? aimCamera.transform : transform;
        Vector3 aimPoint = GetAimPoint(origin, out Vector3 hitNormal, out EnemyHealth enemy, out bool hitSomething);
        if (enemy != null) enemy.TakeDamage(damage, aimPoint);
        effects.Play(origin, aimPoint, hitNormal, hitSomething);
        return true;
    }

    /// <summary>Quét tia từ tâm Camera và lọc điểm va chạm gần nhất (bỏ qua collider của chính Player).</summary>
    private Vector3 GetAimPoint(Transform origin, out Vector3 hitNormal, out EnemyHealth enemy, out bool hitSomething)
    {
        hitNormal = -origin.forward;
        enemy = null;
        hitSomething = false;
        if (aimCamera == null) return origin.position + origin.forward * aimDistance;

        Ray ray = new Ray(aimCamera.transform.position, aimCamera.transform.forward);
        Vector3 aimPoint = ray.origin + ray.direction * aimDistance;
        float closestDistance = float.MaxValue;
        // RaycastNonAlloc không sắp xếp sẵn kết quả -> phải duyệt toàn bộ để lấy vật cản gần nhất (chống bắn xuyên đá)
        int count = Physics.RaycastNonAlloc(ray, hits, aimDistance, aimMask, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < count; i++)
        {
            RaycastHit hit = hits[i];
            if (hit.transform == transform || hit.transform.IsChildOf(transform) || hit.distance >= closestDistance) continue;
            closestDistance = hit.distance;
            aimPoint = hit.point;
            hitNormal = hit.normal;
            enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            hitSomething = true;
        }

        return aimPoint;
    }

    /// <summary>Tự tìm hoặc tạo điểm đầu nòng dự phòng nếu mô hình vũ khí chưa gán sẵn FirePoint.</summary>
    private Transform FindFirePoint()
    {
        Transform weapon = null;
        foreach (Transform item in GetComponentsInChildren<Transform>())
        {
            if (item.name == "FirePoint" || item.name == "Muzzle" || item.name == "GunBarrel") return item;
            string lowerName = item.name.ToLowerInvariant();
            if (weapon == null && (lowerName.Contains("weapon") || lowerName.Contains("gun") || lowerName.Contains("rifle")))
            {
                weapon = item;
            }
        }

        GameObject generated = new GameObject("FirePoint");
        generated.transform.SetParent(weapon != null ? weapon : transform, false);
        generated.transform.localPosition = weapon != null ? Vector3.forward * 0.35f : new Vector3(0.35f, 1.25f, 0.55f);
        return generated.transform;
    }

}
