using UnityEngine;

/// <summary>
/// 2D 平台角色控制器
///
/// 功能：
/// - 左右移动（Rigidbody2D.velocity）
/// - 跳跃（可变高度：按住跳高、松开跳低）
/// - 地面检测（OverlapCircle）
/// - 角色翻转（SpriteRenderer.flipX）
/// - 动画控制（Animator 参数同步）
///
/// 使用方法：
/// 1. 挂载到角色 GameObject 上
/// 2. 确保角色有 Rigidbody2D + CapsuleCollider2D
/// 3. 创建 GroundCheck 子物体放在角色脚底
/// 4. 设置 Ground Layer（地面所在的层）
/// </summary>
public class PlayerController2D : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector 配置
    // ──────────────────────────────────────────────

    [Header("移动")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float acceleration = 50f;     // 加速度
    [SerializeField] private float deceleration = 50f;     // 减速度
    [SerializeField] private float velPower = 0.9f;        // 速度曲线幂次

    [Header("跳跃")]
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private float jumpCutMultiplier = 0.5f;   // 松开跳跃键时的速度倍率
    [SerializeField] private float fallMultiplier = 2.5f;      // 下落重力倍率
    [SerializeField] private float maxFallSpeed = -20f;        // 最大下落速度
    [SerializeField] private float coyoteTime = 0.1f;         // 土狼时间（离开地面后仍可跳跃的窗口）
    [SerializeField] private float jumpBufferTime = 0.15f;     // 跳跃缓冲（提前按跳跃键的窗口）

    [Header("地面检测")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("墙壁检测")]
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckDistance = 0.3f;

    [Header("粒子效果（可选）")]
    [SerializeField] private ParticleSystem jumpDust;
    [SerializeField] private ParticleSystem landDust;

    // ──────────────────────────────────────────────
    //  私有状态
    // ──────────────────────────────────────────────

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;

    private float moveInput;
    private bool isGrounded;
    private bool wasGrounded;
    private bool isTouchingWall;

    // 跳跃辅助计时器
    private float coyoteTimeCounter;    // 土狼时间计数器
    private float jumpBufferCounter;    // 跳跃缓冲计数器
    private bool isJumping;

    // 动画参数 Hash（比字符串比较更高效）
    private static readonly int AnimSpeed = Animator.StringToHash("Speed");
    private static readonly int AnimIsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int AnimIsJumping = Animator.StringToHash("IsJumping");
    private static readonly int AnimIsFalling = Animator.StringToHash("IsFalling");
    private static readonly int AnimYVelocity = Animator.StringToHash("YVelocity");

    // ──────────────────────────────────────────────
    //  Unity 生命周期
    // ──────────────────────────────────────────────

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (rb == null)
            Debug.LogError("[PlayerController2D] 缺少 Rigidbody2D 组件！", this);
        if (groundCheck == null)
            Debug.LogError("[PlayerController2D] 未设置 GroundCheck！", this);
    }

    private void Update()
    {
        // ── 输入 ──
        moveInput = Input.GetAxisRaw("Horizontal");

        // ── 地面检测 ──
        wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // ── 着地瞬间效果 ──
        if (!wasGrounded && isGrounded)
        {
            OnLand();
        }

        // ── 土狼时间 ──
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // ── 跳跃缓冲 ──
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // ── 跳跃执行 ──
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f && !isJumping)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;
            isJumping = true;

            // 粒子效果
            if (jumpDust != null) jumpDust.Play();
        }

        // ── 可变跳跃高度：松开跳跃键时截断上升速度 ──
        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * jumpCutMultiplier);
            coyoteTimeCounter = 0f;
        }

        // ── 重置跳跃状态 ──
        if (isGrounded && rb.velocity.y <= 0f)
        {
            isJumping = false;
        }

        // ── 角色翻转 ──
        if (moveInput != 0f)
        {
            sr.flipX = moveInput < 0f;
        }

        // ── 墙壁检测（用于墙跳扩展） ──
        if (wallCheck != null)
        {
            float wallDir = sr.flipX ? -1f : 1f;
            isTouchingWall = Physics2D.Raycast(
                wallCheck.position,
                Vector2.right * wallDir,
                wallCheckDistance,
                groundLayer
            );
        }

        // ── 动画 ──
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        // ── 水平移动 ──
        // 使用加速度模型而非直接设置速度，手感更平滑
        float targetSpeed = moveInput * moveSpeed;
        float speedDiff = targetSpeed - rb.velocity.x;
        float accelRate = Mathf.Abs(targetSpeed) > 0.01f ? acceleration : deceleration;
        float movement = Mathf.Pow(Mathf.Abs(speedDiff) * accelRate, velPower)
                         * Mathf.Sign(speedDiff);
        rb.velocity = new Vector2(rb.velocity.x + movement * Time.fixedDeltaTime, rb.velocity.y);

        // ── 改善跳跃手感 ──
        // 下落时增加重力，让跳跃弧线更紧凑
        if (rb.velocity.y < 0f)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime;
            // 限制最大下落速度
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Max(rb.velocity.y, maxFallSpeed));
        }
    }

    // ──────────────────────────────────────────────
    //  辅助方法
    // ──────────────────────────────────────────────

    /// <summary>
    /// 着地瞬间回调
    /// </summary>
    private void OnLand()
    {
        if (landDust != null) landDust.Play();
    }

    /// <summary>
    /// 更新 Animator 参数
    /// </summary>
    private void UpdateAnimator()
    {
        if (animator == null) return;

        animator.SetFloat(AnimSpeed, Mathf.Abs(moveInput));
        animator.SetBool(AnimIsGrounded, isGrounded);
        animator.SetBool(AnimIsJumping, rb.velocity.y > 0.1f && !isGrounded);
        animator.SetBool(AnimIsFalling, rb.velocity.y < -0.1f && !isGrounded);
        animator.SetFloat(AnimYVelocity, rb.velocity.y);
    }

    /// <summary>
    /// 是否接触墙壁（供外部脚本读取，如墙跳）
    /// </summary>
    public bool IsTouchingWall => isTouchingWall;

    /// <summary>
    /// 是否在地面上（供外部脚本读取）
    /// </summary>
    public bool IsGrounded => isGrounded;

    /// <summary>
    /// 当前移动输入方向（供动画或其他系统读取）
    /// </summary>
    public float MoveInput => moveInput;

    // ──────────────────────────────────────────────
    //  Gizmos 可视化
    // ──────────────────────────────────────────────

    private void OnDrawGizmosSelected()
    {
        // 地面检测范围
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        // 墙壁检测范围
        if (wallCheck != null)
        {
            float wallDir = (sr != null && sr.flipX) ? -1f : 1f;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(
                wallCheck.position,
                wallCheck.position + Vector3.right * wallDir * wallCheckDistance
            );
        }
    }
}
