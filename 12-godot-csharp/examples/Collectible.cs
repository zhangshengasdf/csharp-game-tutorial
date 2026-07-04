using Godot;

/// <summary>
/// Godot 4 Area2D 收集品
/// 
/// 功能：
/// - 多种收集品类型（金币、宝石、生命药水、能力提升）
/// - 上下浮动动画
/// - 旋转动画
/// - 收集音效
/// - 信号驱动（body_entered）
/// 
/// 对比 Unity 第08章 Collectible：
/// - 基类：Area2D（vs MonoBehaviour + Collider2D.isTrigger）
/// - 碰撞检测：BodyEntered 信号（vs OnTriggerEnter2D）
/// - 销毁：QueueFree()（vs Destroy(gameObject)）
/// - 动画：Process + 数学函数（vs Animator 或 DOTween）
/// </summary>
public partial class Collectible : Area2D
{
    #region 导出属性

    [Export]
    public int Value { get; set; } = 10;

    [Export]
    public CollectibleType Type { get; set; } = CollectibleType.Coin;

    [Export]
    public float BobSpeed { get; set; } = 2.0f;

    [Export]
    public float BobHeight { get; set; } = 5.0f;

    [Export]
    public float RotateSpeed { get; set; } = 2.0f;

    [Export]
    public bool EnableRotation { get; set; } = true;

    [Export]
    public bool EnableBobbing { get; set; } = true;

    [Export]
    public float CollectDelay { get; set; } = 0.0f;

    #endregion

    #region 信号

    [Signal]
    public delegate void CollectedEventHandler(int value, CollectibleType type);

    #endregion

    #region 私有变量

    private Vector2 _startPosition;
    private float _time;
    private Sprite2D _sprite;
    private AudioStreamPlayer2D _collectSound;
    private GpuParticles2D _collectParticles;
    private bool _isCollected;
    private float _collectTimer;
    private AnimationPlayer _animationPlayer;

    #endregion

    #region 枚举

    public enum CollectibleType
    {
        Coin,
        Gem,
        HealthPotion,
        PowerUp,
        Key
    }

    #endregion

    #region 生命周期方法

    public override void _Ready()
    {
        // 获取节点引用
        _sprite = GetNodeOrNull<Sprite2D>("Sprite2D");
        _collectSound = GetNodeOrNull<AudioStreamPlayer2D>("CollectSound");
        _collectParticles = GetNodeOrNull<GpuParticles2D>("CollectParticles");
        _animationPlayer = GetNodeOrNull<AnimationPlayer>("AnimationPlayer");

        // 记录初始位置
        _startPosition = Position;

        // 初始化
        _isCollected = false;
        _collectTimer = 0;

        // 连接信号
        BodyEntered += OnBodyEntered;
        AreaEntered += OnAreaEntered;

        // 播放默认动画
        if (_animationPlayer != null && _animationPlayer.HasAnimation("idle"))
        {
            _animationPlayer.Play("idle");
        }
    }

    public override void _Process(double delta)
    {
        if (_isCollected)
        {
            HandleCollectAnimation(delta);
            return;
        }

        // 上下浮动动画
        if (EnableBobbing)
        {
            _time += (float)delta;
            Position = _startPosition + new Vector2(0, Mathf.Sin(_time * BobSpeed) * BobHeight);
        }

        // 旋转动画
        if (EnableRotation && _sprite != null)
        {
            _sprite.Rotation += RotateSpeed * (float)delta;
        }
    }

    #endregion

    #region 动画处理

    private void HandleCollectAnimation(double delta)
    {
        _collectTimer -= (float)delta;

        if (_collectTimer <= 0)
        {
            // 收集动画完成，销毁节点
            QueueFree();
        }
        else
        {
            // 收集动画：缩小并淡出
            float progress = _collectTimer / CollectDelay;
            Scale = Vector2.One * progress;

            // 可选：修改透明度
            if (_sprite != null)
            {
                var modulate = _sprite.Modulate;
                modulate.A = progress;
                _sprite.Modulate = modulate;
            }
        }
    }

    #endregion

    #region 信号处理

    private void OnBodyEntered(Node2D body)
    {
        // 检查是否是玩家
        if (body is Player player && !_isCollected)
        {
            Collect(player);
        }
    }

    private void OnAreaEntered(Area2D area)
    {
        // 检查是否是玩家的检测区域
        if (area.GetParent() is Player player && !_isCollected)
        {
            Collect(player);
        }
    }

    #endregion

    #region 收集逻辑

    private void Collect(Player player)
    {
        if (_isCollected) return;

        _isCollected = true;

        // 根据类型执行不同逻辑
        switch (Type)
        {
            case CollectibleType.Coin:
                player.AddCoins(Value);
                break;

            case CollectibleType.Gem:
                player.AddCoins(Value * 5); // 宝石价值更高
                break;

            case CollectibleType.HealthPotion:
                player.Heal(Value);
                break;

            case CollectibleType.PowerUp:
                // TODO: 实现能力提升逻辑
                // player.ApplyPowerUp(PowerUpType.Speed, 10.0f);
                break;

            case CollectibleType.Key:
                // TODO: 实现钥匙逻辑
                // player.AddKey(KeyId);
                break;
        }

        // 发射收集信号
        EmitSignal(SignalName.Collected, Value, (int)Type);

        // 播放收集音效
        if (_collectSound != null)
        {
            _collectSound.Play();
        }

        // 播放收集粒子效果
        if (_collectParticles != null)
        {
            _collectParticles.Restart();
            _collectParticles.Emitting = true;

            // 粒子效果独立于收集品，需要重新父级化
            RemoveChild(_collectParticles);
            GetParent().AddChild(_collectParticles);
            _collectParticles.GlobalPosition = GlobalPosition;
        }

        // 播放收集动画
        if (_animationPlayer != null && _animationPlayer.HasAnimation("collect"))
        {
            _animationPlayer.Play("collect");
        }

        // 禁用碰撞
        SetDeferred("monitoring", false);
        SetDeferred("monitorable", false);

        // 隐藏精灵
        if (_sprite != null)
        {
            _sprite.Visible = false;
        }

        // 设置收集延迟
        _collectTimer = CollectDelay > 0 ? CollectDelay : 0.1f;
    }

    #endregion

    #region 公共方法

    /// <summary>
    /// 设置收集品的值
    /// </summary>
    public void SetValue(int value)
    {
        Value = value;
    }

    /// <summary>
    /// 设置收集品类型
    /// </summary>
    public void SetType(CollectibleType type)
    {
        Type = type;
    }

    /// <summary>
    /// 重置收集品状态
    /// </summary>
    public void Reset()
    {
        _isCollected = false;
        _collectTimer = 0;
        Position = _startPosition;
        Scale = Vector2.One;

        if (_sprite != null)
        {
            _sprite.Visible = true;
            var modulate = _sprite.Modulate;
            modulate.A = 1.0f;
            _sprite.Modulate = modulate;
        }

        SetDeferred("monitoring", true);
        SetDeferred("monitorable", true);
    }

    #endregion
}
