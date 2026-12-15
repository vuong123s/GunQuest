using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quản lý sinh lực từng quái vật, tự dựng thanh máu World-Space quay mặt về Camera (Billboard),
/// bắn sự kiện Died cho hệ thống nhiệm vụ và kích hoạt rơi xu khi quái bị hạ.
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float barHeight = 2.8f;
    [SerializeField] private float deathDelay = 2.8f;

    [Header("Coin Drop")]
    [SerializeField] private int coinDropCount = 4;
    [SerializeField] private int coinValue = 10;

    public int CoinDropCount { get => coinDropCount; set => coinDropCount = value; }
    public int CoinValue { get => coinValue; set => coinValue = value; }

    private float health;
    private Image fill;
    private Transform healthBar;
    private Camera mainCamera;
    private EnemyAI enemyAI;
    private MonsterEffects effects;
    private static Sprite whiteSprite;

    // Sự kiện Observer giúp ContractGame nhận biết Boss mục tiêu đã chết để kích hoạt pha rút lui
    public event System.Action<EnemyHealth> Died;
    public bool IsDead => health <= 0f;
    public float CurrentHealth => health;
    public float NormalizedHealth => maxHealth > 0f ? health / maxHealth : 0f;

    private void Awake()
    {
        health = maxHealth;
        mainCamera = Camera.main;
        enemyAI = GetComponent<EnemyAI>();
        effects = GetComponent<MonsterEffects>();
        CreateHealthBar();
    }

    private void LateUpdate()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        // Kỹ thuật Billboard: ép mặt thanh máu luôn quay thẳng về phía Camera người chơi ở mọi góc nhìn
        if (healthBar != null && mainCamera != null)
        {
            healthBar.forward = healthBar.position - mainCamera.transform.position;
        }
    }

    public void TakeDamage(float damage)
    {
        TakeDamage(damage, transform.position + Vector3.up * (barHeight * 0.5f));
    }

    /// <summary>Trừ máu quái, cập nhật thanh máu trên đầu, kích hoạt hiệu ứng trúng đòn hoặc xử lý chết.</summary>
    public void TakeDamage(float damage, Vector3 hitPoint)
    {
        if (damage <= 0f || IsDead) return;

        health = Mathf.Max(0f, health - damage);
        if (fill != null) fill.fillAmount = NormalizedHealth;
        effects?.PlayHit(hitPoint);

        if (IsDead)
        {
            Die();
        }
        else
        {
            enemyAI?.OnDamaged(damage);
        }
    }

    /// <summary>Xử lý khi quái hết máu: báo hệ thống nhiệm vụ, tắt AI, tung xu thưởng, tắt collider ngay và chờ hủy xác.</summary>
    private void Die()
    {
        Died?.Invoke(this);
        if (healthBar != null) healthBar.gameObject.SetActive(false);
        enemyAI?.DieNow();
        effects?.PlayDeath();

        // Bung chùm đồng xu vàng rơi vật lý tại vị trí quái chết
        GoldCoin.SpawnBurst(transform.position + Vector3.up * 0.8f, coinDropCount, coinValue);

        // Tắt toàn bộ Collider ngay lập tức để xác quái đang ngã không chắn đạn hay cản đường đi
        foreach (Collider bodyCollider in GetComponentsInChildren<Collider>())
        {
            bodyCollider.enabled = false;
        }

        Destroy(gameObject, deathDelay);
    }

    /// <summary>Dựng động thanh máu WorldSpace Canvas (120x14 px, scale 0.01) gắn phía trên đầu quái.</summary>
    private void CreateHealthBar()
    {
        GameObject canvasObject = new GameObject("HealthBar", typeof(Canvas));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.transform.localPosition = Vector3.up * barHeight;
        canvasObject.transform.localScale = Vector3.one * 0.01f;
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        healthBar = canvasObject.transform;

        Image background = CreateImage("Background", canvasObject.transform, new Color(0.05f, 0.05f, 0.05f, 0.9f));
        background.rectTransform.sizeDelta = new Vector2(120f, 14f);
        fill = CreateImage("Fill", background.transform, new Color(0.85f, 0.08f, 0.12f));
        fill.rectTransform.anchorMin = Vector2.zero;
        fill.rectTransform.anchorMax = Vector2.one;
        fill.rectTransform.offsetMin = new Vector2(2f, 2f);
        fill.rectTransform.offsetMax = new Vector2(-2f, -2f);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
    }

    private static Image CreateImage(string name, Transform parent, Color color)
    {
        GameObject item = new GameObject(name, typeof(RectTransform), typeof(Image));
        item.transform.SetParent(parent, false);
        Image image = item.GetComponent<Image>();
        image.sprite = GetWhiteSprite();
        image.color = color;
        return image;
    }

    private static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null) return whiteSprite;
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f));
        return whiteSprite;
    }
}
