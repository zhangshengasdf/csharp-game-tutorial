using System.Text.Json.Serialization;

namespace SaveSystem;

/// <summary>
/// 玩家存档数据模型
/// </summary>
public class PlayerData
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "未命名";

    [JsonPropertyName("level")]
    public int Level { get; set; } = 1;

    [JsonPropertyName("gold")]
    public int Gold { get; set; } = 0;

    [JsonPropertyName("hp")]
    public int HP { get; set; } = 100;

    [JsonPropertyName("max_hp")]
    public int MaxHP { get; set; } = 100;

    [JsonPropertyName("position")]
    public float[] Position { get; set; } = { 0f, 0f };

    [JsonPropertyName("inventory")]
    public Dictionary<string, int> Inventory { get; set; } = new();

    [JsonPropertyName("play_time_ticks")]
    public long PlayTimeTicks { get; set; }

    [JsonIgnore]
    public TimeSpan PlayTime
    {
        get => TimeSpan.FromTicks(PlayTimeTicks);
        set => PlayTimeTicks = value.Ticks;
    }

    [JsonIgnore]
    public bool IsAlive => HP > 0;

    /// <summary>
    /// 添加道具到背包
    /// </summary>
    public void AddItem(string name, int count = 1)
    {
        if (Inventory.ContainsKey(name))
            Inventory[name] += count;
        else
            Inventory[name] = count;
    }

    /// <summary>
    /// 移除道具（数量不足则不移除）
    /// </summary>
    public bool RemoveItem(string name, int count = 1)
    {
        if (!Inventory.TryGetValue(name, out int current) || current < count)
            return false;

        Inventory[name] -= count;
        if (Inventory[name] <= 0)
            Inventory.Remove(name);
        return true;
    }

    /// <summary>
    /// 获取总道具数量
    /// </summary>
    public int GetTotalItemCount() => Inventory.Values.Sum();

    public override string ToString() =>
        $"{Name} Lv.{Level} | HP:{HP}/{MaxHP} | 金币:{Gold} | " +
        $"道具:{GetTotalItemCount()} 件 | 游戏时间:{PlayTime:hh\\:mm\\:ss}";
}
