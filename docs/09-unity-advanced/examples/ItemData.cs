using UnityEngine;

/// <summary>
/// 道具数据 ScriptableObject
/// 功能：数据驱动的道具配置，可在 Inspector 中编辑
///
/// 使用方法：
/// 1. 在 Project 窗口右键 > Create > Game > Item Data
/// 2. 在 Inspector 中填写道具属性
/// 3. 创建多个 ItemData 资源文件，配置不同道具
/// 4. 在脚本中引用 ItemData 来获取道具属性
///
/// 示例道具配置：
/// - 生命药水：Name="生命药水", Type=Consumable, HealAmount=50
/// - 铁剑：Name="铁剑", Type=Weapon, AttackBonus=10
/// - 金币：Name="金币", Type=Currency, Value=1
/// </summary>
[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("基本信息")]
    [Tooltip("道具名称")]
    public string itemName = "未命名道具";

    [Tooltip("道具描述")]
    [TextArea(2, 4)]
    public string description = "这是一个道具";

    [Tooltip("道具图标")]
    public Sprite icon;

    [Tooltip("道具类型")]
    public ItemType itemType = ItemType.Consumable;

    [Tooltip("稀有度")]
    public Rarity rarity = Rarity.Common;

    [Header("属性")]
    [Tooltip("价值（金币数）")]
    public int value = 0;

    [Tooltip("最大堆叠数量")]
    public int maxStack = 1;

    [Header("消耗品属性")]
    [Tooltip("恢复生命值")]
    public float healAmount = 0f;

    [Tooltip("恢复魔法值")]
    public float manaAmount = 0f;

    [Tooltip("增加移速（持续秒数）")]
    public float speedBoostDuration = 0f;

    [Tooltip("移速加成倍率")]
    public float speedBoostMultiplier = 1f;

    [Header("武器属性")]
    [Tooltip("攻击力加成")]
    public float attackBonus = 0f;

    [Tooltip("攻击速度加成")]
    public float attackSpeedBonus = 0f;

    [Tooltip("攻击范围")]
    public float attackRange = 1f;

    [Header("防具属性")]
    [Tooltip("防御力加成")]
    public float defenseBonus = 0f;

    [Tooltip("生命值加成")]
    public float healthBonus = 0f;

    [Header("使用设置")]
    [Tooltip("是否可使用")]
    public bool isUsable = false;

    [Tooltip("使用后是否消失")]
    public bool consumeOnUse = true;

    [Tooltip("冷却时间（秒）")]
    public float cooldown = 0f;

    [Tooltip("使用音效")]
    public AudioClip useSound;

    [Tooltip("使用粒子效果")]
    public GameObject useEffect;

    // === 公共方法 ===

    /// <summary>
    /// 使用道具
    /// </summary>
    public ItemUseResult Use(GameObject user)
    {
        if (!isUsable)
        {
            return new ItemUseResult(false, "该道具无法使用");
        }

        // 根据道具类型执行不同效果
        switch (itemType)
        {
            case ItemType.Consumable:
                return UseConsumable(user);
            case ItemType.Weapon:
                return EquipWeapon(user);
            case ItemType.Armor:
                return EquipArmor(user);
            default:
                return new ItemUseResult(false, "未知道具类型");
        }
    }

    /// <summary>
    /// 获取稀有度颜色
    /// </summary>
    public Color GetRarityColor()
    {
        switch (rarity)
        {
            case Rarity.Common:    return Color.white;
            case Rarity.Uncommon:  return Color.green;
            case Rarity.Rare:      return Color.blue;
            case Rarity.Epic:      return new Color(0.5f, 0f, 0.5f); // 紫色
            case Rarity.Legendary: return new Color(1f, 0.5f, 0f);   // 橙色
            default:               return Color.white;
        }
    }

    /// <summary>
    /// 获取道具摘要文本
    /// </summary>
    public string GetSummary()
    {
        string summary = $"<b>{itemName}</b>\n";
        summary += $"<color=#{ColorUtility.ToHtmlStringRGB(GetRarityColor())}>{rarity}</color>\n";
        summary += description + "\n";

        if (healAmount > 0) summary += $"恢复生命: {healAmount}\n";
        if (manaAmount > 0) summary += $"恢复魔法: {manaAmount}\n";
        if (attackBonus > 0) summary += $"攻击力: +{attackBonus}\n";
        if (defenseBonus > 0) summary += $"防御力: +{defenseBonus}\n";
        if (healthBonus > 0) summary += $"生命值: +{healthBonus}\n";
        if (value > 0) summary += $"价值: {value} 金币";

        return summary;
    }

    // === 私有方法 ===

    private ItemUseResult UseConsumable(GameObject user)
    {
        // 恢复生命
        if (healAmount > 0)
        {
            // var health = user.GetComponent<HealthSystem>();
            // if (health != null) health.Heal(healAmount);
            Debug.Log($"使用 {itemName}，恢复 {healAmount} 点生命");
        }

        // 恢复魔法
        if (manaAmount > 0)
        {
            Debug.Log($"使用 {itemName}，恢复 {manaAmount} 点魔法");
        }

        // 播放音效
        if (useSound != null)
        {
            AudioSource.PlayClipAtPoint(useSound, user.transform.position);
        }

        // 生成粒子效果
        if (useEffect != null)
        {
            Object.Instantiate(useEffect, user.transform.position, Quaternion.identity);
        }

        return new ItemUseResult(true, $"使用了 {itemName}");
    }

    private ItemUseResult EquipWeapon(GameObject user)
    {
        Debug.Log($"装备武器: {itemName}，攻击力 +{attackBonus}");
        return new ItemUseResult(true, $"装备了 {itemName}");
    }

    private ItemUseResult EquipArmor(GameObject user)
    {
        Debug.Log($"装备防具: {itemName}，防御力 +{defenseBonus}");
        return new ItemUseResult(true, $"装备了 {itemName}");
    }
}

/// <summary>
/// 道具使用结果
/// </summary>
public struct ItemUseResult
{
    public bool success;
    public string message;

    public ItemUseResult(bool success, string message)
    {
        this.success = success;
        this.message = message;
    }
}

/// <summary>
/// 道具类型枚举
/// </summary>
public enum ItemType
{
    Consumable,  // 消耗品（药水、食物）
    Weapon,      // 武器
    Armor,       // 防具
    Material,    // 材料
    Currency,    // 货币
    Quest,       // 任务道具
    Misc         // 其他
}

/// <summary>
/// 稀有度枚举
/// </summary>
public enum Rarity
{
    Common,      // 普通（白色）
    Uncommon,    // 优秀（绿色）
    Rare,        // 稀有（蓝色）
    Epic,        // 史诗（紫色）
    Legendary    // 传说（橙色）
}
