// PlayerMovement.cs
// 简单的 WASD 移动脚本
// 适用于 Unity 2022 LTS+

using UnityEngine;

/// <summary>
/// 玩家移动脚本 — 支持 WASD 移动和空格跳跃
/// 
/// 使用方法:
/// 1. 创建一个 Cube 或 Capsule 作为玩家
/// 2. 将此脚本挂载到玩家对象上
/// 3. 确保场景中有地面（Plane）
/// 4. 点击 Play 测试移动
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Header("移动设置")]
    [Tooltip("移动速度")]
    [Range(1f, 20f)]
    public float moveSpeed = 5f;

    [Tooltip("旋转速度")]
    [Range(50f, 300f)]
    public float rotationSpeed = 100f;

    [Header("跳跃设置")]
    [Tooltip("跳跃力度")]
    [Range(1f, 20f)]
    public float jumpForce = 8f;

    [Tooltip("地面检测距离")]
    [Range(0.1f, 2f)]
    public float groundCheckDistance = 0.2f;

    [Tooltip("地面层级")]
    public LayerMask groundLayer;

    [Header("摄像机设置")]
    [Tooltip("跟随的摄像机（可选）")]
    public Transform cameraTransform;

    [Tooltip("摄像机跟随偏移")]
    public Vector3 cameraOffset = new Vector3(0, 5, -8);

    [Tooltip("摄像机跟随速度")]
    [Range(1f, 20f)]
    public float cameraFollowSpeed = 5f;

    // 私有变量
    private Rigidbody rb;
    private bool isGrounded;
    private Vector3 moveDirection;

    /// <summary>
    /// 初始化
    /// </summary>
    void Start()
    {
        // 获取 Rigidbody 组件
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("PlayerMovement 需要 Rigidbody 组件！请添加 Rigidbody。");
            enabled = false;
            return;
        }

        // 锁定鼠标光标（FPS 游戏常用）
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;

        // 如果没有指定摄像机，尝试找到主摄像机
        if (cameraTransform == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                cameraTransform = mainCam.transform;
            }
        }

        Debug.Log("PlayerMovement 已启动！使用 WASD 移动，空格跳跃。");
    }

    /// <summary>
    /// 固定时间间隔更新 — 用于物理计算
    /// </summary>
    void FixedUpdate()
    {
        HandleMovement();
    }

    /// <summary>
    /// 每帧更新 — 用于输入检测和非物理逻辑
    /// </summary>
    void Update()
    {
        HandleJumpInput();
        UpdateCamera();
    }

    /// <summary>
    /// 处理移动
    /// </summary>
    private void HandleMovement()
    {
        // 获取输入
        float horizontal = Input.GetAxis("Horizontal");  // A/D
        float vertical = Input.GetAxis("Vertical");      // W/S

        // 计算移动方向（相对于世界坐标）
        moveDirection = new Vector3(horizontal, 0f, vertical).normalized;

        // 如果有摄像机，根据摄像机朝向调整移动方向
        if (cameraTransform != null)
        {
            Vector3 cameraForward = cameraTransform.forward;
            Vector3 cameraRight = cameraTransform.right;

            // 忽略 Y 轴（不让摄像机俯仰影响移动）
            cameraForward.y = 0f;
            cameraRight.y = 0f;
            cameraForward.Normalize();
            cameraRight.Normalize();

            // 将输入转换为摄像机空间的移动方向
            moveDirection = cameraForward * vertical + cameraRight * horizontal;
            moveDirection.Normalize();
        }

        // 应用移动
        if (moveDirection.magnitude > 0.1f)
        {
            // 移动
            Vector3 movement = moveDirection * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + movement);

            // 面向移动方向（平滑旋转）
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );
        }
    }

    /// <summary>
    /// 处理跳跃输入
    /// </summary>
    private void HandleJumpInput()
    {
        // 检测是否在地面上
        isGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            groundCheckDistance,
            groundLayer
        );

        // 按空格跳跃
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            Debug.Log("跳跃！");
        }
    }

    /// <summary>
    /// 更新摄像机位置
    /// </summary>
    private void UpdateCamera()
    {
        if (cameraTransform == null) return;

        // 计算目标位置
        Vector3 targetPosition = transform.position + cameraOffset;

        // 平滑跟随
        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            targetPosition,
            cameraFollowSpeed * Time.deltaTime
        );

        // 摄像机看向玩家
        cameraTransform.LookAt(transform.position + Vector3.up * 1f);
    }

    /// <summary>
    /// 绘制地面检测辅助线
    /// </summary>
    void OnDrawGizmosSelected()
    {
        // 绘制地面检测射线
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawLine(
            transform.position,
            transform.position + Vector3.down * groundCheckDistance
        );
    }

    /// <summary>
    /// 公共方法：设置移动速度
    /// </summary>
    public void SetSpeed(float newSpeed)
    {
        moveSpeed = Mathf.Clamp(newSpeed, 0f, 20f);
    }

    /// <summary>
    /// 公共方法：获取当前是否在地面上
    /// </summary>
    public bool IsGrounded()
    {
        return isGrounded;
    }

    /// <summary>
    /// 公共方法：获取当前移动方向
    /// </summary>
    public Vector3 GetMoveDirection()
    {
        return moveDirection;
    }
}
