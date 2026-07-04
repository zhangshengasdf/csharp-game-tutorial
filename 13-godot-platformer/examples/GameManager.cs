using Godot;

/// <summary>
/// Godot 版游戏管理器（Autoload 单例）
/// 职责：分数、生命、金币、游戏状态、场景切换
/// 对应 Unity 版：第10章 GameManager.cs
/// 
/// 关键差异：
///   - 单例: Autoload 注册（非 DontDestroyOnLoad）
///   - 事件: Godot Signal（非 C# event）
///   - 暂停: GetTree().Paused（非 Time.timeScale）
///   - 场景切换: ChangeSceneToFile（非 SceneManager.LoadScene）
///   - 查找对象: GetTree().GetNodesInGroup（非 FindObjectsOfType）
/// </summary>
public partial class GameManager : Node
{
    // ================================================================
    //  单例引用
    // ================================================================

    public static GameManager Instance { get; private set; }

    // ================================================================
    //  游戏状态枚举
    // ================================================================

    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        Victory
    }

    // ================================================================
    //  导出属性
    // ================================================================

    [Export(PropertyHint.Range, "1,10,1")]
    public int MaxLives { get; set; } = 3;

    [Export(PropertyHint.Range, "0.5,5,0.5")]
    public float RestartDelay { get; set; } = 2.0f;

    // ================================================================
    //  信号（供 UI 监听）
    // ================================================================

    [Signal]
    public delegate void ScoreChangedEventHandler(int newScore);

    [Signal]
    public delegate void LivesChangedEventHandler(int newLives);

    [Signal]
    public delegate void CoinChangedEventHandler(int collected, int total);

    [Signal]
    public delegate void StateChangedEventHandler(GameState newState);

    // ================================================================
    //  私有变量
    // ================================================================

    private int _score;
    private int _lives;
    private int _coinsCollected;
    private int _totalCoins;
    private GameState _currentState = GameState.Playing;

    // ================================================================
    //  属性
    // ================================================================

    public int Score => _score;
    public int Lives => _lives;
    public int CoinsCollected => _coinsCollected;
    public int TotalCoins => _totalCoins;
    public GameState CurrentState => _currentState;

    public bool IsGameOver => _currentState == GameState.GameOver
                           || _currentState == GameState.Victory;

    // ================================================================
    //  生命周期
    // ================================================================

    public override void _Ready()
    {
        Instance = this;
        InitializeGame();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        // ESC 暂停/恢复
        if (@event.IsActionPressed("pause"))
        {
            TogglePause();
            GetViewport().SetInputAsHandled();
        }
    }

    // ================================================================
    //  初始化
    // ================================================================

    private void InitializeGame()
    {
        _score = 0;
        _lives = MaxLives;
        _coinsCollected = 0;
        _currentState = GameState.Playing;

        // 确保游戏未暂停
        GetTree().Paused = false;
    }

    // ================================================================
    //  分数系统
    // ================================================================

    public void AddScore(int points)
    {
        if (IsGameOver) return;

        _score += points;
        EmitSignal(SignalName.ScoreChanged, _score);
        GD.Print($"[GameManager] +{points} 分，总分: {_score}");
    }

    // ================================================================
    //  金币系统
    // ================================================================

    public void CollectCoin()
    {
        if (IsGameOver) return;

        _coinsCollected++;
        EmitSignal(SignalName.CoinChanged, _coinsCollected, _totalCoins);
        GD.Print($"[GameManager] 金币: {_coinsCollected}/{_totalCoins}");
    }

    /// <summary>
    /// 统计场景中的金币总数（在关卡加载后调用）
    /// </summary>
    public void CountTotalCoins()
    {
        _totalCoins = GetTree().GetNodesInGroup("coins").Count;
        EmitSignal(SignalName.CoinChanged, _coinsCollected, _totalCoins);
    }

    // ================================================================
    //  生命系统
    // ================================================================

    public void OnPlayerDeath()
    {
        if (IsGameOver) return;

        _lives--;
        EmitSignal(SignalName.LivesChanged, _lives);
        GD.Print($"[GameManager] 剩余生命: {_lives}");

        if (_lives <= 0)
        {
            SetState(GameState.GameOver);
        }
        else
        {
            // 还有生命 → 延迟重启
            GetTree().CreateTimer(RestartDelay).Timeout += () =>
            {
                GetTree().ReloadCurrentScene();
            };
        }
    }

    // ================================================================
    //  胜利
    // ================================================================

    public void CompleteLevel()
    {
        if (IsGameOver) return;

        GD.Print("[GameManager] 关卡通关！");
        SetState(GameState.Victory);

        // 生命奖励
        int bonus = _lives * 1000;
        AddScore(bonus);
        GD.Print($"[GameManager] 生命奖励: +{bonus}");
    }

    // ================================================================
    //  游戏状态管理
    // ================================================================

    private void SetState(GameState newState)
    {
        _currentState = newState;
        EmitSignal(SignalName.StateChanged, (int)_currentState);

        switch (newState)
        {
            case GameState.GameOver:
                GD.Print("[GameManager] === GAME OVER ===");
                break;

            case GameState.Victory:
                GD.Print("[GameManager] === VICTORY ===");
                break;
        }
    }

    // ================================================================
    //  暂停
    // ================================================================

    public void PauseGame()
    {
        if (IsGameOver) return;

        _currentState = GameState.Paused;
        GetTree().Paused = true;
        EmitSignal(SignalName.StateChanged, (int)_currentState);
    }

    public void ResumeGame()
    {
        if (_currentState != GameState.Paused) return;

        _currentState = GameState.Playing;
        GetTree().Paused = false;
        EmitSignal(SignalName.StateChanged, (int)_currentState);
    }

    public void TogglePause()
    {
        if (_currentState == GameState.Paused)
            ResumeGame();
        else
            PauseGame();
    }

    // ================================================================
    //  场景切换
    // ================================================================

    public void RestartCurrentLevel()
    {
        GetTree().Paused = false;
        GetTree().ReloadCurrentScene();
    }

    public void RestartGame()
    {
        InitializeGame();
        GetTree().ChangeSceneToFile("res://Scenes/Level01.tscn");
    }

    public void LoadNextLevel()
    {
        GetTree().Paused = false;
        // 根据实际关卡路径修改
        GD.Print("[GameManager] 所有关卡通关！回到主菜单。");
        LoadMainMenu();
    }

    public void LoadMainMenu()
    {
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");
    }

    public void QuitGame()
    {
        GD.Print("[GameManager] 退出游戏");
        GetTree().Quit();
    }
}
