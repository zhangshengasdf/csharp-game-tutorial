using UnityEngine;

/// <summary>
/// 摄像机平滑跟随
/// 功能：平滑插值跟随目标、可选边界限制、死区
/// </summary>
public class CameraFollow : MonoBehaviour
{
    // ================================================================
    //  配置
    // ================================================================

    [Header("=== 跟随目标 ===")]
    [Tooltip("跟随的目标（通常是 Player）")]
    [SerializeField] private Transform target;

    [Tooltip("相对于目标的偏移量")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);

    [Header("=== 平滑参数 ===")]
    [Tooltip("跟随平滑度（越大越快跟上）")]
    [SerializeField] private float smoothSpeed = 8f;

    [Tooltip("是否使用平滑跟随（关闭则直接跟随）")]
    [SerializeField] private bool useSmoothing = true;

    [Header("=== 死区（Dead Zone）===")]
    [Tooltip("启用死区（目标在区域内移动时摄像机不动）")]
    [SerializeField] private bool useDeadZone;

    [Tooltip("死区宽高（世界单位）")]
    [SerializeField] private Vector2 deadZoneSize = new Vector2(1f, 0.5f);

    [Header("=== 边界限制 ===")]
    [Tooltip("启用摄像机边界")]
    [SerializeField] private bool useBounds;

    [Tooltip("X 轴最小值")]
    [SerializeField] private float minX = -10f;

    [Tooltip("X 轴最大值")]
    [SerializeField] private float maxX = 50f;

    [Tooltip("Y 轴最小值")]
    [SerializeField] private float minY = -5f;

    [Tooltip("Y 轴最大值")]
    [SerializeField] private float maxY = 20f;

    // ================================================================
    //  内部状态
    // ================================================================

    private Vector3 lastTargetPosition;
    private Vector3 currentVelocity; // SmoothDamp 需要的引用参数

    // ================================================================
    //  生命周期
    // ================================================================

    private void Start()
    {
        if (target == null)
        {
            // 尝试自动查找 Player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
            else
            {
                Debug.LogWarning("[CameraFollow] 未找到跟随目标，请设置 Target 或给 Player 添加 Player 标签");
                enabled = false;
                return;
            }
        }

        lastTargetPosition = target.position;

        // 初始化位置（直接跳到目标位置，避免开始时的平滑过渡）
        SnapToTarget();
    }

    private void LateUpdate()
    {
        // LateUpdate 确保在所有物体移动完成后再更新摄像机
        if (target == null) return;

        Vector3 desiredPosition = CalculateDesiredPosition();

        // 应用边界限制
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }

        // 平滑跟随
        if (useSmoothing)
        {
            // SmoothDamp 比 Lerp 更平滑，不会因帧率变化而抖动
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref currentVelocity,
                1f / smoothSpeed
            );
        }
        else
        {
            transform.position = desiredPosition;
        }
    }

    // ================================================================
    //  位置计算
    // ================================================================

    private Vector3 CalculateDesiredPosition()
    {
        Vector3 targetPos = target.position + offset;

        if (useDeadZone)
        {
            // 死区逻辑：只有目标超出死区范围时才跟随
            Vector3 currentPos = transform.position;
            float deltaX = targetPos.x - currentPos.x;
            float deltaY = targetPos.y - currentPos.y;

            // X 轴死区
            if (Mathf.Abs(deltaX) > deadZoneSize.x * 0.5f)
            {
                targetPos.x = currentPos.x + deltaX - Mathf.Sign(deltaX) * deadZoneSize.x * 0.5f;
            }
            else
            {
                targetPos.x = currentPos.x;
            }

            // Y 轴死区
            if (Mathf.Abs(deltaY) > deadZoneSize.y * 0.5f)
            {
                targetPos.y = currentPos.y + deltaY - Mathf.Sign(deltaY) * deadZoneSize.y * 0.5f;
            }
            else
            {
                targetPos.y = currentPos.y;
            }

            targetPos.z = offset.z; // Z 轴始终固定
        }

        return targetPos;
    }

    // ================================================================
    //  公共方法
    // ================================================================

    /// <summary>立即跳到目标位置（无平滑过渡）</summary>
    public void SnapToTarget()
    {
        if (target == null) return;

        Vector3 targetPos = target.position + offset;
        targetPos.z = offset.z;
        transform.position = targetPos;
    }

    /// <summary>设置新的跟随目标</summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    /// <summary>设置边界（运行时动态调整）</summary>
    public void SetBounds(float newMinX, float newMaxX, float newMinY, float newMaxY)
    {
        useBounds = true;
        minX = newMinX;
        maxX = newMaxX;
        minY = newMinY;
        maxY = newMaxY;
    }

    // ================================================================
    //  Gizmos
    // ================================================================

    private void OnDrawGizmosSelected()
    {
        // 绘制死区范围
        if (useDeadZone)
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawWireCube(transform.position, deadZoneSize);
        }

        // 绘制边界范围
        if (useBounds)
        {
            Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
            Vector3 center = new Vector3(
                (minX + maxX) * 0.5f,
                (minY + maxY) * 0.5f,
                0f
            );
            Vector3 size = new Vector3(
                maxX - minX,
                maxY - minY,
                0f
            );
            Gizmos.DrawWireCube(center, size);
        }
    }
}
