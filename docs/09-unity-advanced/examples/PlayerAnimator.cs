using UnityEngine;

/// <summary>
/// 角色动画控制器
/// 功能：管理角色的待机、跑步、跳跃、下落、攻击、受伤动画
///
/// Animator Controller 设置步骤：
/// 1. 创建 Animator Controller，拖到角色的 Animator 组件
/// 2. 创建 Animation Clip：Idle, Run, Jump, Fall, Attack, Hurt, Die
/// 3. 在 Animator 窗口中：
///    - 设置 Entry → Idle（默认状态）
///    - 创建 Parameters（见下方参数列表）
///    - 创建 Transitions 并设置条件
/// 4. 挂载此脚本到角色 GameObject
///
/// 参数列表（在 Animator 中创建）：
/// - Speed: Float（移动速度）
/// - IsGrounded: Bool（是否在地面）
/// - IsJumping: Bool（是否在跳跃上升中）
/// - IsFalling: Bool（是否在下落中）
/// - Attack: Trigger（攻击触发器）
/// - Hurt: Trigger（受伤触发器）
/// - Die: Trigger（死亡触发器）
/// </summary>
public class PlayerAnimator : MonoBehaviour
{
    [Header("组件引用")]
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("动画参数名称")]
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string groundedParam = "IsGrounded";
    [SerializeField] private string jumpingParam = "IsJumping";
    [SerializeField] private string fallingParam = "IsFalling";
    [SerializeField] private string attackParam = "Attack";
    [SerializeField] private string hurtParam = "Hurt";
    [SerializeField] private string dieParam = "Die";

    [Header("动画设置")]
    [SerializeField] private float runAnimSpeedMultiplier = 1f;
    [SerializeField] private bool flipByVelocity = true; // 根据速度自动翻转

    [Header("粒子效果")]
    [SerializeField] private ParticleSystem dustParticle;  // 跑步灰尘
    [SerializeField] private ParticleSystem jumpParticle;  // 跳跃烟雾

    // 状态
    private bool isGrounded;
    private bool wasGrounded;
    private float moveInput;

    // 地面检测（从外部接收或自行检测）
    private bool externalGrounded;
    private bool useExternalGrounded;

    private void Awake()
   {
        // 自动获取组件
        if (animator == null) animator = GetComponent<Animator>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (animator == null) return;

        // 获取移动输入（如果没有外部输入源）
        if (rb != null)
        {
            moveInput = Mathf.Abs(rb.velocity.x);
        }

        // 更新动画参数
        UpdateAnimationParameters();

        // 处理角色翻转
        if (flipByVelocity && rb != null)
        {
            HandleFlip();
        }

        // 处理粒子效果
        HandleParticles();

        // 检测着地瞬间
        DetectLanding();

        wasGrounded = isGrounded;
    }

    // === 公共方法（供外部调用） ===

    /// <summary>
    /// 设置地面状态（从 PlayerController 调用）
    /// </summary>
    public void SetGrounded(bool grounded)
    {
        externalGrounded = grounded;
        useExternalGrounded = true;
    }

    /// <summary>
    /// 触发攻击动画
    /// </summary>
    public void TriggerAttack()
    {
        if (animator != null)
        {
            animator.SetTrigger(attackParam);
        }
    }

    /// <summary>
    /// 触发受伤动画
    /// </summary>
    public void TriggerHurt()
    {
        if (animator != null)
        {
            animator.SetTrigger(hurtParam);
        }
    }

    /// <summary>
    /// 触发死亡动画
    /// </summary>
    public void TriggerDie()
    {
        if (animator != null)
        {
            animator.SetTrigger(dieParam);
        }
    }

    /// <summary>
    /// 设置动画速度
    /// </summary>
    public void SetAnimSpeed(float speed)
    {
        if (animator != null)
        {
            animator.speed = speed;
        }
    }

    /// <summary>
    /// 恢复动画速度
    /// </summary>
    public void ResetAnimSpeed()
    {
        if (animator != null)
        {
            animator.speed = 1f;
        }
    }

    // === 私有方法 ===

    private void UpdateAnimationParameters()
    {
        // 移动速度
        animator.SetFloat(speedParam, moveInput * runAnimSpeedMultiplier);

        // 地面状态
        isGrounded = useExternalGrounded ? externalGrounded : isGrounded;
        animator.SetBool(groundedParam, isGrounded);

        // 跳跃/下落状态
        if (rb != null)
        {
            animator.SetBool(jumpingParam, rb.velocity.y > 0.1f && !isGrounded);
            animator.SetBool(fallingParam, rb.velocity.y < -0.1f && !isGrounded);
        }
    }

    private void HandleFlip()
    {
        if (rb == null || spriteRenderer == null) return;

        // 根据水平速度翻转
        if (rb.velocity.x > 0.1f)
        {
            spriteRenderer.flipX = false;
        }
        else if (rb.velocity.x < -0.1f)
        {
            spriteRenderer.flipX = true;
        }
    }

    private void HandleParticles()
    {
        // 跑步灰尘：在地面且移动时播放
        if (dustParticle != null)
        {
            if (isGrounded && moveInput > 0.1f)
            {
                if (!dustParticle.isPlaying)
                    dustParticle.Play();
            }
            else
            {
                if (dustParticle.isPlaying)
                    dustParticle.Stop();
            }
        }
    }

    private void DetectLanding()
    {
        // 着地瞬间触发跳跃烟雾
        if (isGrounded && !wasGrounded)
        {
            if (jumpParticle != null)
            {
                jumpParticle.Play();
            }
        }
    }

    // === 动画事件回调 ===
    // 在 Animation Clip 中添加事件，调用这些方法

    /// <summary>
    /// 动画事件：攻击判定帧（在攻击动画的特定帧调用）
    /// </summary>
    public void OnAttackHit()
    {
        // 在这里执行攻击判定逻辑
        // 例如：检测攻击范围内的敌人
        Debug.Log("攻击命中判定帧");
    }

    /// <summary>
    /// 动画事件：攻击动画结束
    /// </summary>
    public void OnAttackEnd()
    {
        // 攻击动画结束后的逻辑
        Debug.Log("攻击动画结束");
    }

    /// <summary>
    /// 动画事件：脚步声（在跑步动画的特定帧调用）
    /// </summary>
    public void OnFootstep()
    {
        // 播放脚步声
        // AudioManager.Instance?.PlaySFX("Footstep");
    }
}
