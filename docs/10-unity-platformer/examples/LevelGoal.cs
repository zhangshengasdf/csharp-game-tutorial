using UnityEngine;

/// <summary>
/// 关卡终点
/// 功能：玩家到达后触发胜利、播放音效、通知 GameManager
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelGoal : MonoBehaviour
{
    // ================================================================
    //  配置
    // ================================================================

    [Header("=== 通关设置 ===")]
    [Tooltip("通关音效（可选）")]
    [SerializeField] private AudioClip victorySound;

    [Tooltip("音效音量")]
    [SerializeField] private float soundVolume = 1f;

    [Tooltip("通关后延迟时间（秒）再显示 UI")]
    [SerializeField] private float victoryDelay = 1f;

    [Header("=== 视觉效果 ===")]
    [Tooltip("终点标记的旋转速度")]
    [SerializeField] private float rotateSpeed = 90f;

    [Tooltip("是否启用浮动效果")]
    [SerializeField] private bool enableBob = true;

    [Tooltip("浮动幅度")]
    [SerializeField] private float bobAmplitude = 0.2f;

    [Tooltip("浮动频率")]
    [SerializeField] private float bobFrequency = 1.5f;

    // ================================================================
    //  内部状态
    // ================================================================

    private Vector3 startPosition;
    private bool isTriggered;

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
            Debug.LogWarning($"[LevelGoal] {name} 的 Collider 已自动设为 Trigger");
        }
    }

    private void Update()
    {
        if (isTriggered) return;

        // ---- 旋转动画 ----
        transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);

        // ---- 浮动动画 ----
        if (enableBob)
        {
            float newY = startPosition.y
                + Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
            transform.position = new Vector3(
                startPosition.x, newY, startPosition.z
            );
        }
    }

    // ================================================================
    //  触发检测
    // ================================================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isTriggered) return;

        // 只有 Player 标签的物体才能触发
        if (!other.CompareTag("Player")) return;

        isTriggered = true;

        Debug.Log("[LevelGoal] 玩家到达终点！");

        // ---- 播放通关音效 ----
        if (victorySound != null)
        {
            AudioSource.PlayClipAtPoint(
                victorySound, transform.position, soundVolume
            );
        }

        // ---- 通知 GameManager ----
        // 延迟触发，让音效先播放
        Invoke(nameof(TriggerVictory), victoryDelay);
    }

    private void TriggerVictory()
    {
        GameManager.Instance?.CompleteLevel();
    }

    // ================================================================
    //  Gizmos
    // ================================================================

    private void OnDrawGizmos()
    {
        // 在编辑器中显示终点标记
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.5f);

        // 绘制箭头指示方向
        Gizmos.color = Color.green;
        Gizmos.DrawLine(
            transform.position,
            transform.position + Vector3.up * 1.5f
        );
    }
}
