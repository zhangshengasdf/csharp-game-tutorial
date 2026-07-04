using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 游戏管理器（单例）
/// 职责：分数、生命、游戏状态、场景重启、胜负判定
/// 使用 DontDestroyOnLoad 跨场景持久化
/// </summary>
public class GameManager : MonoBehaviour
{
    // ================================================================
    //  单例
    // ================================================================

    public static GameManager Instance { get; private set; }

    // ================================================================
    //  配置
    // ================================================================

    [Header("=== 游戏设置 ===")]
    [Tooltip("初始生命数")]
    [SerializeField] private int maxLives = 3;

    [Tooltip("死亡后等待时间（秒）再重启关卡")]
    [SerializeField] private float restartDelay = 2f;

    [Tooltip("金币总数（0 = 自动统计场景中的金币数）")]
    [SerializeField] private int totalCoins;

    // ================================================================
    //  游戏状态枚举
    // ================================================================

    public enum GameState
    {
        Playing,    // 游戏进行中
        Paused,     // 暂停
        GameOver,   // 失败
        Victory     // 胜利
    }

    // ================================================================
    //  属性（外部只读）
    // ================================================================

    public GameState CurrentState { get; private set; } = GameState.Playing;
    public int Score             { get; private set; }
    public int Lives             { get; private set; }
    public int CoinsCollected    { get; private set; }
    public int TotalCoins        get; private set; }

    /// <summary>是否已结束（胜利或失败）</summary>
    public bool IsGameOver => CurrentState == GameState.GameOver
                           || CurrentState == GameState.Victory;

    // ================================================================
    //  事件（供 UI 监听）
    // ================================================================

    public event System.Action<int> OnScoreChanged;
    public event System.Action<int> OnLivesChanged;
    public event System.Action<int, int> OnCoinChanged; // (collected, total)
    public event System.Action<GameState> OnStateChanged;

    // ================================================================
    //  生命周期
    // ================================================================

    private void Awake()
    {
        // 单例模式
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeGame();
        }
        else
        {
            // 已存在实例，销毁重复的
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // 自动统计场景中的金币数（如果未手动设置）
        if (totalCoins <= 0)
        {
            TotalCoins = FindObjectsOfType<Coin>().Length;
        }
        else
        {
            TotalCoins = totalCoins;
        }

        // 触发初始 UI 更新
        OnScoreChanged?.Invoke(Score);
        OnLivesChanged?.Invoke(Lives);
        OnCoinChanged?.Invoke(CoinsCollected, TotalCoins);
        OnStateChanged?.Invoke(CurrentState);
    }

    // ================================================================
    //  初始化
    // ================================================================

    private void InitializeGame()
    {
        Score          = 0;
        Lives          = maxLives;
        CoinsCollected = 0;
        CurrentState   = GameState.Playing;

        // 恢复时间（防止从暂停/死亡场景回来时 timeScale 仍为 0）
        Time.timeScale = 1f;
    }

    // ================================================================
    //  分数系统
    // ================================================================

    /// <summary>增加分数</summary>
    public void AddScore(int points)
    {
        if (IsGameOver) return;

        Score += points;
        OnScoreChanged?.Invoke(Score);

        Debug.Log($"[GameManager] +{points} 分，总分: {Score}");
    }

    // ================================================================
    //  金币系统
    // ================================================================

    /// <summary>收集金币</summary>
    public void CollectCoin()
    {
        if (IsGameOver) return;

        CoinsCollected++;
        OnCoinChanged?.Invoke(CoinsCollected, TotalCoins);

        Debug.Log($"[GameManager] 金币: {CoinsCollected}/{TotalCoins}");
    }

    // ================================================================
    //  生命系统
    // ================================================================

    /// <summary>
    /// 玩家死亡回调（由 PlayerController2D.Die() 调用）
    /// </summary>
    public void OnPlayerDeath()
    {
        if (IsGameOver) return;

        Lives--;
        OnLivesChanged?.Invoke(Lives);

        Debug.Log($"[GameManager] 剩余生命: {Lives}");

        if (Lives <= 0)
        {
            // 生命耗尽 → 游戏失败
            SetState(GameState.GameOver);
        }
        else
        {
            // 还有生命 → 延迟重启当前关卡
            Invoke(nameof(RestartCurrentLevel), restartDelay);
        }
    }

    // ================================================================
    //  胜利
    // ================================================================

    /// <summary>
    /// 到达终点（由 LevelGoal 触发）
    /// </summary>
    public void CompleteLevel()
    {
        if (IsGameOver) return;

        Debug.Log("[GameManager] 关卡通关！");
        SetState(GameState.Victory);
    }

    // ================================================================
    //  游戏状态管理
    // ================================================================

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(CurrentState);

        switch (newState)
        {
            case GameState.GameOver:
                HandleGameOver();
                break;

            case GameState.Victory:
                HandleVictory();
                break;
        }
    }

    private void HandleGameOver()
    {
        Debug.Log("[GameManager] === GAME OVER ===");

        // 暂停游戏时间（UI 动画不受影响，使用 unscaledDeltaTime）
        // Time.timeScale = 0f;

        // UI 显示由 UIManager 通过 OnStateChanged 事件处理
    }

    private void HandleVictory()
    {
        Debug.Log("[GameManager] === VICTORY ===");

        // 计算奖励分（剩余生命 * 1000）
        int bonus = Lives * 1000;
        AddScore(bonus);
        Debug.Log($"[GameManager] 生命奖励: +{bonus}");
    }

    // ================================================================
    //  暂停
    // ================================================================

    public void PauseGame()
    {
        if (IsGameOver) return;

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;
        OnStateChanged?.Invoke(CurrentState);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused) return;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
        OnStateChanged?.Invoke(CurrentState);
    }

    public void TogglePause()
    {
        if (CurrentState == GameState.Paused)
            ResumeGame();
        else
            PauseGame();
    }

    // ================================================================
    //  场景管理
    // ================================================================

    /// <summary>重启当前关卡</summary>
    public void RestartCurrentLevel()
    {
        // 恢复时间
        Time.timeScale = 1f;

        // 重新加载当前场景
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>重新开始整个游戏</summary>
    public void RestartGame()
    {
        InitializeGame();

        // 加载第一个场景（Build Index 0）
        SceneManager.LoadScene(0);
    }

    /// <summary>加载下一关</summary>
    public void LoadNextLevel()
    {
        Time.timeScale = 1f;

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            // 没有下一关了，回到主菜单
            Debug.Log("[GameManager] 所有关卡通关！");
            SceneManager.LoadScene(0);
        }
    }

    /// <summary>加载主菜单</summary>
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    // ================================================================
    //  退出
    // ================================================================

    public void QuitGame()
    {
        Debug.Log("[GameManager] 退出游戏");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
