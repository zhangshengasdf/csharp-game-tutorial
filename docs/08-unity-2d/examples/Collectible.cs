using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 2D 收集品脚本
///
/// 功能：
/// - 玩家进入触发区域时拾取
/// - 支持加分、播放音效、粒子效果
/// - 可配置收集后的行为（销毁/禁用/自定义事件）
///
/// 使用方法：
/// 1. 挂载到收集品 GameObject（金币、宝石、道具等）
/// 2. 确保有 Collider2D 且勾选 Is Trigger
/// 3. 设置 collectedTag 为 "Player"（或玩家的 Tag）
/// 4. 可选：配置分数、音效、粒子效果
/// </summary>
public class Collectible : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector 配置
    // ──────────────────────────────────────────────

    [Header("拾取设置")]
    [SerializeField] private string collectedTag = "Player";
    [SerializeField] private int scoreValue = 10;

    [Header("视觉效果")]
    [SerializeField] private bool rotate = true;
    [SerializeField] private float rotateSpeed = 180f;
    [SerializeField] private bool bobUpDown = true;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.2f;

    [Header("收集效果")]
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private GameObject collectEffect;   // 粒子效果预制体
    [SerializeField] private CollectBehavior collectBehavior = CollectBehavior.Destroy;

    [Header("自定义事件")]
    [SerializeField] private UnityEvent<GameObject> onCollected;

    // ──────────────────────────────────────────────
    //  枚举
    // ──────────────────────────────────────────────

    private enum CollectBehavior
    {
        Destroy,        // 销毁 GameObject
        Disable,        // 禁用 GameObject（可重新激活）
        Custom          // 仅触发自定义事件
    }

    // ──────────────────────────────────────────────
    //  私有状态
    // ──────────────────────────────────────────────

    private Vector3 startPosition;
    private bool isCollected;

    // ──────────────────────────────────────────────
    //  Unity 生命周期
    // ──────────────────────────────────────────────

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        if (isCollected) return;

        // ── 旋转动画 ──
        if (rotate)
        {
            transform.Rotate(Vector3.forward, rotateSpeed * Time.deltaTime);
        }

        // ── 上下浮动动画 ──
        if (bobUpDown)
        {
            float newY = startPosition.y
                         + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(
                transform.position.x,
                newY,
                transform.position.z
            );
        }
    }

    // ──────────────────────────────────────────────
    //  碰撞检测
    // ──────────────────────────────────────────────

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;
        if (!other.CompareTag(collectedTag)) return;

        Collect(other.gameObject);
    }

    // ──────────────────────────────────────────────
    //  收集逻辑
    // ──────────────────────────────────────────────

    private void Collect(GameObject collector)
    {
        isCollected = true;

        // ── 加分 ──
        if (scoreValue > 0)
        {
            // 方式 1：通过 GameManager 单例加分
            // GameManager.Instance?.AddScore(scoreValue);

            // 方式 2：通过 SendMessage 通知（简单但性能较差）
            // collector.SendMessage("AddScore", scoreValue, SendMessageOptions.DontRequireReceiver);

            Debug.Log($"[Collectible] 收集了 {gameObject.name}，+{scoreValue} 分");
        }

        // ── 播放音效 ──
        if (collectSound != null)
        {
            // 使用 PlayClipAtPoint 在世界坐标播放，物体销毁后音效不会中断
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        // ── 生成粒子效果 ──
        if (collectEffect != null)
        {
            GameObject effect = Instantiate(collectEffect, transform.position, Quaternion.identity);
            Destroy(effect, 2f); // 2 秒后销毁效果
        }

        // ── 触发自定义事件 ──
        onCollected?.Invoke(collector);

        // ── 执行收集后行为 ──
        switch (collectBehavior)
        {
            case CollectBehavior.Destroy:
                Destroy(gameObject);
                break;
            case CollectBehavior.Disable:
                gameObject.SetActive(false);
                break;
            case CollectBehavior.Custom:
                // 仅触发事件，不做额外处理
                break;
        }
    }

    // ──────────────────────────────────────────────
    //  公共方法（供外部调用）
    // ──────────────────────────────────────────────

    /// <summary>
    /// 重新激活收集品（用于关卡重置）
    /// </summary>
    public void ResetCollectible()
    {
        isCollected = false;
        transform.position = startPosition;
        gameObject.SetActive(true);
    }

    /// <summary>
    /// 设置分数值（用于动态配置）
    /// </summary>
    public void SetScoreValue(int value)
    {
        scoreValue = value;
    }
}
