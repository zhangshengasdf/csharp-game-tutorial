using Godot;

/// <summary>
/// 点击移动示例 —— 鼠标点击到哪里，精灵就移动到哪里
///
/// 使用方法：
/// 1. 创建一个 Sprite2D 节点
/// 2. 给节点附加此脚本
/// 3. 在项目设置 > 输入映射中添加 "click" 动作（绑定鼠标左键）
/// 4. 运行场景，点击鼠标移动精灵
///
/// 知识点：
/// - Input.IsActionJustPressed()：检测输入动作
/// - GetGlobalMousePosition()：获取鼠标全局位置
/// - Vector2.Lerp()：线性插值实现平滑移动
/// - Position.DistanceTo()：计算两点距离
/// - [Export] 属性：在编辑器中可调节参数
/// </summary>
public partial class ClickMover : Sprite2D
{
    // ============================================================
    // 导出属性 —— 在编辑器检查器中可调节
    // ============================================================

    /// <summary>
    /// 移动速度（像素/秒）
    /// </summary>
    [Export]
    public float MoveSpeed { get; set; } = 300.0f;

    /// <summary>
    /// 到达目标的距离阈值（像素）
    /// </summary>
    [Export]
    public float ArrivalThreshold { get; set; } = 5.0f;

    /// <summary>
    /// 是否启用平滑移动（Lerp）
    /// </summary>
    [Export]
    public bool UseSmoothMovement { get; set; } = true;

    /// <summary>
    /// 平滑移动的插值系数（0-1，越大越快）
    /// </summary>
    [Export]
    public float SmoothFactor { get; set; } = 0.1f;

    /// <summary>
    /// 移动时的缩放倍数
    /// </summary>
    [Export]
    public float MoveScale { get; set; } = 1.2f;

    // ============================================================
    // 私有变量
    // ============================================================

    private Vector2 _targetPosition;
    private bool _isMoving = false;
    private Vector2 _originalScale;
    private Vector2 _currentVelocity;

    // ============================================================
    // 生命周期方法
    // ============================================================

    /// <summary>
    /// _Ready: 节点进入场景树时调用
    /// </summary>
    public override void _Ready()
    {
        // 初始目标为当前位置
        _targetPosition = Position;
        _originalScale = Scale;

        GD.Print("=== ClickMover 已准备就绪！===");
        GD.Print("点击鼠标移动精灵");
        GD.Print("按 M 切换移动模式（平滑/线性）");
        GD.Print("按 S 切换缩放动画");
        GD.Print("按 C 清除目标（停止移动）");
    }

    /// <summary>
    /// _Process: 每帧调用
    /// </summary>
    public override void _Process(double delta)
    {
        // 处理输入
        HandleInput();

        // 移动逻辑
        HandleMovement(delta);

        // 更新视觉效果
        UpdateVisuals(delta);
    }

    // ============================================================
    // 输入处理
    // ============================================================

    /// <summary>
    /// 处理键盘和鼠标输入
    /// </summary>
    private void HandleInput()
    {
        // 鼠标点击：设置目标位置
        if (Input.IsActionJustPressed("click"))
        {
            _targetPosition = GetGlobalMousePosition();
            _isMoving = true;
            GD.Print($"目标位置: {_targetPosition}");
        }

        // M 键：切换移动模式
        if (Input.IsKeyPressed(Key.M))
        {
            UseSmoothMovement = !UseSmoothMovement;
            GD.Print($"移动模式: {(UseSmoothMovement ? "平滑" : "线性")}");
        }

        // C 键：清除目标
        if (Input.IsKeyPressed(Key.C))
        {
            _isMoving = false;
            _targetPosition = Position;
            GD.Print("已停止移动");
        }

        // 右键：瞬移到鼠标位置
        if (Input.IsActionJustPressed("right_click"))
        {
            Position = GetGlobalMousePosition();
            _isMoving = false;
            GD.Print($"瞬移到: {Position}");
        }
    }

    // ============================================================
    // 移动逻辑
    // ============================================================

    /// <summary>
    /// 处理移动逻辑
    /// </summary>
    /// <param name="delta">帧间隔时间</param>
    private void HandleMovement(double delta)
    {
        if (!_isMoving)
            return;

        // 计算到目标的距离
        float distance = Position.DistanceTo(_targetPosition);

        // 到达目标
        if (distance < ArrivalThreshold)
        {
            Position = _targetPosition;
            _isMoving = false;
            GD.Print("已到达目标位置");
            return;
        }

        if (UseSmoothMovement)
        {
            // 平滑移动（Lerp）
            // 到达目标时自动减速
            Position = Position.Lerp(_targetPosition, SmoothFactor);
        }
        else
        {
            // 线性移动
            // 匀速移动到目标
            Vector2 direction = (_targetPosition - Position).Normalized();
            Position += direction * MoveSpeed * (float)delta;
        }
    }

    // ============================================================
    // 视觉效果
    // ============================================================

    /// <summary>
    /// 更新视觉效果（缩放动画）
    /// </summary>
    /// <param name="delta">帧间隔时间</param>
    private void UpdateVisuals(double delta)
    {
        // 缩放动画
        if (_isMoving)
        {
            // 移动时稍微放大
            Vector2 targetScale = _originalScale * MoveScale;
            Scale = Scale.Lerp(targetScale, 0.1f);
        }
        else
        {
            // 停止时恢复原始大小
            Scale = Scale.Lerp(_originalScale, 0.1f);
        }
    }

    // ============================================================
    // 公共方法 —— 可以被其他脚本调用
    // ============================================================

    /// <summary>
    /// 设置移动目标
    /// </summary>
    /// <param name="target">目标位置（全局坐标）</param>
    public void SetTarget(Vector2 target)
    {
        _targetPosition = target;
        _isMoving = true;
        GD.Print($"目标位置已设置: {target}");
    }

    /// <summary>
    /// 停止移动
    /// </summary>
    public void StopMoving()
    {
        _isMoving = false;
        _targetPosition = Position;
        GD.Print("移动已停止");
    }

    /// <summary>
    /// 瞬移到指定位置
    /// </summary>
    /// <param name="position">目标位置</param>
    public void TeleportTo(Vector2 position)
    {
        Position = position;
        _isMoving = false;
        GD.Print($"瞬移到: {position}");
    }

    /// <summary>
    /// 检查是否正在移动
    /// </summary>
    /// <returns>是否正在移动</returns>
    public bool IsMoving()
    {
        return _isMoving;
    }

    /// <summary>
    /// 获取到目标的距离
    /// </summary>
    /// <returns>到目标的距离（像素）</returns>
    public float GetDistanceToTarget()
    {
        return _isMoving ? Position.DistanceTo(_targetPosition) : 0.0f;
    }

    /// <summary>
    /// 获取目标位置
    /// </summary>
    /// <returns>目标位置</returns>
    public Vector2 GetTargetPosition()
    {
        return _targetPosition;
    }
}
