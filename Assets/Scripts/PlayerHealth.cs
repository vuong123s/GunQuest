using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quản lý sinh lực người chơi (100 HP), cập nhật thanh máu kép trên HUD và hiệu ứng màn hình đỏ cảnh báo khi trúng đòn.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float chipSpeed = 2f;
    [Header("UI Health Bars")]
    public Image frontHealthBar;
    public Image backHealthBar;
    [Header("Damage Screen Overlay")]
    public Image overlay;
    public float duration = 1f;
    public float fadeSpeed = 1.5f;

    private float health;
    private float overlayTimer;
    private PlayerMotor motor;

    public bool IsDead => health <= 0f;

    private void Awake()
    {
        motor = GetComponent<PlayerMotor>();
        health = maxHealth;
        SetOverlayAlpha(0f);
        UpdateHealthUI();
    }

    private void Update()
    {
        UpdateHealthUI();
        overlayTimer += Time.deltaTime;
        // Giữ màn hình đỏ trong duration (1s), sau đó làm mờ dần về 0 theo fadeSpeed
        if (overlay != null && overlayTimer >= duration) SetOverlayAlpha(Mathf.MoveTowards(overlay.color.a, 0f, fadeSpeed * Time.deltaTime));
    }

    /// <summary>Trừ máu người chơi, nháy màn hình đỏ (alpha = 0.8) và phát hoạt ảnh trúng đòn hoặc chết.</summary>
    public void TakeDamage(float damage)
    {
        if (damage <= 0f || IsDead || !ContractGame.ControlsAllowed) return;
        health = Mathf.Max(0f, health - damage);
        overlayTimer = 0f;
        SetOverlayAlpha(0.8f);
        if (IsDead) motor?.PlayDieAnimation();
        else motor?.PlayHitAnimation();
    }

    /// <summary>Hồi máu từ bình sinh lực, kẹp tối đa tại maxHealth.</summary>
    public void RestoreHealth(float amount)
    {
        if (amount > 0f && !IsDead) health = Mathf.Min(maxHealth, health + amount);
    }

    public float GetCurrentHealth() => health;

    /// <summary>Cập nhật mượt fillAmount của thanh máu trước & sau trên HUD theo tốc độ chipSpeed.</summary>
    public void UpdateHealthUI()
    {
        if (maxHealth <= 0f) return;
        float target = health / maxHealth;
        if (frontHealthBar != null) frontHealthBar.fillAmount = Mathf.MoveTowards(frontHealthBar.fillAmount, target, chipSpeed * Time.deltaTime);
        if (backHealthBar != null) backHealthBar.fillAmount = Mathf.MoveTowards(backHealthBar.fillAmount, target, chipSpeed * Time.deltaTime);
    }

    private void SetOverlayAlpha(float alpha)
    {
        if (overlay == null) return;
        Color color = overlay.color;
        color.a = alpha;
        overlay.color = color;
    }
}
