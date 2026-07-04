using UnityEngine;

/// <summary>
/// 金币收集物
/// 功能：旋转动画、触发拾取、播放音效、通知 GameManager 加分
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    // ================================================================
    //  配置
    // ================================================================

    [Header("=== 分值 ===")]
    [Tooltip("拾取后获得的分数")]
    [SerializeField] private int scoreValue = 10;

    [Header("=== 旋转动画 ===")]
    [Tooltip("Y 轴旋转速度（度/秒）")]
    [SerializeField] private float rotateSpeed = 180f;

    [Tooltip("上下浮动幅度")]
    [SerializeField] private float bobAmplitude = 0.15f;

    [Tooltip("上下浮动频率")]
    [SerializeField] private float bobFrequency = 2f;

    [Header("=== 音效 ===")]
    [Tooltip("拾取音效（可选，也可由 AudioManager 统一管理）")]
    [SerializeField] private AudioClip pickupSound;

    [Tooltip("音效音量")]
    [SerializeField] private float soundVolume = 1f;

    // ================================================================
    //  内部状态
    // ================================================================

    private Vector3 startPosition;
    private bool isCollected;

    // ================================================================
    //  生命周期
    // ================================================================

    private void Start()
    {
        startPosition = transform.position;

        // 确保 Collider 是 Trigger
        Collider2D col = GetComponent<Collider2D>();
        if (!col.isTrigger)
        {
            col.isTrigger = true;
            Debug.LogWarning($"[Coin] {name} 的 Collider 已自动设为 Trigger");
        }
    }

    private void Update()
    {
        if (isCollected) return;

        // ---- 旋转 ----
        // 绕 Y 轴旋转（2D 游戏中看起来像"翻转"）
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

        // ---- 上下浮动 ----
        // 使用 Sin 函数实现平滑浮动
        float newY = startPosition.y
            + Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
        transform.position = new Vector3(
            startPosition.x, newY, startPosition.z
        );
    }

    // ================================================================
    //  触发检测
    // ================================================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        // 只有 Player 标签的物体才能拾取
        if (!other.CompareTag("Player")) return;

        isCollected = true;

        // ---- 加分 ----
        GameManager.Instance?.AddScore(scoreValue);

        // ---- 播放音效 ----
        if (pickupSound != null)
        {
            // PlayClipAtPoint：在世界坐标播放一次即销毁，无需管理 AudioSource
            AudioSource.PlayClipAtPoint(
                pickupSound, transform.position, soundVolume
            );
        }

        // ---- 播放拾取动画（可选） ----
        // 如果有 Animator，可以触发一个"消失"动画
        // animator?.SetTrigger("Collect");

        // ---- 销毁 ----
        // 立即销毁；如果需要播放消失动画，改为延迟销毁
        Destroy(gameObject);
    }

    // ================================================================
    //  Gizmos
    // ================================================================

    private void OnDrawGizmosSelected()
    {
        // 在编辑器中显示浮动范围
        Gizmos.color = Color.yellow;
        Vector3 center = Application.isPlaying ? startPosition : transform.position;
        Gizmos.DrawLine(
            center + Vector3.up * bobAmplitude,
            center + Vector3.down * bobAmplitude
        );
    }
}
