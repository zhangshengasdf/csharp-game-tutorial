using Godot;

/// <summary>
/// Godot 版巡逻敌人
/// 功能：左右巡逻、边沿检测转向、踩头消灭、碰撞致死
/// 对应 Unity 版：第10章 PatrolEnemy.cs
/// 
/// 关键差异：
///   - 巡逻: CharacterBody2D + Velocity + MoveAndSlide（与玩家相同）
///   - 边沿/墙壁检测: RayCast2D 节点（非 Physics2D.Raycast 代码）
///   - 踩头判定: 位置比较（非 ContactPoint2D.normal，因 Godot 无等效 API）
///   - 翻转: FlipH + 翻转 RayCast2D 位置
///   - 销毁: QueueFree()（非 Destroy）
/// </summary>
public partial class PatrolEnemy : CharacterBody2D
{
    // ================================================================
    //  导出属性
    // ================================================================

    [Export(PropertyHint.Range, "20,300,10")]
    public float MoveSpeed { get; set; } = 60.0f;

    [Export(PropertyHint.Range, "50,500,10")]
    public float StompBounceForce { get; set; } = 300.0f;

    [Export(PropertyHint.Range, "1,200,10")]
    public int ScoreValue { get; set; } = 100;

    // ================================================================
    //  私有变量
    // ================================================================

    private AnimatedSprite2D _animatedSprite;
    private CollisionShape2D _collisionShape;
    private RayCast2D _edgeCheck;
    private RayCast2D _wallCheck;

    private int _moveDirection = 1; // 1 = 右, -1 = 左
    private bool _isDead;

    // ================================================================
    //  生命周期
    // ================================================================

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
        _edgeCheck = GetNode<RayCast2D>("EdgeCheck");
        _wallCheck = GetNode<RayCast2D>("WallCheck");

        AddToGroup("enemies");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_isDead) return;

        // ---- 重力 ----
        if (!IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + 980.0f * (float)delta);
        }
        else
        {
            Velocity = new Vector2(Velocity.X, 0);
        }

        // ---- 巡逻移动 ----
        Velocity = new Vector2(_moveDirection * MoveSpeed, Velocity.Y);

        // ---- 边沿/墙壁检测 ----
        if (!_edgeCheck.IsColliding() || _wallCheck.IsColliding())
        {
            Flip();
        }

        // ---- 移动并获取碰撞信息 ----
        // MoveAndSlide 后可以检查碰撞
        MoveAndSlide();

        // 检查与玩家的碰撞
        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            KinematicCollision2D collision = GetSlideCollision(i);
            Node collider = collision.GetCollider() as Node;

            if (collider != null && collider.IsInGroup("player"))
            {
                HandlePlayerCollision(collider as Player, collision);
                break;
            }
        }
    }

    private void HandlePlayerCollision(Player player, KinematicCollision2D collision)
    {
        if (player == null || player.IsDead) return;

        // 踩头判定：
        // Godot Y 轴向下为正，玩家在上方 = 玩家 GlobalPosition.Y < 敌人 GlobalPosition.Y
        // 玩家正在下落 = player.Velocity.Y > 0（向下 = 正值）
        Vector2 playerPos = player.GlobalPosition;
        Vector2 enemyPos = GlobalPosition;

        bool isStomped = player.Velocity.Y > 0  // 玩家正在下落
                         && playerPos.Y < enemyPos.Y - 8;  // 玩家在敌人上方

        if (isStomped)
        {
            // ---- 踩头成功：敌人死亡 ----
            Die();

            // 玩家弹起（Y 轴向上 = 负值）
            player.Velocity = new Vector2(player.Velocity.X, -StompBounceForce);

            // 加分
            GameManager.Instance?.AddScore(ScoreValue);
        }
        else
        {
            // ---- 碰撞侧面：玩家死亡 ----
            player.Die();
        }
    }

    // ================================================================
    //  转向
    // ================================================================

    private void Flip()
    {
        _moveDirection *= -1;
        _animatedSprite.FlipH = _moveDirection < 0;

        // 翻转 RayCast2D 位置（使其始终在"前方"脚下/前方）
        FlipCheckPosition(_edgeCheck);
        FlipCheckPosition(_wallCheck);
    }

    private void FlipCheckPosition(RayCast2D raycast)
    {
        if (raycast == null) return;
        var pos = raycast.Position;
        pos.X = Mathf.Abs(pos.X) * _moveDirection;
        raycast.Position = pos;
    }

    // ================================================================
    //  死亡
    // ================================================================

    private void Die()
    {
        _isDead = true;

        // 停止移动
        Velocity = Vector2.Zero;

        // 禁用碰撞
        _collisionShape.SetDeferred("disabled", true);

        // 视觉反馈：半透明 + 缩小
        Modulate = new Color(1, 1, 1, 0.4f);
        Scale = new Vector2(Scale.X, Scale.Y * 0.5f);

        // 延迟销毁
        GetTree().CreateTimer(1.0).Timeout += QueueFree;
    }
}
