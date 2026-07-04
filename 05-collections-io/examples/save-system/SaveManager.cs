using System.Text.Json;

namespace SaveSystem;

/// <summary>
/// 存档管理器 — 负责 JSON 文件读写存档
/// </summary>
public class SaveManager
{
    private readonly string _savesDir;
    private readonly JsonSerializerOptions _jsonOptions;

    public SaveManager(string savesDir)
    {
        _savesDir = savesDir;
        Directory.CreateDirectory(_savesDir);

        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    /// <summary>
    /// 保存存档到指定槽位
    /// </summary>
    public bool Save(PlayerData data, int slot)
    {
        try
        {
            string path = GetSavePath(slot);
            string json = JsonSerializer.Serialize(data, _jsonOptions);
            File.WriteAllText(path, json);
            Console.WriteLine($"  ✅ 存档 {slot} 保存成功");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ 保存失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 从指定槽位加载存档
    /// </summary>
    public PlayerData? Load(int slot)
    {
        string path = GetSavePath(slot);

        if (!File.Exists(path))
        {
            Console.WriteLine($"  ⚠️ 存档 {slot} 不存在");
            return null;
        }

        try
        {
            string json = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<PlayerData>(json, _jsonOptions);
            Console.WriteLine($"  ✅ 存档 {slot} 加载成功");
            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ 加载失败: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// 列出所有存档
    /// </summary>
    public List<(int slot, PlayerData data)> ListSaves()
    {
        var saves = new List<(int, PlayerData)>();

        if (!Directory.Exists(_savesDir))
            return saves;

        string[] files = Directory.GetFiles(_savesDir, "save_*.json");

        foreach (string file in files)
        {
            string name = Path.GetFileNameWithoutExtension(file);
            // 跳过备份文件
            if (name.Contains("_backup")) continue;

            if (int.TryParse(name.Replace("save_", ""), out int slot))
            {
                var data = LoadQuietly(slot);
                if (data != null) saves.Add((slot, data));
            }
        }

        return saves.OrderBy(s => s.Item1).ToList();
    }

    /// <summary>
    /// 删除指定槽位的存档
    /// </summary>
    public bool DeleteSave(int slot)
    {
        string path = GetSavePath(slot);
        if (File.Exists(path))
        {
            File.Delete(path);
            Console.WriteLine($"  🗑️ 存档 {slot} 已删除");
            return true;
        }
        Console.WriteLine($"  ⚠️ 存档 {slot} 不存在，无法删除");
        return false;
    }

    /// <summary>
    /// 备份存档（保存前调用）
    /// </summary>
    public void Backup(int slot)
    {
        string source = GetSavePath(slot);
        if (!File.Exists(source)) return;

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string backupName = $"save_{slot}_backup_{timestamp}.json";
        string backupPath = Path.Combine(_savesDir, backupName);
        File.Copy(source, backupPath);
        Console.WriteLine($"  📦 存档 {slot} 已备份为 {backupName}");
    }

    /// <summary>
    /// 安静加载（不输出日志）
    /// </summary>
    private PlayerData? LoadQuietly(int slot)
    {
        string path = GetSavePath(slot);
        if (!File.Exists(path)) return null;
        try
        {
            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<PlayerData>(json, _jsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private string GetSavePath(int slot) =>
        Path.Combine(_savesDir, $"save_{slot}.json");
}
