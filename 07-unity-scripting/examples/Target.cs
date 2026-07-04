using UnityEngine;
using System.Collections;

/// <summary>
/// 靶子脚本：自动旋转 + 倒计时消失
/// 
/// 使用方法:
/// 1. 创建一个 3D 物体（如 Cylinder 或 Cube）
/// 2. 将此脚本挂载到物体上
/// 3. 设置 Tag 为 "Target"
/// 4. 调整 Inspector 中的参数
/// </summary>
public class Target : MonoBehaviour
{
    [Header("旋转设置")]
    [SerializeField]
    [Tooltip("旋转速度（度/秒）")]
    private float rotateSpeed = 90f;

    [SerializeField]
    [Tooltip("旋转轴")]
    private Vector3 rotateAxis = Vector3.up;

    [Header("生命周期")]
    [SerializeField]
    [Tooltip("目标存活时间（秒）")]
    private float lifetime = 5f;

    [SerializeField]
    [Tooltip("淡出动画时间（秒）")]
    private float fadeTime = 1f;

    [Header("得分")]
    [SerializeField]
    [Tooltip("命中此目标获得的分数")]
    private int scoreValue = 10;

    [Header("视觉效果")]
    [SerializeField]
    [Tooltip("目标颜色")]
    private Color targetColor = Color.red;

    // 私有变量
    private Renderer targetRenderer;
    private Collider targetCollider;
    private Material targetMaterial;
    private bool isHit = false;

    void Awake()
    {
        // 获取组件引用
        targetRenderer = GetComponent<Renderer>();
        targetCollider = GetComponent<Collider>();

        // 设置颜色
        if (targetRenderer != null)
        {
            targetMaterial = targetRenderer.material;
            targetMaterial.color = targetColor;
        }
    }

    void Start()
    {
        // 启动生命周期协程
        StartCoroutine(LifetimeCoroutine());
    }

    void Update()
    {
        // 自动旋转
        transform.Rotate(rotateAxis, rotateSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 生命周期协程：等待后淡出并销毁
    /// </summary>
    IEnumerator LifetimeCoroutine()
    {
        // 等待生命周期结束（减去淡出时间）
        float waitTime = lifetime - fadeTime;
        if (waitTime > 0)
        {
            yield return new WaitForSeconds(waitTime);
        }

        // 开始淡出动画
        yield return StartCoroutine(FadeOutCoroutine());

        // 销毁物体
        Destroy(gameObject);
    }

    /// <summary>
    /// 淡出动画协程
    /// </summary>
    IEnumerator FadeOutCoroutine()
    {
        if (targetMaterial == null) yield break;

        float elapsed = 0f;
        Color originalColor = targetMaterial.color;
        Color transparentColor = originalColor;
        transparentColor.a = 0f;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeTime;

            // 颜色渐变
            targetMaterial.color = Color.Lerp(originalColor, transparentColor, t);

            // 缩放渐变（可选）
            float scale = Mathf.Lerp(1f, 0f, t);
            transform.localScale = Vector3.one * scale;

            yield return null;
        }

        // 禁用碰撞器
        if (targetCollider != null)
        {
            targetCollider.enabled = false;
        }
    }

    /// <summary>
    /// 被击中时调用此方法
    /// </summary>
    public void OnHit()
    {
        if (isHit) return;  // 防止重复命中
        isHit = true;

        Debug.Log($"击中目标！得分: {scoreValue}");

        // 添加分数
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(scoreValue);
        }

        // 停止所有协程
        StopAllCoroutines();

        // 可以在这里添加命中特效
        // Instantiate(hitEffect, transform.position, Quaternion.identity);

        // 销毁物体
        Destroy(gameObject);
    }

    /// <summary>
    /// 获取目标分值
    /// </summary>
    public int GetScoreValue()
    {
        return scoreValue;
    }

    /// <summary>
    /// 设置目标颜色
    /// </summary>
    public void SetColor(Color color)
    {
        targetColor = color;
        if (targetMaterial != null)
        {
            targetMaterial.color = color;
        }
    }

    /// <summary>
    /// 设置旋转速度
    /// </summary>
    public void SetRotateSpeed(float speed)
    {
        rotateSpeed = speed;
    }

    /// <summary>
    /// 设置生命周期
    /// </summary>
    public void SetLifetime(float time)
    {
        lifetime = time;
    }

    void OnDestroy()
    {
        // 清理材质实例（避免内存泄漏）
        if (targetMaterial != null)
        {
            Destroy(targetMaterial);
        }
    }
}
