using Godot;

/// <summary>
/// Godot 版主场景控制器
/// 职责：关卡初始化、胜负监听、KillZone、LevelGoal
/// Unity 版没有独立的等效脚本，逻辑分散在各处
/// </summary>
public partial class MainScene : Node2D
{
    // ================================================================
    //  导出属性
    // ================================================================

    [Export]
    public string NextLevelPath { get; set; } = "";

    // ================================================================
    //  私有变量
    // ================================================================

    private Player _player;
    private UIManager _uiManager;

    // ================================================================
    //  生命周期
    // ================================================================

    public override void _Ready()
    {
        // 统计金币
        GameManager.Instance?.CountTotalCoins();

        // 获取玩家引用
        _player = GetNodeOrNull<Player>("Player");

        // 连接玩家信号
        if (_player != null)
        {
            _player.PlayerDied += OnPlayerDied;
            _player.CoinCollected += OnPlayerCoinCollected;
        }

        // 连接 GameManager 信号到 UI
        ConnectGameSignals();
    }

    // ================================================================
    //  信号连接
    // ================================================================

    private void ConnectGameSignals()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        // UI 节点（如果存在）
        _uiManager = GetNodeOrNull<UIManager>("CanvasLayer/UIManager");

        if (_uiManager != null)
        {
            gm.ScoreChanged += _uiManager.OnScoreChanged;
            gm.LivesChanged += _uiManager.OnLivesChanged;
            gm.CoinChanged += _uiManager.OnCoinChanged;
            gm.StateChanged += _uiManager.OnStateChanged;
        }
    }

    // ================================================================
    //  事件处理
    // ================================================================

    private void OnPlayerDied()
    {
        GameManager.Instance?.OnPlayerDeath();
    }

    private void OnPlayerCoinCollected(int totalCoins)
    {
        GameManager.Instance?.CollectCoin();
    }

    // ================================================================
    //  LevelGoal（终点检测）
    //  由 LevelGoal Area2D 的 BodyEntered 信号调用
    // ================================================================

    public void OnLevelGoalReached(Node2D body)
    {
        if (body.IsInGroup("player"))
        {
            GameManager.Instance?.CompleteLevel();
        }
    }

    // ================================================================
    //  KillZone（掉落死亡区域）
    //  由 KillZone Area2D 的 BodyEntered 信号调用
    // ================================================================

    public void OnKillZoneEntered(Node2D body)
    {
        if (body.IsInGroup("player") && body is Player player)
        {
            player.FallDeath();
        }
    }
}

/// <summary>
/// UI 管理器
/// 职责：显示 HUD、胜利/失败面板
/// </summary>
public partial class UIManager : Control
{
    private Label _livesLabel;
    private Label _scoreLabel;
    private Label _coinLabel;
    private PanelContainer _victoryPanel;
    private PanelContainer _gameOverPanel;

    public override void _Ready()
    {
        _livesLabel = GetNodeOrNull<Label>("HUD/LivesLabel");
        _scoreLabel = GetNodeOrNull<Label>("HUD/ScoreLabel");
        _coinLabel = GetNodeOrNull<Label>("HUD/CoinLabel");
        _victoryPanel = GetNodeOrNull<PanelContainer>("VictoryPanel");
        _gameOverPanel = GetNodeOrNull<PanelContainer>("GameOverPanel");

        _victoryPanel?.Set("visible", false);
        _gameOverPanel?.Set("visible", false);

        // 按钮连接
        ConnectButtons();
    }

    private void ConnectButtons()
    {
        var retryBtn = GetNodeOrNull<Button>("GameOverPanel/VBox/RetryButton");
        retryBtn?.Pressed += () => GameManager.Instance?.RestartCurrentLevel();

        var nextBtn = GetNodeOrNull<Button>("VictoryPanel/VBox/NextButton");
        nextBtn?.Pressed += () => GameManager.Instance?.LoadNextLevel();

        var menuBtn1 = GetNodeOrNull<Button>("VictoryPanel/VBox/MenuButton");
        menuBtn1?.Pressed += () => GameManager.Instance?.LoadMainMenu();

        var menuBtn2 = GetNodeOrNull<Button>("GameOverPanel/VBox/MenuButton");
        menuBtn2?.Pressed += () => GameManager.Instance?.LoadMainMenu();
    }

    // ================================================================
    //  信号回调
    // ================================================================

    public void OnScoreChanged(int score)
    {
        if (_scoreLabel != null)
            _scoreLabel.Text = $"Score: {score}";
    }

    public void OnLivesChanged(int lives)
    {
        if (_livesLabel != null)
            _livesLabel.Text = $"Lives: {new string('♥', lives)}";
    }

    public void OnCoinChanged(int collected, int total)
    {
        if (_coinLabel != null)
            _coinLabel.Text = $"Coins: {collected}/{total}";
    }

    public void OnStateChanged(GameManager.GameState state)
    {
        if (_victoryPanel != null)
            _victoryPanel.Visible = state == GameManager.GameState.Victory;

        if (_gameOverPanel != null)
            _gameOverPanel.Visible = state == GameManager.GameState.GameOver;
    }
}
