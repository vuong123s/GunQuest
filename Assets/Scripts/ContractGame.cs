using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Bộ điều phối vòng lặp nhiệm vụ (Game Loop Singleton) theo máy trạng thái 6 pha:
/// Board -> Hunting -> Extracting -> Won / Lost / Paused.
/// Hỗ trợ 2 chế độ nhiệm vụ khác nhau cho 2 bản đồ:
/// - ClearAllAndExtract (Map 1): Tiêu diệt toàn bộ quái vật rồi rút lui về trại xuất phát.
/// - BossAndClaimBeacon (Map 2): Đánh bại Boss chỉ huy để mở vị trí hoàn thành nhiệm vụ ngay tại tiền đồn.
/// </summary>
[DefaultExecutionOrder(-200)]
public class ContractGame : MonoBehaviour
{
    public enum Phase { Board, Hunting, Extracting, Paused, Won, Lost }
    public enum MissionMode { ClearAllAndExtract, BossAndClaimBeacon }

    public static ContractGame Instance { get; private set; }
    // Cờ toàn cục khóa mọi thao tác bắn/di chuyển/AI khi đang ở ngoài pha chiến đấu
    public static bool ControlsAllowed => Instance == null || Instance.IsPlaying;
    // Biến tĩnh sống qua lần LoadScene để Retry() nhảy thẳng vào pha Hunting mà không dừng ở Bảng nhiệm vụ
    private static bool acceptOnLoad;

    [Header("Mission Mode")]
    [SerializeField] private MissionMode missionMode = MissionMode.ClearAllAndExtract;
    [SerializeField] private EnemyHealth contractTarget;
    [SerializeField] private Transform extractionPoint;
    [SerializeField] private GameObject extractionMarker;
    [SerializeField] private int reward = 300;
    [SerializeField] private float extractionRadius = 2.5f;

    [Header("Mission Texts")]
    [SerializeField] private string missionTitle = "QUÉT SẠCH THUNG LŨNG";
    [SerializeField, TextArea(2, 4)] private string missionBriefing = "Tiêu diệt toàn bộ quái vật trong thung lũng, sau đó quay về vòng xanh ở trại xuất phát.";
    [SerializeField, TextArea(2, 4)] private string missionObjective = "Tiêu diệt toàn bộ quái vật trong thung lũng.";
    [SerializeField] private string extractionTitle = "RÚT LUI AN TOÀN";
    [SerializeField] private string extractionObjective = "Quay về vòng xanh tại trại xuất phát và nhấn [E].";
    [SerializeField] private string extractionHudTag = "RÚT LUI";
    [SerializeField] private string extractionPrompt = "[E]  NHẬN THƯỞNG";

    [Header("Progression")]
    [SerializeField] private string nextSceneName = "IceboundPass";
    [SerializeField] private float autoTransitionDelay = 5f;

    public Phase State { get; private set; }
    public MissionMode Mode => missionMode;
    public ContractProgress Progress { get; private set; }
    public bool IsPlaying => State == Phase.Hunting || State == Phase.Extracting;
    public float ExitDistance => player != null && extractionPoint != null
        ? Vector3.Distance(player.transform.position, extractionPoint.position) : float.PositiveInfinity;
    public float ExtractionRadius => extractionRadius;
    public string FailureReason { get; private set; }
    public int Reward => reward;
    public string MissionTitle => missionTitle;
    public string MissionBriefing => missionBriefing;
    public string MissionObjective => missionObjective;
    public string ExtractionTitle => extractionTitle;
    public string ExtractionObjective => extractionObjective;
    public string ExtractionHudTag => extractionHudTag;
    public string ExtractionPrompt => extractionPrompt;
    public string NextSceneName => nextSceneName;
    public float TransitionRemainingTime => Mathf.Max(0f, transitionTimer);

    // Thống kê tiến độ tiêu diệt quái cho chế độ ClearAllAndExtract
    public int TotalEnemies => trackedEnemies.Count;
    public int DefeatedEnemies => defeatedEnemies;

    public event System.Action<int> CreditsAdded;

    /// <summary>Cộng tiền xu (khi nhặt xu quái rơi), lưu đĩa ngay và bắn sự kiện cho HUD hiện popup.</summary>
    public void AddCredits(int amount)
    {
        if (amount <= 0 || Progress == null) return;
        Progress.credits += amount;
        Progress.Save();
        CreditsAdded?.Invoke(amount);
    }

    private readonly List<EnemyHealth> trackedEnemies = new List<EnemyHealth>();
    private int defeatedEnemies;
    private Phase resumePhase;
    private PlayerHealth player;
    private InputManager input;
    private ContractUI ui;
    private Coroutine transitionRoutine;
    private float transitionTimer;

    private void Awake()
    {
        Instance = this;
        Progress = ContractProgress.Load();
        State = Phase.Board;
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Start()
    {
        player = Object.FindFirstObjectByType<PlayerHealth>();
        input = player != null ? player.GetComponent<InputManager>() : null;

        trackedEnemies.Clear();
        defeatedEnemies = 0;
        var allEnemies = Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        foreach (var e in allEnemies)
        {
            if (e == null) continue;
            trackedEnemies.Add(e);
            e.Died += OnEnemyDied;
        }
        // Bảo đảm contractTarget luôn được lắng nghe kể cả khi nó không nằm trong danh sách FindObjectsByType
        if (contractTarget != null && !trackedEnemies.Contains(contractTarget))
        {
            trackedEnemies.Add(contractTarget);
            contractTarget.Died += OnEnemyDied;
        }

        var weapons = player != null ? player.GetComponent<PlayerWeapons>() : null;
        if (weapons != null) weapons.SyncPurchase(Progress);
        ui = gameObject.AddComponent<ContractUI>();
        ui.Initialize(this, player);
        SetPhase(Phase.Board);
        if (acceptOnLoad) { acceptOnLoad = false; AcceptContract(); }
    }

    private void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (ui != null && ui.IsAboutOpen) ui.CloseAbout();
                else if (IsPlaying) Pause();
                else if (State == Phase.Paused) Resume();
                else if ((State == Phase.Board || State == Phase.Lost || State == Phase.Won) && ui != null) ui.ToggleSettingsFromBoard();
            }

            // Nhấn phím Enter (hoặc NumpadEnter) để mở Bảng Nhiệm Vụ (Board) khi đang chơi;
            // Phím Space chỉ dùng xác nhận trên màn hình giao diện (Board/Won/Lost), tuyệt đối không mở Board khi đang chơi để tránh trùng phím Nhảy
            bool enterPressed = Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame;
            bool spacePressed = Keyboard.current.spaceKey.wasPressedThisFrame;
            if (IsPlaying && enterPressed)
            {
                OpenBoardFromGameplay();
            }
            else if (!IsPlaying && (enterPressed || spacePressed))
            {
                if (State == Phase.Board)
                {
                    if (ui != null && !ui.IsBoardOverlayOpen) ui.OnStartButtonClicked();
                    else if (ui == null) AcceptContract();
                }
                else if (State == Phase.Won)
                {
                    NextStage();
                }
                else if (State == Phase.Lost)
                {
                    Retry();
                }
            }
        }
        if (!IsPlaying) return;
        if (player == null || player.IsDead) { Fail("Bạn đã bị hạ. Thử lại nhiệm vụ."); return; }
        if (State == Phase.Hunting && missionMode == MissionMode.BossAndClaimBeacon && contractTarget == null)
        {
            Fail("Không tìm thấy Boss mục tiêu."); return;
        }
        if (State == Phase.Extracting && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            TryExtract();
        if (player.transform.position.y < -10f) player.TakeDamage(player.maxHealth);
    }

    public bool IsContractStarted => resumePhase == Phase.Hunting || resumePhase == Phase.Extracting;

    /// <summary>Mở nhanh Bảng Nhiệm Vụ & Cửa Hàng ngay giữa trận mà vẫn lưu lại pha hiện tại vào resumePhase.</summary>
    public void OpenBoardFromGameplay()
    {
        resumePhase = State;
        SetPhase(Phase.Board);
    }

    /// <summary>Bắt đầu lượt săn mới (hoặc tiếp tục lượt săn đang tạm vào Tiệm đồ giữa trận).</summary>
    public void AcceptContract()
    {
        if (State != Phase.Board) return;
        // Nếu người chơi vừa nhấn Enter vào Tiệm đồ giữa trận thì khôi phục đúng pha cũ thay vì reset đầu màn
        if (resumePhase == Phase.Hunting || resumePhase == Phase.Extracting)
        {
            SetPhase(resumePhase);
            return;
        }
        if (player == null || extractionPoint == null || (missionMode == MissionMode.BossAndClaimBeacon && contractTarget == null))
        {
            Fail("Nhiệm vụ chưa được cấu hình đầy đủ."); return;
        }
        player.GetComponent<PlayerWeapons>()?.ApplyProgress(Progress);
        SetPhase(Phase.Hunting);
    }

    /// <summary>Xử lý mỗi khi một quái vật bị hạ theo đúng luật của chế độ nhiệm vụ hiện tại.</summary>
    private void OnEnemyDied(EnemyHealth enemy)
    {
        defeatedEnemies = Mathf.Min(trackedEnemies.Count, defeatedEnemies + 1);
        if (State != Phase.Hunting) return;

        if (missionMode == MissionMode.ClearAllAndExtract)
        {
            if (trackedEnemies.Count > 0 && defeatedEnemies >= trackedEnemies.Count)
                SetPhase(Phase.Extracting);
        }
        else if (missionMode == MissionMode.BossAndClaimBeacon)
        {
            // Đánh bại Boss mục tiêu -> kích hoạt ngay vị trí hoàn thành nhiệm vụ (Beacon + vòng sáng)
            if (enemy == contractTarget)
                SetPhase(Phase.Extracting);
        }
    }

    /// <summary>Kiểm tra người chơi đứng trong bán kính hoàn thành để trao thưởng, lưu tiến trình và đếm ngược qua màn.</summary>
    public void TryExtract()
    {
        if (State != Phase.Extracting || player == null || player.IsDead || ExitDistance > extractionRadius) return;
        Progress.credits += reward;
        Progress.completedContracts++;
        Progress.Save();
        SetPhase(Phase.Won);
        if (!string.IsNullOrEmpty(nextSceneName) && autoTransitionDelay > 0)
        {
            if (transitionRoutine != null) StopCoroutine(transitionRoutine);
            transitionRoutine = StartCoroutine(AutoTransitionRoutine());
        }
    }

    /// <summary>Đếm ngược 5s tự chuyển màn dùng Time.unscaledDeltaTime vì ở Phase.Won thì Time.timeScale == 0.</summary>
    private System.Collections.IEnumerator AutoTransitionRoutine()
    {
        transitionTimer = autoTransitionDelay;
        while (transitionTimer > 0f)
        {
            yield return null;
            if (State != Phase.Won) yield break;
            transitionTimer -= Time.unscaledDeltaTime;
        }
        NextStage();
    }

    public void NextStage()
    {
        if (transitionRoutine != null) { StopCoroutine(transitionRoutine); transitionRoutine = null; }
        if (string.IsNullOrEmpty(nextSceneName))
        {
            ReturnToBoard();
            return;
        }
        acceptOnLoad = false;
        Time.timeScale = 1;
        SceneManager.LoadScene(nextSceneName);
    }

    public void Pause() { if (!IsPlaying) return; resumePhase = State; SetPhase(Phase.Paused); }
    public void Resume() { if (State == Phase.Paused) SetPhase(resumePhase); }
    public void Retry() => Reload(true);
    public void ReturnToBoard() => Reload(false);
    private void Reload(bool accept)
    {
        acceptOnLoad = accept;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private bool ApplyPurchase(bool success)
    {
        if (!success) return false;
        Progress.Save();
        player?.GetComponent<PlayerWeapons>()?.SyncPurchase(Progress);
        return true;
    }

    public bool BuyUpgrade(bool damage) => State == Phase.Board && ApplyPurchase(Progress.TryBuy(damage));
    public bool BuyPistolAmmo() => State == Phase.Board && ApplyPurchase(Progress.TryBuyPistolAmmo());
    public bool BuyRifleAmmo() => State == Phase.Board && ApplyPurchase(Progress.TryBuyRifleAmmo());
    public bool BuyPotion() => State == Phase.Board && ApplyPurchase(Progress.TryBuyPotion());

    private void Fail(string reason) { FailureReason = reason; SetPhase(Phase.Lost); }
    /// <summary>Điểm chuyển pha duy nhất: đồng bộ Time.timeScale, khóa/mở chuột, InputManager, điểm hoàn thành và UI.</summary>
    private void SetPhase(Phase phase)
    {
        State = phase;
        Time.timeScale = IsPlaying ? 1f : 0f;
        Cursor.lockState = IsPlaying ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !IsPlaying;
        if (input != null) input.enabled = IsPlaying;
        if (IsPlaying && UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
        if (extractionMarker != null) extractionMarker.SetActive(phase == Phase.Extracting);
        if (ui != null) ui.Refresh();
    }

    private void OnDestroy()
    {
        if (transitionRoutine != null) { StopCoroutine(transitionRoutine); transitionRoutine = null; }
        foreach (var e in trackedEnemies)
            if (e != null) e.Died -= OnEnemyDied;
        trackedEnemies.Clear();
        if (Instance != this) return;
        Instance = null;
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
