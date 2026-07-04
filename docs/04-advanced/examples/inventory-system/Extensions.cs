namespace InventorySystem;

/// <summary>
/// 扩展方法 — 静态类 + this 参数
/// </summary>
public static class Extensions
{
    /// <summary>
    /// 扩展 List&lt;Item&gt;：生成格式化的背包字符串
    /// </summary>
    public static string ToInventoryString(this List<Item> items)
    {
        if (items.Count == 0)
            return "  [空背包]";

        var lines = items.Select(item =>
            $"  • {item.Name,-12} {item.Price,6} 金币  [{item.Rarity}]");

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>
    /// 扩展 Rarity：获取中文名
    /// </summary>
    public static string ToChinese(this Rarity rarity) => rarity switch
    {
        Rarity.Common    => "普通",
        Rarity.Uncommon  => "优秀",
        Rarity.Rare      => "稀有",
        Rarity.Epic      => "史诗",
        Rarity.Legendary => "传说",
        _                => "未知"
    };

    /// <summary>
    /// 扩展 int：限制在范围内
    /// </summary>
    public static int Clamp(this int value, int min, int max) =>
        value < min ? min : value > max ? max : value;

    /// <summary>
    /// 扩展 CombatUnit：格式化状态
    /// </summary>
    public static string ToStatusString(this CombatUnit unit)
    {
        string status = unit.IsAlive ? "存活" : "阵亡";
        return $"{unit.Name} [{status}] HP: {unit.Health}/{unit.MaxHealth} ATK: {unit.Attack}";
    }
}
