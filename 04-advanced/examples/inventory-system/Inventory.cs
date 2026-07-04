using System.Collections;

namespace InventorySystem;

/// <summary>
/// 泛型背包系统
/// T : IValuable — 泛型约束：T 必须实现 IValuable 接口
/// IEnumerable<T> — 让背包可以用 foreach 遍历
/// </summary>
public class Inventory<T> : IEnumerable<T> where T : IValuable
{
    private readonly List<T> _items = new();

    public int MaxCapacity { get; }
    public int Count => _items.Count;
    public bool IsFull => Count >= MaxCapacity;

    public Inventory(int maxCapacity)
    {
        if (maxCapacity <= 0)
            throw new ArgumentException("容量必须大于 0", nameof(maxCapacity));
        MaxCapacity = maxCapacity;
    }

    /// <summary>
    /// 添加物品，满了返回 false
    /// </summary>
    public bool Add(T item)
    {
        if (IsFull) return false;
        _items.Add(item);
        return true;
    }

    /// <summary>
    /// 按条件移除第一个匹配的物品
    /// </summary>
    public bool Remove(Predicate<T> match)
    {
        return _items.RemoveAll(match) > 0;
    }

    /// <summary>
    /// 查找物品
    /// </summary>
    public T? Find(Predicate<T> match) => _items.Find(match);

    /// <summary>
    /// 按条件筛选（返回新列表）
    /// </summary>
    public List<T> Filter(Func<T, bool> predicate) =>
        _items.Where(predicate).ToList();

    /// <summary>
    /// 计算总价值 — 用泛型约束访问 Price 属性
    /// </summary>
    public int GetTotalValue() => _items.Sum(item => item.Price);

    /// <summary>
    /// 排序（传入排序键选择器）
    /// </summary>
    public void SortBy<TKey>(Func<T, TKey> keySelector) where TKey : IComparable<TKey>
    {
        _items.Sort((a, b) => keySelector(a).CompareTo(keySelector(b)));
    }

    // 实现 IEnumerable<T>，支持 foreach
    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
