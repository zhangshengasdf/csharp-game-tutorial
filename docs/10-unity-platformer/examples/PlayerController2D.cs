using UnityEngine;

/// <summary>
/// 2D 平台跳跃完整玩家控制器
/// 整合：移动、跳跃、土狼时间、缓冲跳跃、动画状态
/// 对应教程：第08章（物理）+ 第09章（动画）→ 第10章（完整实现）
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerController2D : MonoBehaviour
{
    // ================================================================
    //  配置参数（Inspector 中可调）
    // ================================================================

    [Header("=== 移动 ===")]
    [Tooltip("水平移动速度")]
    [SerializeField] private float moveSpeed = 7f;

    [Tooltip("跳跃初速度")]
    [SerializeField] private float jumpForce = 14f;

    [Tooltip("跳跃松手后的速度衰减系数（0-1，越小跳越矮）")]
    [SerializeField] private float jumpCutMultiplier = 0.5f;

    [Header("=== 地面检测 ===")]
    [Tooltip("地面检测点（放在角色脚下空物体）")]
    [SerializeField] private Transform groundCheck;

    [Tooltip("检测圆半径")]
    [SerializeField] private float groundCheckRadius = 0.15f;

    [Tooltip("地面 Layer")]
    [SerializeField] private LayerMask groundLayer;

    [Header("=== 土狼时间 & 缓冲跳跃 ===")]
    [Tooltip("离开平台后仍可跳跃的时间（秒）")]
    [SerializeField] private float coyoteTime = 0.12f;

    [Tooltip("提前按跳跃键的缓冲时间（秒）")]
    [SerializeField] private float jumpBufferTime = 0.15f;

    [Header("=== 死亡 ===")]
    [Tooltip("死亡后弹起力度")]
    [SerializeField] private float deathBounceForce = 8f;

    [Tooltip("死亡后销毁延迟")]
    [SerializeField] private float destroyDelay = 2f;

    // ================================================================
    //  内部状态
    // ================================================================

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Collider2D bodyCollider;

    private float horizontalInput;
    private bool isGrounded;
    private bool wasGrounded;          // 上一帧是否在地面（用于落地检测）
    private float coyoteTimeCounter;   // 土狼时间计数器
    private float jumpBufferCounter;   // 跳跃缓冲计数器
    private bool isJumping;            // 是否正在跳跃上升
    private bool isDead;
    private bool facingRight = true;   // 朝向

    // Animator 参数 Hash（性能优化：避免每帧字符串比较）
    private static readonly int AnimSpeed       = Animator.StringToHash("Speed");
    private static readonly int AnimIsGrounded  = Animator.StringToHash("IsGrounded");
    private static readonly int AnimYVelocity   = Animator.StringToHash("YVelocity");
    private static readonly int AnimDie         = Animator.StringToHash("Die");

    // ================================================================
    //  属性（外部只读访问）
    // ================================================================

    /// <summary>是否在地面</summary>
    public bool IsGrounded => isGrounded;

    /// <summary>是否已死亡</summary>
    public bool IsDead => isDead;

    /// <summary>当前朝向（1 = 右，-1 = 左）</summary>
    public int FacingDirection => facingRight ? 1 : -1;

    // ================================================================
    //  生命周期
    // ================================================================

    private void Awake()
    {
        rb             = GetComponent<Rigidbody2D>();
        animator       = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bodyCollider   = GetComponent<Collider2D>();

        // 冻结旋转，防止角色翻倒
        rb.freezeRotation = true;
    }

    private void Update()
    {
        if (isDead) return;

        // ---- 输入 ----
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // ---- 地面检测 ----
        wasGrounded = isGrounded;
        isGrounded  = Physics2D.OverlapCircle(
            groundCheck.position, groundCheckRadius, groundLayer
        );

        // 落地事件（可用于播放落地音效/粒子）
        if (!wasGrounded && isGrounded)
        {
            OnLand();
        }

        // ---- 土狼时间 ----
        // 在地面时重置计数器；离开地面后开始倒计时
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            isJumping = false;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        // ---- 跳跃缓冲 ----
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // ---- 执行跳跃 ----
        if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
        {
            Jump();
        }

        // ---- 可变跳跃高度 ----
        // 松开跳跃键且正在上升 → 截断上升速度
        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * jumpCutMultiplier);
            coyoteTimeCounter = 0f; // 消耗土狼时间
        }

        // ---- 翻转朝向 ----
        if (horizontalInput > 0f && !facingRight)
            Flip();
        else if (horizontalInput < 0f && facingRight)
            Flip();

        // ---- 动画更新 ----
        UpdateAnimations();
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        // 水平移动（放在 FixedUpdate 与物理同步）
        rb.velocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.velocity.y
        );
    }

    // ================================================================
    //  跳跃
    // ================================================================

    private void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        jumpBufferCounter = 0f;
        coyoteTimeCounter = 0f;
        isJumping = true;

        // TODO: 播放跳跃音效
        // AudioManager.Instance?.PlaySFX("Jump");
    }

    /// <summary>落地回调</summary>
    private void OnLand()
    {
        isJumping = false;
        // TODO: 播放落地音效/粒子
        // AudioManager.Instance?.PlaySFX("Land");
    }

    // ================================================================
    //  翻转
    // ================================================================

    private void Flip()
    {
        facingRight = !facingRight;

        // 方法一：翻转 SpriteRenderer（推荐，不影响子物体）
        spriteRenderer.flipX = !facingRight;

        // 方法二：翻转 Transform.localScale（如果需要翻转子物体如地面检测点）
        // Vector3 scale = transform.localScale;
        // scale.x *= -1f;
        // transform.localScale = scale;
    }

    // ================================================================
    //  动画
    // ================================================================

    private void UpdateAnimations()
    {
        // Speed：用于 Idle ↔ Run 过渡 / Blend Tree
        animator.SetFloat(AnimSpeed, Mathf.Abs(horizontalInput));

        // IsGrounded：用于 Jump ↔ Fall 过渡
        animator.SetBool(AnimIsGrounded, isGrounded);

        // YVelocity：用于区分上升（Jump）和下落（Fall）
        animator.SetFloat(AnimYVelocity, rb.velocity.y);
    }

    // ================================================================
    //  死亡
    // ================================================================

    /// <summary>
    /// 玩家死亡（被敌人碰到、掉入陷阱等调用）
    /// </summary>
    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // 播放死亡动画
        animator.SetTrigger(AnimDie);

        // 死亡弹起效果
        rb.velocity = new Vector2(0f, deathBounceForce);

        // 禁用碰撞，防止重复触发
        bodyCollider.enabled = false;

        // 通知 GameManager
        GameManager.Instance?.OnPlayerDeath();

        // 延迟销毁
        Destroy(gameObject, destroyDelay);
    }

    /// <summary>
    /// 掉出地图（由 KillZone 触发）
    /// </summary>
    public void FallDeath()
    {
        if (isDead) return;
        isDead = true;

        // 直接销毁，不播放死亡动画
        bodyCollider.enabled = false;
        GameManager.Instance?.OnPlayerDeath();
        Destroy(gameObject, 0.5f);
    }

    // ================================================================
    //  Gizmos（编辑器可视化）
    // ================================================================

    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
