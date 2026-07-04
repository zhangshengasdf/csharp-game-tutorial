using System.Text.Json;
using SaveSystem;

// ═══════════════════════════════════════════════
//  游戏存档系统演示
//  集合管理数据 + JSON 文件读写 + 排行榜
// ═══════════════════════════════════════════════

Console.OutputEncoding = System.Text.Encoding.UTF8;

string savesDir = Path.Combine(Directory.GetCurrentDirectory(), "saves");
var saveManager = new SaveManager(savesDir);
string leaderboardPath = Path.Combine(savesDir, "leaderboard.json");
var leaderboard = new Leaderboard(leaderboardPath);

Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║       游戏存档系统 — 第05章演示          ║");
Console.WriteLine("╚══════════════════════════════════════════╝");
Console.WriteLine();

// ── 1. 创建玩家数据 ──────────────────────────
Console.WriteLine("【1. 创建玩家数据】");

var hero = new PlayerData
{
    Name = "勇者",
    Level = 12,
    Gold = 3500,
    HP = 85,
    MaxHP = 120,
    Position = new float[] { 104.5f, 78.2f },
    PlayTime = TimeSpan.FromHours(5.5),
};

hero.AddItem("传说之剑");
hero.AddItem("治疗药水", 8);
hero.AddItem("魔力药水", 3);
hero.AddItem("龙鳞甲");

Console.WriteLine($"  玩家: {hero}");
Console.WriteLine($"  背包: {string.Join(", ", hero.Inventory.Select(kv => $"{kv.Key}x{kv.Value}"))}");
Console.WriteLine();

// ── 2. 保存存档 ──────────────────────────────
Console.WriteLine("【2. 保存存档】");
saveManager.Save(hero, slot: 1);

// 修改数据后保存到另一个槽位
hero.Level = 15;
hero.Gold = 5000;
hero.HP = 100;
hero.MaxHP = 150;
hero.PlayTime = TimeSpan.FromHours(12.3);
hero.AddItem("暗影匕首");
hero.RemoveItem("治疗药水", 3);

saveManager.Save(hero, slot: 2);
Console.WriteLine();

// ── 3. 列出所有存档 ──────────────────────────
Console.WriteLine("【3. 所有存档列表】");
var saves = saveManager.ListSaves();
foreach (var (slot, data) in saves)
    Console.WriteLine($"  槽位 {slot}: {data}");
Console.WriteLine();

// ── 4. 加载存档 ──────────────────────────────
Console.WriteLine("【4. 加载存档 1】");
var loaded = saveManager.Load(slot: 1);
if (loaded != null)
{
    Console.WriteLine($"  加载结果: {loaded}");
    Console.WriteLine($"  道具: {string.Join(", ", loaded.Inventory.Select(kv => $"{kv.Key}x{kv.Value}"))}");
}
Console.WriteLine();

// ── 5. 备份与删除 ────────────────────────────
Console.WriteLine("【5. 备份与删除存档】");
saveManager.Backup(slot: 1);
saveManager.DeleteSave(slot: 1);

Console.WriteLine("\n  删除后剩余存档:");
saves = saveManager.ListSaves();
foreach (var (slot, data) in saves)
    Console.WriteLine($"  槽位 {slot}: {data}");
Console.WriteLine();

// ── 6. 排行榜 ────────────────────────────────
Console.WriteLine("【6. 排行榜系统】");
leaderboard.AddEntry("勇者", 9500, 15);
leaderboard.AddEntry("暗影刺客", 8200, 12);
leaderboard.AddEntry("圣骑士", 7800, 11);
leaderboard.AddEntry("元素法师", 10200, 16);
leaderboard.AddEntry("游侠", 6500, 9);
leaderboard.AddEntry("死灵法师", 7200, 10);
leaderboard.AddEntry("狂战士", 8800, 13);
leaderboard.AddEntry("牧师", 5500, 8);

leaderboard.Display();

Console.WriteLine($"  最高分: {leaderboard.GetHighScore()}");
Console.WriteLine($"  勇者排名: 第 {leaderboard.GetPlayerRank("勇者")} 名");
Console.WriteLine();

// ── 7. 配置文件读写 ──────────────────────────
Console.WriteLine("【7. 配置文件读写】");

var config = new Dictionary<string, object>
{
    { "musicVolume", 0.8 },
    { "sfxVolume", 1.0 },
    { "fullscreen", true },
    { "difficulty", "Normal" },
    { "language", "zh-CN" }
};

string configPath = Path.Combine(savesDir, "config.json");
var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
File.WriteAllText(configPath, JsonSerializer.Serialize(config, jsonOptions));
Console.WriteLine($"  配置已保存到: config.json");

// 读取配置
string configJson = File.ReadAllText(configPath);
var loadedConfig = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(configJson)!;
Console.WriteLine("  配置内容:");
foreach (var (key, value) in loadedConfig)
    Console.WriteLine($"    {key}: {value}");
Console.WriteLine();

// ── 8. 集合操作演示 ──────────────────────────
Console.WriteLine("【8. 集合操作演示】");

// 数组
int[] damageTable = { 10, 25, 50, 100, 200 };
Console.WriteLine($"  数组: [{string.Join(", ", damageTable)}]");

// List
var skillList = new List<string> { "火球术", "冰冻术", "雷电术" };
skillList.Add("治愈术");
Console.WriteLine($"  List: [{string.Join(", ", skillList)}]");

// Dictionary
var enemyDrops = new Dictionary<string, List<string>>
{
    { "哥布林", new List<string> { "金币", "破布" } },
    { "史莱姆", new List<string> { "凝胶", "药水碎片" } },
    { "龙", new List<string> { "龙鳞", "龙牙", "传说宝箱" } }
};
Console.WriteLine("  Dictionary (怪物掉落):");
foreach (var (enemy, drops) in enemyDrops)
    Console.WriteLine($"    {enemy}: [{string.Join(", ", drops)}]");

// HashSet
var playerAItems = new HashSet<string> { "铁剑", "药水", "盾牌" };
var playerBItems = new HashSet<string> { "铁剑", "暗影匕首", "药水" };
var common = new HashSet<string>(playerAItems);
common.IntersectWith(playerBItems);
Console.WriteLine($"  HashSet 交集: [{string.Join(", ", common)}]");

// Queue (回合队列)
var turnQueue = new Queue<string>();
turnQueue.Enqueue("勇者");
turnQueue.Enqueue("法师");
turnQueue.Enqueue("哥布林");
Console.WriteLine($"  Queue 回合顺序: {string.Join(" → ", turnQueue)}");

// Stack (撤销栈)
var undoStack = new Stack<string>();
undoStack.Push("移动 (3,5)");
undoStack.Push("攻击哥布林");
undoStack.Push("拾取宝箱");
Console.WriteLine($"  Stack 撤销顺序: {string.Join(" ← ", undoStack)}");
Console.WriteLine();

// ── 清理 ─────────────────────────────────────
Console.WriteLine("【清理】");
Console.WriteLine("  演示完成！saves/ 目录保留供查看。");
Console.WriteLine("  如需清理，删除 saves/ 目录即可。");
Console.WriteLine();
Console.WriteLine("════════════════════════════════════════════");
