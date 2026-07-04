namespace InventorySystem;

/// <summary>
/// 道具稀有度枚举
/// </summary>
public enum Rarity
{
    Common,     // 普通
    Uncommon,   // 优秀
    Rare,       // 稀有
    Epic,       // 史诗
    Legendary   // 传说
}

/// <summary>
/// 道具数据（record — 不可变值对象）
/// </summary>
public record Item(string Name, int Price, Rarity Rarity) : IValuable
{
    public override string ToString() =>
        $"{Name} | {Price} 金币 | {Rarity}";
}

/// <summary>
/// 可估价接口 — 泛型约束用
/// </summary>
public interface IValuable
{
    int Price { get; }
}

/// <summary>
/// 可堆叠道具（演示泛型继承）
/// </summary>
public record StackableItem(string Name, int Price, Rarity Rarity, int MaxStack = 99)
    : Item(Name, Price, Rarity)
{
    public override string ToString() =>
        $"{Name} x{MaxStack} | {Price} 金币/个 | {Rarity}";
}
