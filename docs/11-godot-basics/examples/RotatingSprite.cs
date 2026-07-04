using Godot;

/// <summary>
/// 旋转精灵示例 —— 展示 Godot C# 脚本的基本结构
///
/// 使用方法：
/// 1. 创建一个 Sprite2D 节点
/// 2. 给节点附加此脚本
/// 3. 在检查器中调整 RotateSpeed 属性
/// 4. 运行场景，观察精灵旋转
///
/// 知识点：
/// - [Export] 特性：在编辑器检查器中暴露属性
/// - _Ready()：节点进入场景树时调用（类似 Unity Start）
/// - _Process(double delta)：每帧调用（类似 Unity Update）
/// - Rotation：旋转弧度（不是角度！）
/// - RotationDegrees：旋转角度（更直观）
/// </summary>
public partial class RotatingSprite : Sprite2D
{
    // ============================================================
    // 导出属性 —— 在编辑器检查器中可调节
    // ============================================================

    /// <summary>
    /// 旋转速度（度/秒）
    /// [Export] 类似 Unity 的 [SerializeField]
    /// </summary>
    [Export]
    public float RotateSpeed { get; set; } = 90.0f;

    /// <summary>
    /// 是否自动旋转
    /// </summary>
    [Export]
    public bool AutoRotate { get; set; } = true;

    /// <summary>
    /// 旋转方向：1 = 顺时针，-1 = 逆时针
    /// </summary>
    [Export]
    public int RotateDirection { get; set; } = 1;

    // ============================================================
    // 私有变量
    // ============================================================

    private float _currentAngle = 0.0f;
    private bool _isPaused = false;

    // ============================================================
    // 生命周期方法
    // ============================================================

    /// <summary>
    /// _Ready: 节点进入场景树时调用
    /// 类似 Unity 的 Awake() + Start()
    /// </summary>
    public override void _Ready()
    {
        GD.Print("=== RotatingSprite 已准备就绪！===");
        GD.Print($"旋转速度: {RotateSpeed} 度/秒");
        GD.Print($"自动旋转: {AutoRotate}");
        GD.Print($"旋转方向: {(RotateDirection > 0 ? "顺时针" : "逆时针")}");
        GD.Print("按 P 暂停/恢复旋转");
        GD.Print("按 R 重置旋转角度");
        GD.Print("按 +/- 调整旋转速度");
    }

    /// <summary>
    /// _Process: 每帧调用
    /// 类似 Unity 的 Update()
    ///
    /// 注意：参数是 double 不是 float！
    /// </summary>
    public override void _Process(double delta)
    {
        // 处理输入
        HandleInput();

        // 旋转
        if (AutoRotate && !_isPaused)
        {
            // 方式一：使用 RotationDegrees（角度，更直观）
            _currentAngle += RotateSpeed * RotateDirection * (float)delta;

            // 保持在 0-360 范围内
            if (_currentAngle > 360.0f)
                _currentAngle -= 360.0f;
            if (_currentAngle < 0.0f)
                _currentAngle += 360.0f;

            RotationDegrees = _currentAngle;

            // 方式二：使用 Rotation（弧度，Godot 内部使用）
            // Rotation += Mathf.DegToRad(RotateSpeed * RotateDirection * (float)delta);
        }
    }

    // ============================================================
    // 输入处理
    // ============================================================

    /// <summary>
    /// 处理键盘输入
    /// </summary>
    private void HandleInput()
    {
        // P 键：暂停/恢复
        if (Input.IsKeyPressed(Key.P))
        {
            _isPaused = !_isPaused;
            GD.Print($"旋转已{(_isPaused ? "暂停" : "恢复")}");
        }

        // R 键：重置
        if (Input.IsKeyPressed(Key.R))
        {
            _currentAngle = 0.0f;
            RotationDegrees = 0.0f;
            GD.Print("旋转已重置");
        }

        // + 键：加速
        if (Input.IsKeyPressed(Key.Equal) || Input.IsKeyPressed(Key.KpAdd))
        {
            RotateSpeed += 10.0f;
            GD.Print($"旋转速度: {RotateSpeed} 度/秒");
        }

        // - 键：减速
        if (Input.IsKeyPressed(Key.Minus) || Input.IsKeyPressed(Key.KpSubtract))
        {
            RotateSpeed = Mathf.Max(0.0f, RotateSpeed - 10.0f);
            GD.Print($"旋转速度: {RotateSpeed} 度/秒");
        }

        // 空格键：反转方向
        if (Input.IsKeyPressed(Key.Space))
        {
            RotateDirection *= -1;
            GD.Print($"旋转方向: {(RotateDirection > 0 ? "顺时针" : "逆时针")}");
        }
    }

    // ============================================================
    // 公共方法 —— 可以被其他脚本调用
    // ============================================================

    /// <summary>
    /// 设置旋转速度
    /// </summary>
    /// <param name="speed">新的旋转速度（度/秒）</param>
    public void SetRotateSpeed(float speed)
    {
        RotateSpeed = speed;
        GD.Print($"旋转速度已设置为: {speed} 度/秒");
    }

    /// <summary>
    /// 切换旋转状态
    /// </summary>
    public void ToggleRotation()
    {
        _isPaused = !_isPaused;
        GD.Print($"旋转已{(_isPaused ? "暂停" : "恢复")}");
    }

    /// <summary>
    /// 重置旋转
    /// </summary>
    public void ResetRotation()
    {
        _currentAngle = 0.0f;
        RotationDegrees = 0.0f;
        GD.Print("旋转已重置");
    }

    /// <summary>
    /// 获取当前角度
    /// </summary>
    /// <returns>当前旋转角度（度）</returns>
    public float GetCurrentAngle()
    {
        return _currentAngle;
    }

    /// <summary>
    /// 检查是否正在旋转
    /// </summary>
    /// <returns>是否正在旋转</returns>
    public bool IsRotating()
    {
        return AutoRotate && !_isPaused;
    }
}
