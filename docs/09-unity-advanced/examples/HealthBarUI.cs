using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 血条 UI 控制器
/// 功能：显示玩家血量、平滑动画、受伤闪红、血量文本
///
/// 使用方法：
/// 1. 创建 Canvas（Screen Space - Overlay）
/// 2. 在 Canvas 下创建 Slider，去掉 Handle Slide Area
/// 3. 给 Slider 的 Fill Area/Fill 设置颜色（绿色）
/// 4. 创建背景 Image（红色，作为扣血视觉参考）
/// 5. 挂载此脚本到任意 GameObject
/// 6. 在 Inspector 中拖入 Slider 引用
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [Header("UI 引用")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image damageFill; // 扣血延迟显示（红色背景）

    [Header("血量设置")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    [Header("动画设置")]
    [SerializeField] private float smoothSpeed = 5f;       // 血条平滑速度
    [SerializeField] private float damageDelay = 0.5f;     // 扣血动画延迟
    [SerializeField] private Color healthyColor = Color.green;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color dangerColor = Color.red;
    [SerializeField] private float warningThreshold = 0.5f; // 50% 以下变黄
    [SerializeField] private float dangerThreshold = 0.25f;  // 25% 以下变红

    [Header("受伤闪红效果")]
    [SerializeField] private Image hurtOverlay;     // 全屏受伤闪红覆盖层
    [SerializeField] private float hurtFlashDuration = 0.2f;

    // 内部状态
    private float targetHealth;
    private float damageTimer;
    private bool isDamagePending;
    private float hurtFlashTimer;

    private void Start()
    {
        currentHealth = maxHealth;
        targetHealth = maxHealth;

        // 初始化 Slider
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }

        // 初始化受伤覆盖层
        if (hurtOverlay != null)
        {
            Color c = hurtOverlay.color;
            c.a = 0f;
            hurtOverlay.color = c;
        }

        UpdateHealthText();
        UpdateFillColor();
    }

    private void Update()
    {
        // 平滑过渡血条
        if (Mathf.Abs(healthSlider.value - targetHealth) > 0.01f)
        {
            healthSlider.value = Mathf.Lerp(
                healthSlider.value,
                targetHealth,
                smoothSpeed * Time.deltaTime
            );
        }
        else
        {
            healthSlider.value = targetHealth;
        }

        // 扣血延迟动画（红色背景慢慢追上）
        if (isDamagePending)
        {
            damageTimer -= Time.deltaTime;
            if (damageTimer <= 0f)
            {
                if (damageFill != null)
                {
                    damageFill.fillAmount = Mathf.Lerp(
                        damageFill.fillAmount,
                        targetHealth / maxHealth,
                        smoothSpeed * Time.deltaTime
                    );
                }
                if (Mathf.Abs(damageFill.fillAmount - targetHealth / maxHealth) < 0.01f)
                {
                    damageFill.fillAmount = targetHealth / maxHealth;
                    isDamagePending = false;
                }
            }
        }

        // 受伤闪红效果
        if (hurtFlashTimer > 0f)
        {
            hurtFlashTimer -= Time.deltaTime;
            if (hurtOverlay != null)
            {
                float alpha = Mathf.Lerp(0f, 0.3f, hurtFlashTimer / hurtFlashDuration);
                Color c = hurtOverlay.color;
                c.a = alpha;
                hurtOverlay.color = c;
            }
        }
    }

    /// <summary>
    /// 设置血量（外部调用）
    /// </summary>
    public void SetHealth(float health)
    {
        float oldHealth = currentHealth;
        currentHealth = Mathf.Clamp(health, 0f, maxHealth);
        targetHealth = currentHealth;

        // 如果是扣血，触发延迟动画
        if (currentHealth < oldHealth)
        {
            isDamagePending = true;
            damageTimer = damageDelay;
            TriggerHurtFlash();
        }

        // 如果是回血，直接更新
        if (currentHealth > oldHealth)
        {
            if (damageFill != null)
            {
                damageFill.fillAmount = currentHealth / maxHealth;
            }
        }

        UpdateHealthText();
        UpdateFillColor();
        UpdateSlider();
    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    public void TakeDamage(float damage)
    {
        SetHealth(currentHealth - damage);
    }

    /// <summary>
    /// 回复血量
    /// </summary>
    public void Heal(float amount)
    {
        SetHealth(currentHealth + amount);
    }

    /// <summary>
    /// 重置血量到满
    /// </summary>
    public void ResetHealth()
    {
        SetHealth(maxHealth);
    }

    /// <summary>
    /// 获取当前血量百分比 (0~1)
    /// </summary>
    public float GetHealthPercent()
    {
        return currentHealth / maxHealth;
    }

    /// <summary>
    /// 是否存活
    /// </summary>
    public bool IsAlive()
    {
        return currentHealth > 0f;
    }

    // === 私有方法 ===

    private void UpdateSlider()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }

    private void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = $"{Mathf.Ceil(currentHealth)}/{Mathf.Ceil(maxHealth)}";
        }
    }

    private void UpdateFillColor()
    {
        if (fillImage == null) return;

        float percent = currentHealth / maxHealth;

        if (percent <= dangerThreshold)
        {
            fillImage.color = dangerColor;
        }
        else if (percent <= warningThreshold)
        {
            fillImage.color = warningColor;
        }
        else
        {
            fillImage.color = healthyColor;
        }
    }

    private void TriggerHurtFlash()
    {
        hurtFlashTimer = hurtFlashDuration;
    }

    // === 调试 ===

    [ContextMenu("测试受伤 -10")]
    private void DebugTakeDamage()
    {
        TakeDamage(10f);
    }

    [ContextMenu("测试回血 +20")]
    private void DebugHeal()
    {
        Heal(20f);
    }

    [ContextMenu("测试重置血量")]
    private void DebugReset()
    {
        ResetHealth();
    }
}
