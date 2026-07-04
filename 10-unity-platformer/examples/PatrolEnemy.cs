using UnityEngine;

/// <summary>
/// 巡逻敌人
/// 功能：左右巡逻、边沿检测转向、被踩头消灭、碰到玩家致死
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PatrolEnemy : MonoBehaviour
{
    // ================================================================
    //  配置
    // ================================================================

    [Header("=== 巡逻 ===")]
    [Tooltip("巡逻移动速度")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("=== 检测 ===")]
    [Tooltip("边沿检测点（放在角色前方脚下）")]
    [SerializeField] private Transform edgeCheck;

    [Tooltip("边沿检测距离（向下射线长度）")]
    [SerializeField] private float edgeCheckDistance = 1.5f;

    [Tooltip("墙壁检测点（放在角色前方中间）")]
    [SerializeField] private Transform wallCheck;

    [Tooltip("墙壁检测距离（向前射线长度）")]
    [SerializeField] private float wallCheckDistance = 0.5f;

    [Tooltip("地面/墙壁 Layer")]
    [SerializeField] private LayerMask groundLayer;

    [Header("=== 踩头 ===")]
    [Tooltip("踩头后玩家弹起力度")]
    [SerializeField] private float stompBounceForce = 12f;

    [Tooltip("踩头消灭获得的分数")]
    [SerializeField] private int scoreValue = 100;

    [Tooltip("踩头判定：玩家相对碰撞点的最小 Y 速度")]
    [SerializeField] private float stompThreshold = -2f;

    [Header("=== 死亡 ===")]
    [Tooltip("死亡后销毁延迟")]
    [SerializeField] private float destroyDelay = 1f;

    // ================================================================
    //  内部状态
    // ================================================================

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D bodyCollider;

    private int moveDirection = 1; // 1 = 右，-1 = 左
    private bool isDead;

    // ================================================================
    //  生命周期
    // ================================================================

    private void Awake()
    {
        rb             = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        bodyCollider   = GetComponent<Collider2D>();

        // 敌人通常不需要旋转
        rb.freezeRotation = true;

        // 如果没有设置检测点，自动创建
        if (edgeCheck == null)
        {
            GameObject ec = new GameObject("EdgeCheck");
            ec.transform.SetParent(transform);
            ec.transform.localPosition = new Vector3(0.5f, -0.5f, 0f);
            edgeCheck = ec.transform;
        }
        if (wallCheck == null)
        {
            GameObject wc = new GameObject("WallCheck");
            wc.transform.SetParent(transform);
            wc.transform.localPosition = new Vector3(0.5f, 0f, 0f);
            wallCheck = wc.transform;
        }
    }

    private void Update()
    {
        if (isDead) return;

        // ---- 巡逻移动 ----
        rb.velocity = new Vector2(
            moveDirection * moveSpeed,
            rb.velocity.y
        );

        // ---- 边沿检测 ----
        // 从 edgeCheck 向下发射射线，如果没有碰到地面 → 前方是悬崖
        RaycastHit2D edgeHit = Physics2D.Raycast(
            edgeCheck.position,
            Vector2.down,
            edgeCheckDistance,
            groundLayer
        );

        // ---- 墙壁检测 ----
        // 从 wallCheck 向前方发射射线，如果碰到墙壁 → 需要转向
        RaycastHit2D wallHit = Physics2D.Raycast(
            wallCheck.position,
            Vector2.right * moveDirection,
            wallCheckDistance,
            groundLayer
        );

        // ---- 转向条件 ----
        // 没有地面 或 碰到墙壁 → 转向
        if (edgeHit.collider == false || wallHit.collider == true)
        {
            Flip();
        }
    }

    // ================================================================
    //  碰撞处理
    // ================================================================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        // 只处理与 Player 的碰撞
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerController2D player = collision.gameObject.GetComponent<PlayerController2D>();
        if (player == null || player.IsDead) return;

        // ---- 踩头判定 ----
        // 条件 1：玩家正在下落（Y 速度为负）
        // 条件 2：碰撞点法线朝上（玩家从上方踩来）
        ContactPoint2D contact = collision.GetContact(0);
        bool isStomped = collision.relativeVelocity.y < stompThreshold
                         && contact.normal.y > 0.5f;

        if (isStomped)
        {
            // ---- 踩头成功：敌人死亡 ----
            Die();

            // 玩家弹起
            Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (playerRb != null)
            {
                playerRb.velocity = new Vector2(
                    playerRb.velocity.x,
                    stompBounceForce
                );
            }

            // 加分
            GameManager.Instance?.AddScore(scoreValue);
        }
        else
        {
            // ---- 碰撞侧面/下方：玩家死亡 ----
            player.Die();
        }
    }

    // ================================================================
    //  转向
    // ================================================================

    private void Flip()
    {
        moveDirection *= -1;

        // 翻转 Sprite
        spriteRenderer.flipX = moveDirection < 0;

        // 翻转检测点位置（使其始终在"前方"）
        FlipCheckPoint(edgeCheck);
        FlipCheckPoint(wallCheck);
    }

    private void FlipCheckPoint(Transform check)
    {
        if (check == null) return;
        Vector3 pos = check.localPosition;
        pos.x = Mathf.Abs(pos.x) * moveDirection;
        check.localPosition = pos;
    }

    // ================================================================
    //  死亡
    // ================================================================

    private void Die()
    {
        isDead = true;

        // 停止移动
        rb.velocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        // 禁用碰撞
        bodyCollider.enabled = false;

        // 视觉反馈：半透明 + 缩小
        spriteRenderer.color = new Color(1f, 1f, 1f, 0.4f);
        transform.localScale = new Vector3(
            transform.localScale.x,
            transform.localScale.y * 0.5f,
            transform.localScale.z
        );

        // 延迟销毁
        Destroy(gameObject, destroyDelay);
    }

    // ================================================================
    //  Gizmos
    // ================================================================

    private void OnDrawGizmosSelected()
    {
        // 边沿检测射线（红色）
        if (edgeCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                edgeCheck.position,
                edgeCheck.position + Vector3.down * edgeCheckDistance
            );
        }

        // 墙壁检测射线（蓝色）
        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(
                wallCheck.position,
                wallCheck.position + Vector3.right * moveDirection * wallCheckDistance
            );
        }
    }
}
