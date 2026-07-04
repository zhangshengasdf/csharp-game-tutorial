using System.Text.Json;

namespace SaveSystem;

/// <summary>
/// 排行榜条目
/// </summary>
public class LeaderboardEntry
{
    public string PlayerName { get; set; } = "";
    public int Score { get; set; }
    public int Level { get; set; }
    public DateTime AchievedAt { get; set; }
}

/// <summary>
/// 排行榜系统 — 读取、排序、写入 JSON 文件
/// </summary>
public class Leaderboard
{
    private readonly string _filePath;
    private readonly List<LeaderboardEntry> _entries = new();
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };
    private const int MaxEntries = 10;

    public Leaderboard(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    /// <summary>
    /// 添加成绩
    /// </summary>
    public void AddEntry(string playerName, int score, int level)
    {
        _entries.Add(new LeaderboardEntry
        {
            PlayerName = playerName,
            Score = score,
            Level = level,
            AchievedAt = DateTime.Now
        });

        // 按分数降序排序，只保留前 N 名
        var sorted = _entries
            .OrderByDescending(e => e.Score)
            .Take(MaxEntries)
            .ToList();

        _entries.Clear();
        _entries.AddRange(sorted);

        Save();
        Console.WriteLine($"  🏆 {playerName} 的成绩 {score} 分已记录！");
    }

    /// <summary>
    /// 显示排行榜
    /// </summary>
    public void Display()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("  排行榜为空");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("  ╔══════════════════════════════════════╗");
        Console.WriteLine("  ║           🏆 排行榜 TOP 10           ║");
        Console.WriteLine("  ╠══════╦══════════════╦═══════╦════════╣");
        Console.WriteLine("  ║ 排名 ║    玩家名    ║  分数 ║  等级 ║");
        Console.WriteLine("  ╠══════╬══════════════╬═══════╬════════╣");

        for (int i = 0; i < _entries.Count; i++)
        {
            var e = _entries[i];
            string medal = i switch
            {
                0 => "🥇",
                1 => "🥈",
                2 => "🥉",
                _ => $" {i + 1}"
            };
            Console.WriteLine($"  ║ {medal,-4} ║ {e.PlayerName,-12} ║ {e.Score,5} ║  {e.Level,4}  ║");
        }

        Console.WriteLine("  ╚══════╩══════════════╩═══════╩════════╝");
        Console.WriteLine();
    }

    /// <summary>
    /// 获取最高分
    /// </summary>
    public int GetHighScore() =>
        _entries.Count > 0 ? _entries[0].Score : 0;

    /// <summary>
    /// 获取玩家排名（1-based），不存在返回 -1
    /// </summary>
    public int GetPlayerRank(string playerName)
    {
        for (int i = 0; i < _entries.Count; i++)
            if (_entries[i].PlayerName == playerName)
                return i + 1;
        return -1;
    }

    /// <summary>
    /// 持久化到 JSON 文件
    /// </summary>
    private void Save()
    {
        string? dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(_entries, _jsonOptions));
    }

    /// <summary>
    /// 从 JSON 文件加载
    /// </summary>
    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        try
        {
            string json = File.ReadAllText(_filePath);
            var entries = JsonSerializer.Deserialize<List<LeaderboardEntry>>(json);
            if (entries != null)
            {
                _entries.Clear();
                _entries.AddRange(entries);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ⚠️ 排行榜加载失败: {ex.Message}");
        }
    }
}
