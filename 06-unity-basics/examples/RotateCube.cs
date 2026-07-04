// RotateCube.cs
// 使立方体持续旋转的脚本
// 挂载到任意 GameObject 上即可生效
// 适用于 Unity 2022 LTS+

using UnityEngine;

/// <summary>
/// 旋转立方体脚本 — 第一个 Unity 脚本示例
/// 
/// 使用方法:
/// 1. 创建一个 Cube (GameObject → 3D Object → Cube)
/// 2. 将此脚本拖拽到 Cube 上
/// 3. 在 Inspector 中调整旋转参数
/// 4. 点击 Play 查看效果
/// </summary>
public class RotateCube : MonoBehaviour
{
    [Header("旋转设置")]
    [Tooltip("每秒旋转的度数")]
    [Range(1f, 360f)]
    public float speed = 50f;

    [Tooltip("是否绕 X 轴旋转")]
    public bool rotateX = false;

    [Tooltip("是否绕 Y 轴旋转")]
    public bool rotateY = true;

    [Tooltip("是否绕 Z 轴旋转")]
    public bool rotateZ = false;

    [Header("高级设置")]
    [Tooltip("是否使用局部坐标系（true）还是世界坐标系（false）")]
    public bool useLocalSpace = true;

    [Tooltip("是否启用正弦波动画（速度会周期性变化）")]
    public bool useSinAnimation = false;

    [Tooltip("正弦波振幅（仅在启用动画时有效）")]
    [Range(0.1f, 5f)]
    public float sinAmplitude = 1f;

    [Tooltip("正弦波频率（仅在启用动画时有效）")]
    [Range(0.1f, 5f)]
    public float sinFrequency = 1f;

    // 私有变量
    private Vector3 rotationAxis;
    private float currentSpeed;

    /// <summary>
    /// 初始化 — 游戏开始时执行一次
    /// </summary>
    void Start()
    {
        UpdateRotationAxis();
        Debug.Log($"RotateCube 已启动！旋转速度: {speed}°/秒");
    }

    /// <summary>
    /// 每帧更新 — 游戏循环的核心
    /// </summary>
    void Update()
    {
        // 更新旋转轴（允许运行时修改）
        UpdateRotationAxis();

        // 计算当前速度
        currentSpeed = speed;

        // 如果启用正弦波动画
        if (useSinAnimation)
        {
            // sin 函数产生 -1 到 1 的值，我们映射到 0 到振幅
            float sinValue = Mathf.Sin(Time.time * sinFrequency * Mathf.PI * 2f);
            currentSpeed = speed * (1f + sinValue * sinAmplitude);
        }

        // 执行旋转
        // Time.deltaTime 确保帧率无关的恒定速度
        float rotationAmount = currentSpeed * Time.deltaTime;

        if (useLocalSpace)
        {
            // 局部坐标系旋转（相对于物体自身）
            transform.Rotate(rotationAxis, rotationAmount, Space.Self);
        }
        else
        {
            // 世界坐标系旋转（相对于世界）
            transform.Rotate(rotationAxis, rotationAmount, Space.World);
        }
    }

    /// <summary>
    /// 更新旋转轴向量
    /// </summary>
    private void UpdateRotationAxis()
    {
        rotationAxis = new Vector3(
            rotateX ? 1f : 0f,
            rotateY ? 1f : 0f,
            rotateZ ? 1f : 0f
        );

        // 防止零向量（如果三个轴都没选，默认绕 Y 轴）
        if (rotationAxis == Vector3.zero)
        {
            rotationAxis = Vector3.up;
            rotateY = true;
        }
    }

    /// <summary>
    /// 在 Inspector 中绘制辅助信息
    /// </summary>
    void OnDrawGizmosSelected()
    {
        // 选中物体时显示旋转轴
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(
            transform.position,
            transform.position + rotationAxis * 2f
        );
    }

    /// <summary>
    /// 公共方法：设置旋转速度
    /// 可以被其他脚本调用
    /// </summary>
    /// <param name="newSpeed">新的旋转速度</param>
    public void SetSpeed(float newSpeed)
    {
        speed = Mathf.Clamp(newSpeed, 0f, 360f);
    }

    /// <summary>
    /// 公共方法：切换旋转方向
    /// </summary>
    public void ToggleDirection()
    {
        speed = -speed;
    }

    /// <summary>
    /// 公共方法：暂停/恢复旋转
    /// </summary>
    public void TogglePause()
    {
        enabled = !enabled;
    }
}
