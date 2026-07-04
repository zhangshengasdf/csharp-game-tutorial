# 第05章：集合与文件 I/O

> **目标**：掌握 C# 集合类型和文件操作，用 JSON 序列化实现游戏存档系统。
>
> **实战项目**：游戏存档系统 — 用集合管理数据 + JSON 文件读写存档 + 排行榜。
>
> **前置知识**：[第04章 - C# 进阶特性](../04-advanced/)

---

## TL;DR

```
数组       = T[] / T[,] / T[][]          → 固定长度，多维/锯齿
List<T>    = Add/Remove/Find/Sort         → 动态数组，最常用
Dictionary = dict[key] / TryGetValue      → 键值对，快速查找
HashSet    = Add/Contains/Intersect       → 去重、集合运算
Queue      = Enqueue/Dequeue              → 先进先出，回合队列
Stack      = Push/Pop                     → 后进先出，撤销栈
IEnumerable = foreach + yield return      → 迭代器模式
File       = ReadAllText/WriteAllText     → 简单文件读写
JSON       = JsonSerializer.Serialize     → 对象 ↔ JSON 字符串
Path       = Path.Combine/GetFileName     → 跨平台路径处理
```

---

## 目录

- [数组（Array）](#数组array)
- [List\<T\> 动态列表](#listt-动态列表)
- [Dictionary\<TKey, TValue\> 字典](#dictionarytkey-tvalue-字典)
- [HashSet\<T\> 集合](#hashsett-集合)
- [Queue\<T\> 与 Stack\<T\>](#queuet-与-stackt)
- [IEnumerable 与迭代器](#ienumerable-与迭代器)
- [文件 I/O](#文件-io)
- [流（Stream）](#流stream)
- [JSON 序列化](#json-序列化)
- [路径处理](#路径处理)
- [实战：游戏存档系统](#实战游戏存档系统)
- [常见错误](#常见错误)
- [练习题](#练习题)
- [知识检查清单](#知识检查清单)

---

## 数组（Array）

数组是**固定长度**的基础集合，元素类型相同。

```csharp
// 声明 + 初始化
int[] hp = { 100, 80, 60, 40, 20 };
string[] items = new string[3];

// 访问与修改
hp[0] = 120;
Console.WriteLine(hp.Length);  // 5

// 遍历
foreach (int h in hp) Console.WriteLine(h);

// 常用方法
Array.Sort(hp);
Array.Reverse(hp);
int idx = Array.IndexOf(hp, 60);
bool has = Array.Exists(hp, n => n > 50);

// ⚠️ 数组是引用类型！
int[] a = { 1, 2, 3 };
int[] b = a;       // b 和 a 指向同一数组
b[0] = 99;         // a[0] 也变成 99！
int[] c = (int[])a.Clone();  // ✅ 独立副本
```

### 多维数组与锯齿数组

```csharp
// 二维数组：地图网格（每行固定列数）
string[,] tileMap = new string[3, 4]
{
    { "草地", "草地", "河流", "草地" },
    { "草地", "宝箱", "河流", "草地" },
    { "草地", "草地", "桥梁", "草地" }
};
Console.WriteLine(tileMap[1, 1]);  // "宝箱"

// 锯齿数组：每行长度可以不同
int[][] slots = new int[3][];
slots[0] = new int[] { 1, 2, 3 };    // 背包：3 格
slots[1] = new int[] { 4, 5 };       // 快捷栏：2 格
slots[2] = new int[] { 6, 7, 8, 9 }; // 仓库：4 格
```

### 游戏中的数组用法

```csharp
int[] skillCooldowns = { 0, 3, 0, 5, 0 };        // 技能冷却
int[] walkFrames = { 0, 1, 2, 1 };                // 帧动画序列
int[] expTable = { 0, 100, 250, 500, 800, 1200 }; // 经验表（查表法）
```

---

## List\<T\> 动态列表

`List<T>` 最常用，可动态增删，底层是数组自动扩容。

```csharp
// 创建与添加
var inventory = new List<string>();
inventory.Add("铁剑");
inventory.Add("药水");
inventory.AddRange(new[] { "盾牌", "头盔" });
inventory.Insert(0, "传说之剑");

// 删除
inventory.Remove("药水");                // 删除第一个匹配
inventory.RemoveAt(0);                   // 删除索引 0
inventory.RemoveAll(x => x == "盾牌");   // 删除所有匹配

// 查找
bool has = inventory.Contains("铁剑");
int idx = inventory.IndexOf("盾牌");
string? found = inventory.Find(x => x.Length > 2);

// 排序
var scores = new List<int> { 88, 95, 72, 100, 60 };
scores.Sort();                           // [60, 72, 88, 95, 100]
scores.Sort((a, b) => b.CompareTo(a));   // 降序

// 遍历
foreach (string item in inventory) Console.WriteLine(item);
for (int i = 0; i < inventory.Count; i++) Console.WriteLine($"{i}: {inventory[i]}");
```

**数组 vs List**：固定大小用数组，需要增删用 `List<T>`。互转用 `.ToList()` / `.ToArray()`。

---

## Dictionary\<TKey, TValue\> 字典

字典是**键值对**集合，通过键快速查找值。

```csharp
// 创建
var inventory = new Dictionary<string, int>
{
    { "铁剑", 1 },
    { "药水", 5 },
    { "金币", 150 }
};

// 添加 / 修改
inventory["暗影匕首"] = 1;
inventory["金币"] = 200;  // 覆盖

// 删除
inventory.Remove("药水");

// 安全取值（推荐 TryGetValue）
if (inventory.TryGetValue("药水", out int count))
    Console.WriteLine($"药水数量: {count}");
else
    Console.WriteLine("没有药水");

// 遍历
foreach (var (key, value) in inventory)
    Console.WriteLine($"{key}: {value}");
```

### 词频统计（经典用法）

```csharp
string[] encounters = { "哥布林", "史莱姆", "哥布林", "蝙蝠", "哥布林" };
var enemyCount = new Dictionary<string, int>();
foreach (string enemy in encounters)
{
    if (enemyCount.ContainsKey(enemy)) enemyCount[enemy]++;
    else enemyCount[enemy] = 1;
}
// 哥布林: 3, 史莱姆: 1, 蝙蝠: 1
```

---

## HashSet\<T\> 集合

`HashSet<T>` 是**无序、不重复**的集合，擅长去重和集合运算。

```csharp
var discovered = new HashSet<string>();
discovered.Add("铁剑");  // true（新增）
discovered.Add("铁剑");  // false（已存在，忽略）
bool has = discovered.Contains("铁剑");  // true

// 集合运算
var playerA = new HashSet<string> { "铁剑", "药水", "盾牌" };
var playerB = new HashSet<string> { "铁剑", "暗影匕首", "药水" };

var common = new HashSet<string>(playerA);
common.IntersectWith(playerB);         // { "铁剑", "药水" }

var onlyA = new HashSet<string>(playerA);
onlyA.ExceptWith(playerB);             // { "盾牌" }

var all = new HashSet<string>(playerA);
all.UnionWith(playerB);                // { "铁剑", "药水", "盾牌", "暗影匕首" }
```

### 游戏用途

```csharp
var achievements = new HashSet<string>();           // 已解锁成就
var visitedRooms = new HashSet<(int x, int y)>();  // 已访问房间
bool canOpen = requiredKeys.IsSubsetOf(playerKeys); // 是否集齐钥匙
```

---

## Queue\<T\> 与 Stack\<T\>

### Queue：先进先出（FIFO）

```csharp
// 回合制战斗的行动队列
var turnQueue = new Queue<string>();
turnQueue.Enqueue("勇者");
turnQueue.Enqueue("法师");
turnQueue.Enqueue("哥布林");

string current = turnQueue.Dequeue();  // "勇者"
string peek = turnQueue.Peek();        // "法师"（不取出）
```

### Stack：后进先出（LIFO）

```csharp
// 撤销系统
var undoStack = new Stack<string>();
undoStack.Push("移动到 (3, 5)");
undoStack.Push("拾取铁剑");
undoStack.Push("攻击哥布林");

string last = undoStack.Pop();  // "攻击哥布林"
```

### 典型游戏用途

```csharp
// BFS 寻路：Queue
var frontier = new Queue<(int x, int y)>();
frontier.Enqueue(start);

// 对话系统嵌套：Stack
var dialogStack = new Stack<DialogNode>();

// 历史记录：Stack
var menuHistory = new Stack<string>();
```

---

## IEnumerable 与迭代器

`IEnumerable<T>` 是所有可遍历集合的接口，`foreach` 背后的机制。

### yield return 迭代器

```csharp
// 逐个产出值，不会一次性生成全部
public static IEnumerable<int> GetRange(int start, int count)
{
    for (int i = 0; i < count; i++)
        yield return start + i;
}

foreach (int n in GetRange(1, 5))
    Console.WriteLine(n);  // 1, 2, 3, 4, 5
```

### 游戏中的迭代器

```csharp
// 遍历地图上所有瓦片
public static IEnumerable<(int x, int y, string type)> GetAllTiles(string[,] map)
{
    for (int y = 0; y < map.GetLength(0); y++)
        for (int x = 0; x < map.GetLength(1); x++)
            yield return (x, y, map[y, x]);
}

// 遍历所有活着的敌人
public IEnumerable<Enemy> GetAliveEnemies()
{
    foreach (var enemy in _enemies)
        if (enemy.Health > 0)
            yield return enemy;
}
```

### 自定义可遍历类

```csharp
public class Inventory : IEnumerable<Item>
{
    private readonly List<Item> _items = new();
    public void Add(Item item) => _items.Add(item);

    public IEnumerator<Item> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

// 现在可以用 foreach
var inv = new Inventory();
foreach (var item in inv) Console.WriteLine(item);
```

---

## 文件 I/O

`System.IO` 命名空间提供文件和目录操作。

### 简单读写

```csharp
using System.IO;

// 写入文本（覆盖）
File.WriteAllText("save.txt", "勇者 HP=100");

// 读取文本
string content = File.ReadAllText("save.txt");

// 按行读写
File.WriteAllLines("party.txt", new[] { "勇者,100", "法师,80" });
string[] lines = File.ReadAllLines("party.txt");

// 追加内容
File.AppendAllText("log.txt", $"{DateTime.Now}: 游戏开始\n");
```

### 文件判断与操作

```csharp
if (File.Exists("save.txt"))
    Console.WriteLine("存档存在");

File.Copy("save.txt", "save_backup.txt", overwrite: true);
File.Delete("temp.txt");
File.Move("old.txt", "new.txt");

var info = new FileInfo("save.txt");
Console.WriteLine($"大小: {info.Length} 字节");
```

### 目录操作

```csharp
Directory.CreateDirectory("saves");
string[] files = Directory.GetFiles("saves", "*.json");
Directory.Delete("temp_saves", recursive: true);
```

---

## 流（Stream）

流是**字节层面**的读写抽象，适合大文件或精细控制。

```csharp
// StreamWriter / StreamReader
using (var writer = new StreamWriter("game_log.txt"))
{
    writer.WriteLine("游戏开始");
    writer.WriteLine($"时间: {DateTime.Now}");
}

using (var reader = new StreamReader("game_log.txt"))
{
    string? line;
    while ((line = reader.ReadLine()) != null)
        Console.WriteLine(line);
}
```

### 何时用 Stream？

| 场景 | 推荐方式 |
|------|----------|
| 小文件（< 10MB） | `File.ReadAllText` / `WriteAllText` |
| 逐行处理 | `StreamReader` / `StreamWriter` |
| 二进制数据 | `FileStream` + `BinaryReader/Writer` |
| 内存临时缓冲 | `MemoryStream` |

---

## JSON 序列化

JSON 是游戏存档和配置的标准格式。C# 内置 `System.Text.Json`。

### 基本用法

```csharp
using System.Text.Json;

// 对象 → JSON
var player = new PlayerData { Name = "勇者", Level = 5, Gold = 1200 };
string json = JsonSerializer.Serialize(player);
// {"Name":"勇者","Level":5,"Gold":1200}

// JSON → 对象
PlayerData loaded = JsonSerializer.Deserialize<PlayerData>(json)!;

// 格式化输出
var options = new JsonSerializerOptions { WriteIndented = true };
string pretty = JsonSerializer.Serialize(player, options);
```

### JSON 属性控制

```csharp
using System.Text.Json.Serialization;

public class PlayerData
{
    [JsonPropertyName("player_name")]   // 自定义属性名
    public string Name { get; set; } = "";

    [JsonIgnore]                        // 不序列化
    public int TempScore { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Nickname { get; set; }  // null 时不序列化
}
```

### 集合序列化

```csharp
var inventory = new Dictionary<string, int>
{
    { "铁剑", 1 },
    { "药水", 5 }
};

string invJson = JsonSerializer.Serialize(inventory, new JsonSerializerOptions { WriteIndented = true });
// {
//   "铁剑": 1,
//   "药水": 5
// }
```

### 文件 + JSON（存档核心模式）

```csharp
// 保存到文件
public static void SaveToFile<T>(string path, T data)
{
    var options = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(data, options);
    File.WriteAllText(path, json);
}

// 从文件加载
public static T? LoadFromFile<T>(string path)
{
    if (!File.Exists(path)) return default;
    string json = File.ReadAllText(path);
    return JsonSerializer.Deserialize<T>(json);
}
```

---

## 路径处理

`Path` 类提供跨平台路径操作。

```csharp
using System.IO;

// 拼接路径（自动处理分隔符）
string path = Path.Combine("saves", "save1.json");

// 获取文件名
Path.GetFileName("/saves/save1.json");           // "save1.json"
Path.GetFileNameWithoutExtension("save1.json");  // "save1"
Path.GetExtension("save1.json");                 // ".json"

// 获取目录
Path.GetDirectoryName("/saves/save1.json");      // "/saves"

// 环境特殊文件夹（跨平台）
string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
string gameDir = Path.Combine(appData, "MyGame");
Directory.CreateDirectory(gameDir);
```

### 游戏存档路径最佳实践

```csharp
public static class SavePaths
{
    private static readonly string UserDataDir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MyGame");

    public static readonly string SavesDir = Path.Combine(UserDataDir, "saves");
    public static readonly string LeaderboardFile = Path.Combine(UserDataDir, "leaderboard.json");

    public static void EnsureDirectories() => Directory.CreateDirectory(SavesDir);

    public static string GetSavePath(int slot) =>
        Path.Combine(SavesDir, $"save_{slot}.json");
}
```

---

## 实战：游戏存档系统

完整代码见 [examples/save-system/](examples/save-system/)。

### 项目结构

```
examples/save-system/
├── SaveSystem.csproj   — 项目文件
├── Program.cs          — 主程序（演示所有功能）
├── PlayerData.cs       — 玩家数据模型
├── SaveManager.cs      — 存档管理器（JSON 读写）
└── Leaderboard.cs      — 排行榜（排序 + 文件持久化）
```

### PlayerData — 数据模型

```csharp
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

    public void AddItem(string name, int count = 1)
    {
        if (Inventory.ContainsKey(name)) Inventory[name] += count;
        else Inventory[name] = count;
    }

    public bool RemoveItem(string name, int count = 1)
    {
        if (!Inventory.TryGetValue(name, out int cur) || cur < count) return false;
        Inventory[name] -= count;
        if (Inventory[name] <= 0) Inventory.Remove(name);
        return true;
    }
}
```

### SaveManager — 存档管理器

```csharp
public class SaveManager
{
    private readonly string _savesDir;
    private readonly JsonSerializerOptions _jsonOptions;

    public SaveManager(string savesDir)
    {
        _savesDir = savesDir;
        Directory.CreateDirectory(_savesDir);
        _jsonOptions = new JsonSerializerOptions { WriteIndented = true };
    }

    public bool Save(PlayerData data, int slot)
    {
        string path = Path.Combine(_savesDir, $"save_{slot}.json");
        string json = JsonSerializer.Serialize(data, _jsonOptions);
        File.WriteAllText(path, json);
        return true;
    }

    public PlayerData? Load(int slot)
    {
        string path = Path.Combine(_savesDir, $"save_{slot}.json");
        if (!File.Exists(path)) return null;
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<PlayerData>(json, _jsonOptions);
    }

    public List<(int slot, PlayerData data)> ListSaves()
    {
        var saves = new List<(int, PlayerData)>();
        foreach (string file in Directory.GetFiles(_savesDir, "save_*.json"))
        {
            if (file.Contains("_backup")) continue;
            string name = Path.GetFileNameWithoutExtension(file);
            if (int.TryParse(name.Replace("save_", ""), out int slot))
            {
                var data = Load(slot);
                if (data != null) saves.Add((slot, data));
            }
        }
        return saves.OrderBy(s => s.Item1).ToList();
    }

    public void Backup(int slot)
    {
        string source = Path.Combine(_savesDir, $"save_{slot}.json");
        if (!File.Exists(source)) return;
        string backup = Path.Combine(_savesDir, $"save_{slot}_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json");
        File.Copy(source, backup);
    }
}
```

### Leaderboard — 排行榜

```csharp
public class LeaderboardEntry
{
    public string PlayerName { get; set; } = "";
    public int Score { get; set; }
    public int Level { get; set; }
    public DateTime AchievedAt { get; set; }
}

public class Leaderboard
{
    private readonly string _filePath;
    private readonly List<LeaderboardEntry> _entries = new();
    private const int MaxEntries = 10;

    public Leaderboard(string filePath)
    {
        _filePath = filePath;
        Load();
    }

    public void AddEntry(string playerName, int score, int level)
    {
        _entries.Add(new LeaderboardEntry
        {
            PlayerName = playerName, Score = score,
            Level = level, AchievedAt = DateTime.Now
        });

        var sorted = _entries.OrderByDescending(e => e.Score).Take(MaxEntries).ToList();
        _entries.Clear();
        _entries.AddRange(sorted);
        Save();
    }

    public void Display()
    {
        Console.WriteLine("\n  🏆 排行榜 TOP 10");
        Console.WriteLine("  ═══════════════════════════════════");
        for (int i = 0; i < _entries.Count; i++)
        {
            var e = _entries[i];
            string medal = i switch { 0 => "🥇", 1 => "🥈", 2 => "🥉", _ => $" {i + 1}" };
            Console.WriteLine($"  {medal} {e.PlayerName,-12} {e.Score,5} 分  Lv.{e.Level}");
        }
    }

    public int GetHighScore() => _entries.Count > 0 ? _entries[0].Score : 0;

    public int GetPlayerRank(string name)
    {
        for (int i = 0; i < _entries.Count; i++)
            if (_entries[i].PlayerName == name) return i + 1;
        return -1;
    }

    private void Save()
    {
        string? dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        File.WriteAllText(_filePath, JsonSerializer.Serialize(_entries, new JsonSerializerOptions { WriteIndented = true }));
    }

    private void Load()
    {
        if (!File.Exists(_filePath)) return;
        string json = File.ReadAllText(_filePath);
        var entries = JsonSerializer.Deserialize<List<LeaderboardEntry>>(json);
        if (entries != null) { _entries.Clear(); _entries.AddRange(entries); }
    }
}
```

### 运行方式

```bash
cd examples/save-system
dotnet run
```

---

## 常见错误

### ❌ KeyNotFoundException

```csharp
var dict = new Dictionary<string, int> { { "HP", 100 } };
// int hp = dict["MP"];  // ❌ KeyNotFoundException!

// ✅ 用 TryGetValue
if (dict.TryGetValue("MP", out int mp)) Console.WriteLine(mp);
```

### ❌ 遍历时修改集合

```csharp
var items = new List<string> { "铁剑", "药水", "盾牌" };
// foreach (var item in items)
//     if (item == "药水") items.Remove(item);  // ❌ InvalidOperationException!

// ✅ 用 RemoveAll 或倒序 for
items.RemoveAll(x => x == "药水");
```

### ❌ 路径硬编码

```csharp
// ❌ 不跨平台
string path = "C:\\Users\\Player\\saves\\save.json";

// ✅ 用 Path.Combine
string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "MyGame", "saves", "save.json");
```

### ❌ 文件不存在时读取

```csharp
// ❌ FileNotFoundException
// string content = File.ReadAllText("不存在.txt");

// ✅ 先判断
if (File.Exists("save.txt"))
    Console.WriteLine(File.ReadAllText("save.txt"));
```

### ❌ JSON 私有属性不序列化

```csharp
public class PlayerData
{
    private int SecretCode { get; set; } = 42;  // ❌ 默认不序列化

    [JsonInclude]
    private int IncludedSecret { get; set; } = 99;  // ✅ 强制序列化
}
```

---

## 练习题

### 练习 1：背包管理系统

实现 `Backpack` 类，用 `Dictionary<string, int>` 管理道具：
- `AddItem(name, count)` / `RemoveItem(name, count)` / `GetItems()`
- `SaveToFile(path)` / `LoadFromFile(path)` — JSON 持久化

### 练习 2：地图存档

用二维数组表示地图，序列化为 JSON 文件，支持不同地图块类型（草地、墙壁、宝箱、传送门）。

### 练习 3：战斗日志系统

用 `Queue<string>` 实现战斗日志：最多保存最近 50 条，超过自动移除最旧的，支持持久化到文件。

### 练习 4：成就系统

用 `HashSet<string>` 实现：`Unlock(achievement)` / `Has(achievement)` / `GetAll()`，持久化到 JSON。

### 练习 5：多存档槽位管理器

扩展 `SaveManager`：支持 5 个槽位、显示存档时间、自动备份、存档损坏时恢复备份。

---

## 知识检查清单

完成本章后，你应该能够：

- [ ] 声明和使用一维数组、多维数组、锯齿数组
- [ ] 使用 `List<T>` 增删改查、排序、查找
- [ ] 使用 `Dictionary<K,V>` 管理键值对，用 `TryGetValue` 安全取值
- [ ] 用 `HashSet<T>` 去重和集合运算（交集、并集、差集）
- [ ] 用 `Queue<T>` 实现先进先出逻辑
- [ ] 用 `Stack<T>` 实现后进先出逻辑
- [ ] 理解 `IEnumerable<T>` 和 `yield return` 迭代器
- [ ] 用 `File.ReadAllText` / `WriteAllText` 读写文本文件
- [ ] 用 `StreamReader` / `StreamWriter` 逐行读写
- [ ] 用 `System.Text.Json` 序列化和反序列化对象
- [ ] 使用 `[JsonPropertyName]`、`[JsonIgnore]` 控制 JSON 行为
- [ ] 用 `Path.Combine` 拼接跨平台路径
- [ ] 实现完整的 JSON 文件存档系统
- [ ] 实现排行榜（读取、排序、写入）
- [ ] 避免集合遍历时修改、文件不存在等常见错误

---

> **下一章**：[第06章 - Unity 入门](../06-unity-intro/) — 进入游戏引擎实战，用 Unity 创建第一个游戏场景。
