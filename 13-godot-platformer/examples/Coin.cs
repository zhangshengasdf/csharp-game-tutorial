using Godot;

/// <summary>
/// Godot 版金币收集物
/// 功能：上下浮动、拾取检测（Area2D 信号）、通知 GameManager
/// 对应 Unity 版：第10章 Coin.cs
/// 
/// 关键差异：
///   - 触发检测: Area2D.BodyEntered 信号（非 OnTriggerEnter2D）
///   - 判断玩家: body.IsInGroup("player")（非 CompareTag）
///   - 销毁: QueueFree()（非 Destroy）
///   - 浮动: 手动维护 _time 计数器（非 Time.time）
/// </summary>
public partial class Coin : Area2D
{
    // ================================================================
    //  导出属性
    // ================================================================

    [Export(PropertyHint.Range, "1,100,1")]
    public int ScoreValue { get; set; } = 10;

    [Export(PropertyHint.Range, "0.5,5,0.1")]
    public float BobFrequency { get; set; } = 2.0f;

    [Export(PropertyHint.Range, "1,20,1")]
    public float BobAmplitude { get; set; } = 8.0f;

    // ================================================================
    //  私有变量
    // ================================================================

    private Vector2 _startPosition;
    private float _time;
    private bool _isCollected;
    private AudioStreamPlayer _collectSound;

    // ================================================================
    //  生命周期
    // ================================================================

    public override void _Ready()
    {
        _startPosition = Position;

        // 音效节点（可选）
        _collectSound = GetNodeOrNull<AudioStreamPlayer>("CollectSound");

        // 添加到金币分组
        AddToGroup("coins");

        // 连接信号：物理体进入区域
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        if (_isCollected) return;

        // ---- 上下浮动 ----
        _time += (float)delta;
        float newY = _startPosition.Y
            + Mathf.Sin(_time * BobFrequency) * BobAmplitude;
        Position = new Vector2(Position.X, newY);
    }

    // ================================================================
    //  信号处理
    // ================================================================

    private void OnBodyEntered(Node2D body)
    {
        if (_isCollected) return;

        // 检查是否是玩家（通过分组判断）
        if (!body.IsInGroup("player")) return;

        _isCollected = true;

        // 通知 GameManager 加分
        GameManager.Instance?.AddScore(ScoreValue);

        // 通知玩家收集金币
        if (body is Player player)
        {
            player.AddCoins(1);
        }

        // 播放音效
        if (_collectSound != null)
        {
            _collectSound.Play();
            // 等音效播完再销毁
            _collectSound.Finished += QueueFree;
        }
        else
        {
            QueueFree();
        }
    }
}
