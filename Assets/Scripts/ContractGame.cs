using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Bộ điều phối vòng lặp nhiệm vụ (Game Loop Singleton) theo máy trạng thái 6 pha:
/// Board -> Hunting -> Extracting -> Won / Lost / Paused.
/// Chạy sớm nhất trong Scene (DefaultExecutionOrder -200) để quản lý thời gian, khóa chuột, mua đồ và chuyển màn.
/// </summary>
[DefaultExecutionOrder(-200)]
public class ContractGame : MonoBehaviour
{
    public enum Phase { Board, Hunting, Extracting, Paused, Won, Lost }
    public static ContractGame Instance { get; private set; }
    // Cờ toàn cục khóa mọi thao tác bắn/di chuyển/AI khi đang ở ngoài pha chiến đấu
    public static bool ControlsAllowed => Instance == null || Instance.IsPlaying;
    // Biến tĩnh sống qua lần LoadScene để Retry() nhảy thẳng vào pha Hunting mà không dừng ở Bảng nhiệm vụ
    private static bool acceptOnLoad;
    [SerializeField] private EnemyHealth contractTarget;
    [SerializeField] private Transform extractionPoint;
    [SerializeField] private GameObject extractionMarker;
    [SerializeField] private int reward = 200;
    [SerializeField] private float extractionRadius = 2.5f;
    [Header("Mission")]
    [SerializeField] private string missionTitle = "DỌN SẠCH KHU TRẠI";
    [SerializeField, TextArea(2, 4)] private string missionBriefing = "Săn quái laser, sau đó quay về vòng xanh ở điểm xuất phát.";
    [SerializeField, TextArea(2, 4)] private string missionObjective = "Tiêu diệt quái laser trong khu trại.";
    [Header("Progression")]
    [SerializeField] private string nextSceneName = "IceboundPass";
    [SerializeField] private float autoTransitionDelay = 5f;
    public Phase State { get; private set; }
    public ContractProgress Progress { get; private set; }
    public bool IsPlaying => State == Phase.Hunting || State == Phase.Extracting;
    public float ExitDistance => player != null && extractionPoint != null
        ? Vector3.Distance(player.transform.position, extractionPoint.position) : float.PositiveInfinity;
    public string FailureReason { get; private set; }
    public int Reward => reward;
    public string MissionTitle => missionTitle;
    public string MissionBriefing => missionBriefing;
    public string MissionObjective => missionObjective;
    public string NextSceneName => nextSceneName;
    public float TransitionRemainingTime => Mathf.Max(0f, transitionTimer);
    public event System.Action<int> CreditsAdded;

    /// <summary>Cộng tiền xu (khi nhặt xu quái rơi), lưu đĩa ngay và bắn sự kiện cho HUD hiện popup.</summary>
    public void AddCredits(int amount)
    {
        if (amount <= 0 || Progress == null) return;
        Progress.credits += amount;
        Progress.Save();
        CreditsAdded?.Invoke(amount);
    }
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
        if (contractTarget != null) contractTarget.Died += OnTargetDied;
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

            // Nhấn phím Enter (hoặc NumpadEnter) để mở / quay lại Bảng Nhiệm Vụ (Board) bất kỳ lúc nào
            if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (IsPlaying)
                {
                    OpenBoardFromGameplay();
                }
                else if (State == Phase.Board)
                {
                    if (ui != null) ui.OnStartButtonClicked();
                    else AcceptContract();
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
        if (State == Phase.Hunting && contractTarget == null)
        {
            Fail("Không tìm thấy mục tiêu nhiệm vụ."); return;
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
        if (player == null || contractTarget == null || extractionPoint == null)
        {
            Fail("Nhiệm vụ chưa được cấu hình đầy đủ."); return;
        }
        player.GetComponent<PlayerWeapons>()?.ApplyProgress(Progress);
        SetPhase(Phase.Hunting);
    }

    /// <summary>Callback lắng nghe sự kiện Boss mục tiêu chết -> kích hoạt vòng tròn rút lui xanh lá.</summary>
    private void OnTargetDied(EnemyHealth target)
    {
        if (State == Phase.Hunting && target == contractTarget) SetPhase(Phase.Extracting);
    }

    /// <summary>Kiểm tra người chơi đứng trong bán kính 2.5m tại điểm rút lui để trao thưởng, lưu tiến trình và đếm ngược qua màn.</summary>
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
    /// <summary>Điểm chuyển pha duy nhất: đồng bộ Time.timeScale, khóa/mở chuột, InputManager, vòng rút lui và UI.</summary>
    private void SetPhase(Phase phase)
    {
        State = phase;
        Time.timeScale = IsPlaying ? 1f : 0f;
        Cursor.lockState = IsPlaying ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !IsPlaying;
        if (input != null) input.enabled = IsPlaying;
        if (extractionMarker != null) extractionMarker.SetActive(phase == Phase.Extracting);
        if (ui != null) ui.Refresh();
    }

    private void OnDestroy()
    {
        if (transitionRoutine != null) { StopCoroutine(transitionRoutine); transitionRoutine = null; }
        if (contractTarget != null) contractTarget.Died -= OnTargetDied;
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
