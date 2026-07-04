using Godot;

/// <summary>
/// Godot 4 CharacterBody2D 玩家控制器
/// 
/// 功能：
/// - 水平移动（A/D 或方向键）
/// - 跳跃（Space）
/// - 重力
/// - 土狼时间（Coyote Time）
/// - 跳跃缓冲（Jump Buffer）
/// - 动画切换
/// - 精灵翻转
/// - 墙壁滑动和墙跳
/// - 冲刺
/// 
/// 对比 Unity 第08章 PlayerController2D：
/// - 基类：CharacterBody2D（vs MonoBehaviour）
/// - 移动：MoveAndSlide()（vs Rigidbody2D.velocity）
/// - 重力：手动计算（vs Rigidbody2D.gravityScale）
/// - 地面检测：IsOnFloor()（vs Physics2D.OverlapCircle）
/// - 输入：Input.IsActionPressed（vs Input.GetKey）
/// - 信号：Signal（vs C# event）
/// </summary>
public partial class Player : CharacterBody2D
{
    #region 导出属性（在编辑器检查器中可调节）

    [Export]
    public float Speed { get; set; } = 200.0f;

    [Export]
    public float JumpForce { get; set; } = 400.0f;

    [Export]
    public float Gravity { get; set; } = 800.0f;

    [Export]
    public int MaxHealth { get; set; } = 100;

    [Export]
    public float CoyoteTime { get; set; } = 0.1f;

    [Export]
    public float JumpBufferTime { get; set; } = 0.1f;

    [Export]
    public float WallSlideSpeed { get; set; } = 50.0f;

    [Export]
    public Vector2 WallJumpForce { get; set; } = new Vector2(300, -400);

    [Export]
    public float DashSpeed { get; set; } = 400.0f;

    [Export]
    public float DashDuration { get; set; } = 0.2f;

    [Export]
    public float DashCooldown { get; set; } = 1.0f;

    #endregion

    #region 信号定义

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void CoinCollectedEventHandler(int totalCoins);

    [Signal]
    public delegate void PlayerDiedEventHandler();

    [Signal]
    public delegate void DashStartedEventHandler();

    [Signal]
    public delegate void DashEndedEventHandler();

    #endregion

    #region 私有变量

    private int _health;
    private int _coins;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private bool _wasOnFloor;
    private int _jumpCount;
    private const int MaxJumps = 2;

    // 冲刺相关
    private bool _isDashing;
    private float _dashTimer;
    private float _dashCooldownTimer;
    private int _dashDirection;

    // 墙壁相关
    private bool _isWallSliding;
    private float _wallDirection;

    // 节点引用
    private AnimatedSprite2D _animatedSprite;
    private AudioStreamPlayer2D _jumpSound;
    private AudioStreamPlayer2D _coinSound;
    private AudioStreamPlayer2D _dashSound;
    private GpuParticles2D _dashParticles;
    private GpuParticles2D _jumpParticles;

    #endregion

    #region 属性

    public int Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, MaxHealth);
            EmitSignal(SignalName.HealthChanged, _health);

            if (_health <= 0)
            {
                Die();
            }
        }
    }

    public int Coins
    {
        get => _coins;
        set
        {
            _coins = value;
            EmitSignal(SignalName.CoinCollected, _coins);
        }
    }

    public bool IsDashing => _isDashing;
    public bool IsWallSliding => _isWallSliding;

    #endregion

    #region 生命周期方法

    public override void _Ready()
    {
        // 获取节点引用
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _jumpSound = GetNodeOrNull<AudioStreamPlayer2D>("JumpSound");
        _coinSound = GetNodeOrNull<AudioStreamPlayer2D>("CoinSound");
        _dashSound = GetNodeOrNull<AudioStreamPlayer2D>("DashSound");
        _dashParticles = GetNodeOrNull<GpuParticles2D>("DashParticles");
        _jumpParticles = GetNodeOrNull<GpuParticles2D>("JumpParticles");

        // 初始化
        _health = MaxHealth;
        _coins = 0;
        _jumpCount = 0;
        _dashCooldownTimer = 0;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        // 冲刺处理（优先级最高）
        if (_isDashing)
        {
            HandleDash(dt);
            MoveAndSlide();
            return;
        }

        // 应用重力
        ApplyGravity(dt);

        // 处理墙壁滑动
        HandleWallSlide(dt);

        // 处理跳跃
        HandleJump(dt);

        // 处理水平移动
        HandleMovement(dt);

        // 处理冲刺输入
        HandleDashInput(dt);

        // 移动并处理碰撞
        MoveAndSlide();

        // 更新土狼时间
        UpdateCoyoteTime(dt);

        // 更新跳跃缓冲
        UpdateJumpBuffer(dt);
    }

    public override void _Process(double delta)
    {
        // 更新动画
        UpdateAnimation();

        // 翻转精灵
        FlipSprite();

        // 更新粒子效果
        UpdateParticles();
    }

    #endregion

    #region 物理处理

    private void ApplyGravity(float delta)
    {
        if (!IsOnFloor())
        {
            // 墙壁滑动时减缓下落速度
            if (_isWallSliding)
            {
                Velocity = new Vector2(Velocity.X, Mathf.Min(Velocity.Y + Gravity * delta, WallSlideSpeed));
            }
            else
            {
                Velocity = new Vector2(Velocity.X, Velocity.Y + Gravity * delta);
            }
        }
        else
        {
            // 在地面上时重置 Y 速度
            Velocity = new Vector2(Velocity.X, 0);
            _jumpCount = 0; // 重置跳跃次数
        }
    }

    private void HandleJump(float delta)
    {
        // 更新跳跃缓冲计时器
        if (Input.IsActionJustPressed("jump"))
        {
            _jumpBufferTimer = JumpBufferTime;
        }
        else
        {
            _jumpBufferTimer -= delta;
        }

        // 跳跃条件
        bool canJump = IsOnFloor() || _coyoteTimer > 0 || _jumpCount < MaxJumps;
        bool wantsJump = _jumpBufferTimer > 0;

        if (canJump && wantsJump)
        {
            // 墙跳
            if (_isWallSliding)
            {
                Velocity = new Vector2(_wallDirection * WallJumpForce.X, WallJumpForce.Y);
                _isWallSliding = false;
            }
            else
            {
                // 普通跳跃
                float force = _jumpCount == 0 ? JumpForce : JumpForce * 0.5f;
                Velocity = new Vector2(Velocity.X, -force);
            }

            _jumpCount++;
            _coyoteTimer = 0;
            _jumpBufferTimer = 0;

            // 播放跳跃音效
            _jumpSound?.Play();

            // 播放跳跃粒子效果
            if (_jumpParticles != null)
            {
                _jumpParticles.Restart();
                _jumpParticles.Emitting = true;
            }
        }

        // 松开跳跃键时减少跳跃高度（短跳）
        if (Input.IsActionJustReleased("jump") && Velocity.Y < 0)
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y * 0.5f);
        }
    }

    private void HandleMovement(float delta)
    {
        if (_isWallSliding) return; // 墙壁滑动时不处理水平移动

        float direction = Input.GetAxis("move_left", "move_right");
        Velocity = new Vector2(direction * Speed, Velocity.Y);
    }

    private void HandleWallSlide(float delta)
    {
        // 检测是否在墙上
        if (IsOnWall() && !IsOnFloor())
        {
            _wallDirection = GetWallNormal().X;

            // 如果正在向墙移动
            float inputDirection = Input.GetAxis("move_left", "move_right");
            if (Mathf.Sign(inputDirection) == Mathf.Sign(_wallDirection))
            {
                _isWallSliding = true;
            }
            else
            {
                _isWallSliding = false;
            }
        }
        else
        {
            _isWallSliding = false;
        }
    }

    private void HandleDashInput(float delta)
    {
        // 更新冲刺冷却
        _dashCooldownTimer -= delta;

        // 检测冲刺输入
        if (Input.IsActionJustPressed("dash") && _dashCooldownTimer <= 0 && !_isDashing)
        {
            StartDash();
        }
    }

    private void HandleDash(float delta)
    {
        _dashTimer -= delta;

        if (_dashTimer <= 0)
        {
            EndDash();
        }
        else
        {
            // 冲刺时保持水平速度
            Velocity = new Vector2(_dashDirection * DashSpeed, 0);
        }
    }

    private void StartDash()
    {
        _isDashing = true;
        _dashTimer = DashDuration;
        _dashCooldownTimer = DashCooldown;

        // 确定冲刺方向
        float inputDirection = Input.GetAxis("move_left", "move_right");
        _dashDirection = inputDirection != 0 ? (int)Mathf.Sign(inputDirection) : (_animatedSprite.FlipH ? -1 : 1);

        // 冲刺时重置 Y 速度
        Velocity = new Vector2(Velocity.X, 0);

        // 播放冲刺音效
        _dashSound?.Play();

        // 发射信号
        EmitSignal(SignalName.DashStarted);
    }

    private void EndDash()
    {
        _isDashing = false;
        _dashDirection = 0;

        // 发射信号
        EmitSignal(SignalName.DashEnded);
    }

    private void UpdateCoyoteTime(float delta)
    {
        if (IsOnFloor())
        {
            _coyoteTimer = CoyoteTime;
            _wasOnFloor = true;
        }
        else
        {
            if (_wasOnFloor)
            {
                // 刚离开地面，开始计时
                _wasOnFloor = false;
            }
            else
            {
                _coyoteTimer -= delta;
            }
        }
    }

    private void UpdateJumpBuffer(float delta)
    {
        // 跳跃缓冲在 HandleJump 中处理
    }

    #endregion

    #region 动画处理

    private void UpdateAnimation()
    {
        if (_animatedSprite == null) return;

        // 冲刺动画
        if (_isDashing)
        {
            _animatedSprite.Play("dash");
            return;
        }

        // 墙壁滑动动画
        if (_isWallSliding)
        {
            _animatedSprite.Play("wall_slide");
            return;
        }

        // 跳跃和下落动画
        if (!IsOnFloor())
        {
            if (Velocity.Y < 0)
            {
                _animatedSprite.Play("jump");
            }
            else
            {
                _animatedSprite.Play("fall");
            }
        }
        else if (Mathf.Abs(Velocity.X) > 0)
        {
            _animatedSprite.Play("run");
        }
        else
        {
            _animatedSprite.Play("idle");
        }
    }

    private void FlipSprite()
    {
        if (_animatedSprite == null) return;

        if (Velocity.X != 0)
        {
            _animatedSprite.FlipH = Velocity.X < 0;
        }
    }

    private void UpdateParticles()
    {
        // 冲刺粒子效果
        if (_dashParticles != null)
        {
            _dashParticles.Emitting = _isDashing;
        }
    }

    #endregion

    #region 公共方法

    public void TakeDamage(int damage)
    {
        Health -= damage;
    }

    public void Heal(int amount)
    {
        Health += amount;
    }

    public void AddCoins(int amount)
    {
        Coins += amount;

        // 播放收集音效
        _coinSound?.Play();
    }

    public void ResetJumps()
    {
        _jumpCount = 0;
    }

    private void Die()
    {
        EmitSignal(SignalName.PlayerDied);

        // 禁用输入和物理处理
        SetPhysicsProcess(false);
        SetProcess(false);

        // 播放死亡动画
        if (_animatedSprite != null)
        {
            _animatedSprite.Play("die");
        }

        // 延迟后重新加载场景
        GetTree().CreateTimer(1.0f).Timeout += () =>
        {
            GetTree().ReloadCurrentScene();
        };
    }

    #endregion
}
