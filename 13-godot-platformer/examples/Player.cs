using Godot;

/// <summary>
/// Godot 版 2D 平台跳跃玩家控制器
/// 功能：水平移动、跳跃、土狼时间、缓冲跳跃、可变跳跃高度、动画状态
/// 对应 Unity 版：第10章 PlayerController2D.cs
/// 
/// 关键差异：
///   - 基类: CharacterBody2D（非 MonoBehaviour）
///   - 地面检测: IsOnFloor()（内置，无需 OverlapCircle）
///   - 移动: Velocity + MoveAndSlide()（非 rb.velocity）
///   - 重力: 手动计算（非 Rigidbody2D.gravityScale）
///   - Y 轴: 向下为正（非向上）
///   - 销毁: QueueFree()（非 Destroy）
/// </summary>
public partial class Player : CharacterBody2D
{
    // ================================================================
    //  导出属性（检查器中可调）
    // ================================================================

    [Export(PropertyHint.Range, "50,500,10")]
    public float Speed { get; set; } = 200.0f;

    [Export(PropertyHint.Range, "100,800,10")]
    public float JumpForce { get; set; } = 400.0f;

    [Export(PropertyHint.Range, "200,2000,50")]
    public float Gravity { get; set; } = 980.0f;

    [Export(PropertyHint.Range, "0,1,0.01")]
    public float JumpCutMultiplier { get; set; } = 0.5f;

    [Export(PropertyHint.Range, "0,0.3,0.01")]
    public float CoyoteTime { get; set; } = 0.12f;

    [Export(PropertyHint.Range, "0,0.3,0.01")]
    public float JumpBufferTime { get; set; } = 0.15f;

    [Export(PropertyHint.Range, "0,200,10")]
    public float DeathBounceForce { get; set; } = 200.0f;

    // ================================================================
    //  信号
    // ================================================================

    [Signal]
    public delegate void PlayerDiedEventHandler();

    [Signal]
    public delegate void CoinCollectedEventHandler(int totalCoins);

    // ================================================================
    //  私有变量
    // ================================================================

    private AnimatedSprite2D _animatedSprite;
    private CollisionShape2D _collisionShape;
    private AudioStreamPlayer _jumpSound;

    private bool _isDead;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private int _coins;

    // ================================================================
    //  属性
    // ================================================================

    public bool IsDead => _isDead;
    public int FacingDirection { get; private set; } = 1;

    // ================================================================
    //  生命周期
    // ================================================================

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");

        // 音效节点（可选）
        _jumpSound = GetNodeOrNull<AudioStreamPlayer>("JumpSound");

        // 添加到玩家分组
        AddToGroup("player");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead) return;

        float dt = (float)delta;

        // ---- 重力 ----
        ApplyGravity(dt);

        // ---- 跳跃逻辑 ----
        HandleJump(dt);

        // ---- 水平移动 ----
        HandleMovement();

        // ---- 移动并处理碰撞（必须调用） ----
        MoveAndSlide();

        // ---- 翻转朝向 ----
        FlipSprite();
    }

    public override void _Process(double delta)
    {
        if (_isDead) return;
        UpdateAnimation();
    }

    // ================================================================
    //  重力
    // ================================================================

    private void ApplyGravity(float delta)
    {
        if (!IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + Gravity * delta);
        }
        else
        {
            // 在地面上时重置 Y 速度（防止积累）
            Velocity = new Vector2(Velocity.X, 0);
        }
    }

    // ================================================================
    //  跳跃（土狼时间 + 缓冲跳跃 + 可变高度）
    // ================================================================

    private void HandleJump(float delta)
    {
        // ---- 土狼时间 ----
        if (IsOnFloor())
        {
            _coyoteTimer = CoyoteTime;
        }
        else
        {
            _coyoteTimer -= delta;
        }

        // ---- 跳跃缓冲 ----
        if (Input.IsActionJustPressed("jump"))
        {
            _jumpBufferTimer = JumpBufferTime;
        }
        else
        {
            _jumpBufferTimer -= delta;
        }

        // ---- 执行跳跃 ----
        bool canJump = IsOnFloor() || _coyoteTimer > 0;
        bool wantsJump = _jumpBufferTimer > 0;

        if (canJump && wantsJump)
        {
            Velocity = new Vector2(Velocity.X, -JumpForce);
            _coyoteTimer = 0;
            _jumpBufferTimer = 0;

            _jumpSound?.Play();
        }

        // ---- 可变跳跃高度：松开键时截断上升 ----
        if (Input.IsActionJustReleased("jump") && Velocity.Y < 0)
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y * JumpCutMultiplier);
        }
    }

    // ================================================================
    //  水平移动
    // ================================================================

    private void HandleMovement()
    {
        float direction = Input.GetAxis("move_left", "move_right");
        Velocity = new Vector2(direction * Speed, Velocity.Y);
    }

    // ================================================================
    //  翻转
    // ================================================================

    private void FlipSprite()
    {
        if (Velocity.X > 0)
        {
            _animatedSprite.FlipH = false;
            FacingDirection = 1;
        }
        else if (Velocity.X < 0)
        {
            _animatedSprite.FlipH = true;
            FacingDirection = -1;
        }
    }

    // ================================================================
    //  动画
    // ================================================================

    private void UpdateAnimation()
    {
        if (!IsOnFloor())
        {
            _animatedSprite.Play(Velocity.Y < 0 ? "jump" : "fall");
        }
        else if (Mathf.Abs(Velocity.X) > 10)
        {
            _animatedSprite.Play("run");
        }
        else
        {
            _animatedSprite.Play("idle");
        }
    }

    // ================================================================
    //  死亡
    // ================================================================

    public void Die()
    {
        if (_isDead) return;
        _isDead = true;

        // 播放死亡动画
        _animatedSprite.Play("die");

        // 死亡弹起（Y 轴向上 = 负值）
        Velocity = new Vector2(0, -DeathBounceForce);

        // 禁用碰撞
        _collisionShape.SetDeferred("disabled", true);

        // 发射信号
        EmitSignal(SignalName.PlayerDied);

        // 延迟后重新加载场景
        GetTree().CreateTimer(1.5).Timeout += () =>
        {
            GetTree().ReloadCurrentScene();
        };
    }

    public void FallDeath()
    {
        if (_isDead) return;
        _isDead = true;

        _collisionShape.SetDeferred("disabled", true);
        EmitSignal(SignalName.PlayerDied);

        GetTree().CreateTimer(0.5).Timeout += () =>
        {
            GetTree().ReloadCurrentScene();
        };
    }

    // ================================================================
    //  金币收集
    // ================================================================

    public void AddCoins(int amount)
    {
        _coins += amount;
        EmitSignal(SignalName.CoinCollected, _coins);
    }
}
