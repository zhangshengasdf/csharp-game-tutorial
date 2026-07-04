# 第04章：C# 进阶特性

> **目标**：掌握泛型、委托、事件、LINQ、async/await 等进阶特性，用它们重构游戏系统。
>
> **实战项目**：泛型背包系统 `Inventory<T>`、LINQ 查询道具、事件驱动战斗、async 资源加载。
>
> **前置知识**：[第03章 - 面向对象编程](../03-oop/)

---

## TL;DR

```
泛型     = class/method<T> where T : I  → 一份代码，适用多种类型
委托     = delegate / Action / Func     → 方法的变量，回调的基础
事件     = event + EventHandler<T>       → 发布/订阅，解耦系统
Lambda   = (x) => x + 1                 → 匿名函数，简洁回调
LINQ     = from/select/where/group      → 声明式数据查询
扩展方法 = static (this T x)            → 给现有类型"加方法"
async    = async Task + await            → 异步不阻塞，加载不卡顿
模式匹配 = switch expr + property pattern → 更强大的条件分支
```

---

## 目录

- [泛型（Generics）](#泛型generics)
- [委托（Delegate）](#委托delegate)
- [事件（Event）](#事件event)
- [Lambda 表达式](#lambda-表达式)
- [LINQ 查询](#linq-查询)
- [扩展方法](#扩展方法)
- [async/await 异步编程](#asyncawait-异步编程)
- [nameof 与可空引用类型](#nameof-与可空引用类型)
- [反射简介](#反射简介)
- [模式匹配进阶](#模式匹配进阶)
- [实战：进阶游戏系统](#实战进阶游戏系统)
- [常见错误](#常见错误)
- [练习题](#练习题)
- [知识检查清单](#知识检查清单)

---

## 泛型（Generics）

泛型让你编写**一份代码，适用多种类型**，同时保持类型安全。

### 为什么需要泛型？

没有泛型时，每种类型都要写一遍：

```csharp
// 没有泛型：重复代码
public class IntStack
{
    private int[] _items = new int[100];
    private int _top = 0;
    public void Push(int item) => _items[_top++] = item;
    public int Pop() => _items[--_top];
}

public class StringStack
{
    private string[] _items = new string[100];
    private int _top = 0;
    public void Push(string item) => _items[_top++] = item;
    public string Pop() => _items[--_top];
}
```

有了泛型，只写一份：

```csharp
// 泛型：一份代码，适用任何类型
public class Stack<T>
{
    private T[] _items = new T[100];
    private int _top = 0;
    public void Push(T item) => _items[_top++] = item;
    public T Pop() => _items[--_top];
}

// 使用
var intStack = new Stack<int>();
intStack.Push(42);
int val = intStack.Pop();       // 返回 int

var strStack = new Stack<string>();
strStack.Push("hello");
string s = strStack.Pop();      // 返回 string
```

### 泛型类与方法

```csharp
// 泛型类：单参数
public class Box<T>
{
    public T Content { get; set; }
}

// 泛型类：多参数
public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }
}

// 泛型方法：T 由参数推断
public static T[] CreateArray<T>(T item, int count)
{
    T[] array = new T[count];
    Array.Fill(array, item);
    return array;
}

// 使用：T 自动推断为 string
string[] names = CreateArray("勇者", 5);
```

### 泛型约束（where）

约束告诉编译器 T 必须满足什么条件：

```csharp
// T 必须是值类型
public class StatBuffer<T> where T : struct { }

// T 必须是引用类型
public class EntityPool<T> where T : class { }

// T 必须有无参构造函数
public class Factory<T> where T : new()
{
    public T Create() => new T();
}

// T 必须继承某个类
public class Repository<T> where T : Character { }

// T 必须实现某个接口
public class Inventory<T> where T : IValuable
{
    private List<T> _items = new();

    public int GetTotalValue() =>
        _items.Sum(item => item.Price);  // 约束保证 T 有 Price 属性
}

// 多个约束
public class GameEntity<T> where T : Character, IDamageable, new() { }
```

### 内置泛型类型

```csharp
// List<T> — 动态数组
List<int> scores = new() { 100, 95, 88 };
scores.Add(72);

// Dictionary<TKey, TValue> — 键值对
Dictionary<string, int> inventory = new()
{
    { "铁剑", 1 },
    { "药水", 5 }
};
inventory["暗影匕首"] = 1;

// Queue<T> — 队列（先进先出）
Queue<string> actionQueue = new();
actionQueue.Enqueue("移动");
string next = actionQueue.Dequeue(); // "移动"

// Stack<T> — 栈（后进先出）
Stack<string> undoStack = new();
undoStack.Push("步骤1");
string last = undoStack.Pop(); // "步骤1"

// HashSet<T> — 集合（自动去重）
HashSet<string> discoveredItems = new();
discoveredItems.Add("铁剑");
discoveredItems.Add("铁剑");  // 重复，不会添加
```

---

## 委托（Delegate）

**委托**是方法的引用类型——可以把方法赋值给变量，作为参数传递。

### 自定义委托

```csharp
// 定义委托类型：接受 int，返回 bool
public delegate bool FilterDelegate(int value);

// 使用
FilterDelegate filter = n => n > 0;
Console.WriteLine(filter(5));   // True
Console.WriteLine(filter(-3));  // False

// 传递委托作为参数
public static List<int> FilterList(List<int> list, FilterDelegate filter)
{
    return list.Where(n => filter(n)).ToList();
}
```

### 内置委托类型

C# 提供三种常用委托，不用自定义：

```csharp
// Action：无返回值的方法
Action<string> print = msg => Console.WriteLine(msg);
Action<int, int> attack = (atk, def) =>
    Console.WriteLine($"攻击 {atk} vs 防御 {def}");

// Func：有返回值的方法
Func<int, int, int> calculateDamage = (atk, def) => Math.Max(1, atk - def);
int dmg = calculateDamage(30, 12);  // 18

// Predicate：返回 bool（判断条件）
Predicate<int> isPositive = n => n > 0;
```

### 多播委托

一个委托可以引用多个方法：

```csharp
Action onBattleStart = () => Console.WriteLine("战斗开始！");
onBattleStart += () => Console.WriteLine("播放战斗 BGM");
onBattleStart += () => Console.WriteLine("镜头聚焦敌人");

onBattleStart(); // 依次执行所有方法
```

---

## 事件（Event）

事件是基于委托的**发布/订阅模式**——对象声明事件，外部订阅并响应。

### 基本事件

```csharp
// 1. 定义事件参数
public class DamageEventArgs : EventArgs
{
    public string TargetName { get; }
    public int Damage { get; }
    public int RemainingHp { get; }

    public DamageEventArgs(string target, int damage, int hp)
    {
        TargetName = target;
        Damage = damage;
        RemainingHp = hp;
    }
}

// 2. 发布者：声明并触发事件
public class CombatUnit
{
    public string Name { get; }
    public int Health { get; private set; }

    // 声明事件
    public event EventHandler<DamageEventArgs>? OnDamage;
    public event EventHandler? OnDeath;

    public CombatUnit(string name, int health)
    {
        Name = name;
        Health = health;
    }

    public void TakeDamage(int damage)
    {
        Health = Math.Max(0, Health - damage);
        OnDamage?.Invoke(this, new DamageEventArgs(Name, damage, Health));

        if (Health <= 0)
            OnDeath?.Invoke(this, EventArgs.Empty);
    }
}

// 3. 订阅者：用 += 订阅
var hero = new CombatUnit("勇者", 100);

hero.OnDamage += (sender, e) =>
    Console.WriteLine($"{e.TargetName} 受到 {e.Damage} 伤害，剩余 HP: {e.RemainingHp}");

hero.OnDeath += (sender, e) =>
    Console.WriteLine($"{hero.Name} 阵亡了！");

// 4. 触发
hero.TakeDamage(30);  // 勇者 受到 30 伤害，剩余 HP: 70
hero.TakeDamage(80);  // 勇者 受到 80 伤害，剩余 HP: 0
                       // 勇者 阵亡了！
```

### 事件的好处：解耦

```
没有事件：战斗系统直接调用 UI、音效、日志 → 紧耦合
有了事件：战斗系统只发布事件，谁关心谁订阅 → 松耦合

战斗系统 ←→ UI（订阅 OnDamage，更新血条）
       ←→ 音效（订阅 OnDamage，播放受伤音效）
       ←→ 日志（订阅 OnDamage，记录战斗日志）
       ←→ 成就（订阅 OnDeath，解锁成就）
```

### 事件最佳实践

```csharp
// 1. 用 EventHandler<T> 而非自定义委托
public event EventHandler<DamageEventArgs>? OnDamage;  // ✅ 推荐

// 2. 用 ?.Invoke 避免空引用
OnDamage?.Invoke(this, args);  // ✅

// 3. 线程安全的触发方式
var handler = OnDamage;
handler?.Invoke(this, args);   // ✅ 多线程安全
```

---

## Lambda 表达式

Lambda 是匿名函数的简洁写法，广泛用于 LINQ、事件、委托。

### 基本语法

```csharp
// 完整形式：(参数) => { 函数体 }
Func<int, int, int> add = (a, b) => { return a + b; };

// 简化：单表达式可省略 {} 和 return
Func<int, int, int> add2 = (a, b) => a + b;

// 单参数可省略括号
Action<string> print = msg => Console.WriteLine(msg);

// 无参数
Action greet = () => Console.WriteLine("你好！");
```

### 变量捕获

Lambda 可以捕获外部变量（闭包）：

```csharp
int bonusDamage = 10;

Func<int, int> attack = baseDmg => baseDmg + bonusDamage;

Console.WriteLine(attack(20));  // 30（20 + 10）

bonusDamage = 20;  // 修改被捕获的变量
Console.WriteLine(attack(20));  // 40（20 + 20）— Lambda 捕获的是变量引用
```

**注意**：在循环中捕获变量要小心：

```csharp
// ⚠️ 经典陷阱：循环变量捕获
var actions = new List<Action>();
for (int i = 0; i < 3; i++)
{
    actions.Add(() => Console.WriteLine(i));
}
foreach (var action in actions) action();
// 输出：3 3 3（不是 0 1 2！因为捕获的是变量 i 的引用）

// ✅ 修复：用局部变量
for (int i = 0; i < 3; i++)
{
    int captured = i;  // 每次循环创建新变量
    actions.Add(() => Console.WriteLine(captured));
}
// 输出：0 1 2
```

---

## LINQ 查询

LINQ（Language Integrated Query）让你用声明式语法查询数据。

### 查询语法 vs 方法语法

```csharp
var items = new List<Item>
{
    new("铁剑",     100, Rarity.Common),
    new("暗影匕首",  350, Rarity.Rare),
    new("龙鳞甲",    800, Rarity.Epic),
    new("圣光之锤", 1500, Rarity.Legendary),
    new("治疗药水",   25, Rarity.Common),
};

// 查询语法（SQL 风格）
var expensive = from item in items
                where item.Price > 200
                orderby item.Price descending
                select item;

// 方法语法（链式调用）— 更常用
var expensive2 = items
    .Where(item => item.Price > 200)
    .OrderByDescending(item => item.Price)
    .ToList();

// 两者完全等价，编译后生成相同代码
```

### 常用 LINQ 操作

```csharp
var items = new List<Item> { /* ... */ };

// ── 筛选 ──
var rare = items.Where(i => i.Rarity >= Rarity.Rare);
var first = items.First(i => i.Rarity == Rarity.Epic);
bool any = items.Any(i => i.Price > 1000);     // 是否存在
bool all = items.All(i => i.Price > 0);          // 是否全部满足

// ── 投影 ──
var names = items.Select(i => i.Name);                    // 提取名称
var summary = items.Select(i => $"{i.Name}: {i.Price}"); // 格式化

// ── 排序 ──
var byPrice = items.OrderBy(i => i.Price);
var byRarity = items.OrderByDescending(i => i.Rarity);
var multi = items.OrderBy(i => i.Rarity).ThenBy(i => i.Price);

// ── 分组 ──
var grouped = items.GroupBy(i => i.Rarity);
foreach (var group in grouped)
{
    Console.WriteLine($"[{group.Key}] {group.Count()} 件");
    foreach (var item in group)
        Console.WriteLine($"  {item.Name}");
}

// ── 聚合 ──
int total = items.Sum(i => i.Price);
double avg = items.Average(i => i.Price);
int max = items.Max(i => i.Price);
int min = items.Min(i => i.Price);

// ── 转换 ──
List<string> nameList = items.Select(i => i.Name).ToList();
Dictionary<string, int> priceMap = items.ToDictionary(i => i.Name, i => i.Price);
```

### LINQ 连接（Join）

```csharp
var items = new List<Item>
{
    new("铁剑", 100, Rarity.Common),
    new("暗影匕首", 350, Rarity.Rare),
};

var owners = new List<(string ItemName, string Owner)>
{
    ("铁剑", "勇者"),
    ("暗影匕首", "盗贼"),
};

// 内连接
var joined = from item in items
             join owner in owners on item.Name equals owner.ItemName
             select new { item.Name, owner.Owner, item.Price };

foreach (var j in joined)
    Console.WriteLine($"{j.Name} → {j.Owner} ({j.Price} 金币)");
```

### 延迟执行 vs 立即执行

```csharp
// 延迟执行：定义查询但不立即计算
var query = items.Where(i => i.Price > 100);  // 此时不遍历

// 立即执行：触发计算
List<Item> result = query.ToList();  // 此时遍历

// ⚠️ 每次调用都会重新遍历！如果需要多次使用结果，先 ToList() 缓存
```

---

## 扩展方法

扩展方法给**现有类型**添加新方法，无需修改原始代码或继承。

### 定义扩展方法

```csharp
// 1. 必须在静态类中
// 2. 第一个参数用 this 修饰
public static class StringExtensions
{
    public static string Wrap(this string text, string wrapper) =>
        $"{wrapper}{text}{wrapper}";

    public static string Repeat(this string text, int count) =>
        string.Concat(Enumerable.Repeat(text, count));
}

// 使用（像实例方法一样调用）
string name = "勇者";
string quoted = name.Wrap("\"");  // "勇者"
string repeated = "Ha".Repeat(3); // HaHaHa
```

### 游戏中常用的扩展方法

```csharp
public static class GameExtensions
{
    // 给 List<Item> 添加格式化输出
    public static string ToInventoryString(this List<Item> items)
    {
        if (items.Count == 0) return "[空背包]";
        return string.Join("\n", items.Select(i =>
            $"  • {i.Name,-12} {i.Price,6} 金币 [{i.Rarity}]"));
    }

    // 给 int 添加范围限制
    public static int Clamp(this int value, int min, int max) =>
        value < min ? min : value > max ? max : value;

    // 给枚举添加中文名
    public static string ToChinese(this Rarity rarity) => rarity switch
    {
        Rarity.Common    => "普通",
        Rarity.Rare      => "稀有",
        Rarity.Epic      => "史诗",
        Rarity.Legendary => "传说",
        _                => "未知"
    };
}

// 使用
int hp = 150.Clamp(0, 100);  // 100
string rarityName = Rarity.Epic.ToChinese();  // "史诗"
```

---

## async/await 异步编程

异步编程让程序在等待 I/O（网络、文件、加载资源）时**不阻塞**主线程。

### 为什么需要异步？

```
同步加载：
  加载纹理 [████████████] 500ms
  加载音频 [████████████] 300ms    ← 串行，总耗时 800ms
  加载模型 [████████████] 400ms

异步加载：
  加载纹理 [████████████] 500ms
  加载音频 [████████]    300ms    ← 并行，总耗时 ≈ 500ms
  加载模型 [████████████████] 400ms
```

### 基本 async/await

```csharp
// async 方法返回 Task 或 Task<T>
public static async Task<string> LoadTextureAsync(string filename)
{
    Console.WriteLine($"开始加载 {filename}...");
    await Task.Delay(1000);  // 模拟耗时操作
    return $"纹理[{filename}] 已加载";
}

// 调用 async 方法
public static async Task GameLoadAsync()
{
    string result = await LoadTextureAsync("hero.png");
    Console.WriteLine(result);
}

// 入口点
static async Task Main(string[] args)
{
    await GameLoadAsync();
}
```

### 并行执行

```csharp
// 顺序执行（慢）
string texture = await LoadTextureAsync("terrain.png");   // 500ms
string audio = await LoadAudioAsync("bgm.ogg");           // 300ms
// 总耗时 800ms

// 并行执行（快）
Task<string> textureTask = LoadTextureAsync("terrain.png");
Task<string> audioTask = LoadAudioAsync("bgm.ogg");

string[] results = await Task.WhenAll(textureTask, audioTask);
// 总耗时 ≈ 500ms（取最长的）
```

### CancellationToken（取消）

```csharp
public async Task LoadWithCancellationAsync(CancellationToken token)
{
    for (int i = 0; i < 10; i++)
    {
        token.ThrowIfCancellationRequested();
        await Task.Delay(200, token);
        Console.WriteLine($"已加载 {(i + 1) * 10}%");
    }
}

// 使用
using var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromSeconds(3)); // 3 秒后自动取消

try
{
    await LoadWithCancellationAsync(cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("加载已取消");
}
```

### 进度报告

```csharp
public async Task LoadWithProgressAsync(IProgress<int> progress)
{
    for (int i = 0; i <= 100; i += 10)
    {
        await Task.Delay(100);
        progress.Report(i);
    }
}

// 使用
var progress = new Progress<int>(percent =>
{
    Console.Write($"\r加载进度: {percent}%");
});

await LoadWithProgressAsync(progress);
```

### 游戏场景加载示例

```csharp
public class GameSceneLoader
{
    public async Task LoadSceneAsync(string sceneName, IProgress<string> progress)
    {
        // 阶段 1：加载配置
        progress.Report("读取场景配置...");
        await Task.Delay(100);

        // 阶段 2：并行加载基础资源
        progress.Report("加载基础资源...");
        await Task.WhenAll(
            LoadAssetAsync("地形", 200),
            LoadAssetAsync("光照", 150),
            LoadAssetAsync("天空盒", 100)
        );

        // 阶段 3：并行加载实体
        progress.Report("加载实体资源...");
        await Task.WhenAll(
            LoadAssetAsync("怪物模型", 300),
            LoadAssetAsync("道具贴图", 200),
            LoadAssetAsync("特效", 250)
        );

        progress.Report("场景加载完成！");
    }

    private async Task LoadAssetAsync(string name, int delayMs)
    {
        await Task.Delay(delayMs);
    }
}
```

### async/await 注意事项

```csharp
// ❌ 不要用 .Result 或 .Wait() 阻塞（可能死锁）
// string result = LoadTextureAsync("hero.png").Result;

// ✅ 用 await
string result = await LoadTextureAsync("hero.png");

// ❌ async void（除了事件处理器，异常无法捕获）
async void DoWork() { }

// ✅ async Task
async Task DoWorkAsync() { }
```

---

## nameof 与可空引用类型

### nameof 运算符

```csharp
// nameof 返回变量/类型/成员的名称字符串
public void SetName(string name)
{
    // 重构安全：改参数名时 nameof 自动更新
    ArgumentNullException.ThrowIfNull(name, nameof(name));
    Console.WriteLine($"参数 {nameof(name)} = {name}");
}

Console.WriteLine(nameof(Player));       // "Player"
Console.WriteLine(nameof(List<int>));    // "List"
Console.WriteLine(nameof(Player.Health)); // "Health"
```

### 可空引用类型

C# 8.0+ 引入的空安全机制：

```csharp
// 启用方式：在 .csproj 中添加
// <Nullable>enable</Nullable>

// string — 不可为 null
string name = "勇者";
// name = null;  // ⚠️ 编译警告

// string? — 可以为 null
string? nickname = null;

// 使用可空值
if (nickname is not null)
{
    Console.WriteLine(nickname.Length);  // 安全访问
}

// 空合并运算符 ??
string displayName = nickname ?? "无名氏";

// 空条件运算符 ?.
int? length = nickname?.Length;  // nickname 为 null 时返回 null
```

### 在游戏中的实践

```csharp
public class Player
{
    // 不可空：必须初始化
    public string Name { get; set; } = "未命名";
    public int Health { get; set; } = 100;

    // 可空：可能没有装备
    public Item? EquippedWeapon { get; set; }
    public Item? EquippedArmor { get; set; }

    public int GetAttackBonus()
    {
        // 安全访问可空属性
        return EquippedWeapon?.Price / 10 ?? 0;
    }
}
```

---

## 反射简介

反射（Reflection）在运行时获取类型信息，常用于序列化、插件系统等。

```csharp
using System.Reflection;

// 获取类型信息
Type type = typeof(Player);
Console.WriteLine($"类名: {type.Name}");
Console.WriteLine($"是否抽象: {type.IsAbstract}");

// 从对象获取类型
var hero = new Player("勇者");
Type heroType = hero.GetType();

// 获取属性
PropertyInfo[] properties = type.GetProperties();
foreach (var prop in properties)
{
    Console.WriteLine($"  属性: {prop.Name} ({prop.PropertyType.Name})");
}

// 自动序列化（简化版）
public static string Serialize<T>(T obj)
{
    Type type = obj!.GetType();
    var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

    var pairs = props
        .Where(p => p.CanRead)
        .Select(p => $"{p.Name}={p.GetValue(obj)}");

    return string.Join(", ", pairs);
}

var hero2 = new Player("勇者") { Health = 100, Level = 5 };
Console.WriteLine(Serialize(hero2));
// Name=勇者, Health=100, Level=5, ...
```

**性能注意**：反射比直接调用慢 10-100 倍，只在必要时使用（序列化、插件、编辑器工具）。高频操作用泛型或直接调用。

---

## 模式匹配进阶

### switch 表达式

```csharp
// 基础 switch 表达式
string GetRarityColor(Rarity rarity) => rarity switch
{
    Rarity.Common    => "白色",
    Rarity.Uncommon  => "绿色",
    Rarity.Rare      => "蓝色",
    Rarity.Epic      => "紫色",
    Rarity.Legendary => "橙色",
    _                => "灰色"
};

// 类型模式
string Describe(object obj) => obj switch
{
    Player  => "玩家角色",
    Enemy   => "敌人",
    NPC     => "友好 NPC",
    Item    => "道具",
    _       => "未知对象"
};

// 元组模式
string GetCombatResult(int atk, int def) => (atk, def) switch
{
    ( > 50, < 10 )  => "碾压",
    ( > 30, _ )     => "强力攻击",
    ( _, > 50 )     => "几乎无效",
    _               => "普通攻击"
};
```

### 属性模式

```csharp
// 匹配对象的属性值
string GetStatus(Player player) => player switch
{
    { Health: 0 }             => "已死亡",
    { Health: < 20 }          => "濒死",
    { EquippedWeapon: null }  => "无武器",
    { Level: > 20 }           => "高级冒险者",
    _                         => "正常"
};

// 嵌套属性模式
string DescribeItem(Item item) => item switch
{
    { Rarity: Rarity.Legendary, Price: > 1000 } => "传说级宝物",
    { Rarity: Rarity.Legendary }                => "传说物品",
    { Price: > 500 }                            => "贵重物品",
    { Name: "治疗药水" }                         => "常用消耗品",
    _                                           => "普通物品"
};
```

---

## 实战：进阶游戏系统

现在把所有概念整合，构建进阶游戏系统。

### 项目结构

```
examples/inventory-system/
├── InventorySystem.csproj
├── Program.cs          — 主程序（演示所有功能）
├── Item.cs             — 道具定义（record + 枚举）
├── Inventory.cs        — 泛型背包系统
├── CombatUnit.cs       — 事件驱动战斗
└── Extensions.cs       — 扩展方法

examples/async-demo/
├── AsyncDemo.csproj
└── Program.cs          — async/await 加载演示
```

### 1. 泛型背包系统

```csharp
// Inventory<T> — 带约束的泛型类
public class Inventory<T> : IEnumerable<T> where T : IValuable
{
    private readonly List<T> _items = new();
    public int MaxCapacity { get; }
    public int Count => _items.Count;
    public bool IsFull => Count >= MaxCapacity;

    public Inventory(int maxCapacity) => MaxCapacity = maxCapacity;

    public bool Add(T item)
    {
        if (IsFull) return false;
        _items.Add(item);
        return true;
    }

    public T? Find(Predicate<T> match) => _items.Find(match);

    // 泛型约束保证 T 有 Price 属性
    public int GetTotalValue() => _items.Sum(item => item.Price);

    public IEnumerator<T> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

// 使用
var backpack = new Inventory<Item>(maxCapacity: 10);
backpack.Add(new Item("铁剑", 100, Rarity.Common));
backpack.Add(new Item("暗影匕首", 350, Rarity.Rare));

foreach (var item in backpack)
    Console.WriteLine(item);
```

### 2. LINQ 查询道具

```csharp
var items = new List<Item> { /* ... */ };

// 按稀有度分组
var grouped = items
    .GroupBy(i => i.Rarity)
    .OrderBy(g => g.Key);

foreach (var group in grouped)
{
    Console.WriteLine($"[{group.Key}] {group.Count()} 件:");
    foreach (var item in group.OrderByDescending(i => i.Price))
        Console.WriteLine($"  {item.Name} - {item.Price} 金币");
}

// 统计
Console.WriteLine($"平均价格: {items.Average(i => i.Price):F0}");
Console.WriteLine($"最贵: {items.MaxBy(i => i.Price)?.Name}");
```

### 3. 事件驱动战斗

```csharp
var hero = new CombatUnit("勇者", health: 120, attack: 25);
var enemy = new CombatUnit("哥布林", health: 60, attack: 10);

// 订阅事件
hero.OnDamage += (sender, e) =>
    Console.WriteLine($"{e.UnitName} -{e.Damage} HP → {e.RemainingHp}");
hero.OnDeath += (sender, e) =>
    Console.WriteLine($"{e.UnitName} 阵亡！");

// 战斗日志（独立观察者）
var log = new BattleLog();
hero.OnDamage += log.RecordDamage;
enemy.OnDamage += log.RecordDamage;

// 战斗
hero.Attack(enemy);
enemy.Attack(hero);
hero.Attack(enemy);

// 输出日志
log.PrintReport();
```

### 4. async 资源加载

```csharp
// 并行加载
var sw = Stopwatch.StartNew();

Task<string> texTask = LoadTextureAsync("terrain.png");
Task<string> audTask = LoadAudioAsync("bgm.ogg");
Task<string> modTask = LoadModelAsync("dragon.glb");

await Task.WhenAll(texTask, audTask, modTask);
Console.WriteLine($"全部加载完成 (耗时 {sw.ElapsedMilliseconds}ms)");
```

完整代码见 [examples/inventory-system/](examples/inventory-system/) 和 [examples/async-demo/](examples/async-demo/)。

---

## 常见错误

### ❌ 泛型约束遗漏

```csharp
public class Inventory<T>
{
    private List<T> _items = new();

    public int GetTotalValue()
    {
        // ❌ 编译错误：T 没有 Price 属性
        return _items.Sum(item => item.Price);
    }
}

// ✅ 添加约束
public class Inventory<T> where T : IValuable
{
    // 现在 T 保证有 Price 属性
}
```

### ❌ 事件未解订阅（内存泄漏）

```csharp
// 如果订阅者生命周期比发布者短，记得取消订阅
public class UI
{
    public void Subscribe(CombatUnit unit)
    {
        unit.OnDamage += HandleDamage;
    }

    public void Unsubscribe(CombatUnit unit)
    {
        unit.OnDamage -= HandleDamage;  // ✅ 防止内存泄漏
    }

    private void HandleDamage(object? sender, DamageEventArgs e) { }
}
```

### ❌ Lambda 循环变量捕获

```csharp
// ⚠️ 经典陷阱
for (int i = 0; i < 5; i++)
{
    buttons[i].OnClick += () => Console.WriteLine(i);
}
// 所有按钮都输出 5！

// ✅ 修复
for (int i = 0; i < 5; i++)
{
    int captured = i;
    buttons[i].OnClick += () => Console.WriteLine(captured);
}
```

### ❌ async void

```csharp
// ❌ 异常无法捕获
async void LoadData()
{
    throw new Exception("出错了");  // 崩溃！
}

// ✅ 用 async Task
async Task LoadDataAsync()
{
    throw new Exception("出错了");  // 可以被 await 捕获
}
```

### ❌ .Result 阻塞

```csharp
// ❌ 可能死锁
string result = LoadAsync().Result;

// ✅ 用 await
string result = await LoadAsync();
```

### ❌ LINQ 延迟执行导致重复计算

```csharp
// ⚠️ 每次使用都重新计算
var expensive = items.Where(i => i.Price > 100);
Console.WriteLine(expensive.Count());  // 遍历一次
Console.WriteLine(expensive.First());  // 又遍历一次

// ✅ 缓存结果
var expensive = items.Where(i => i.Price > 100).ToList();
```

---

## 练习题

### 练习 1：泛型队列

实现 `GameQueue<T>`：
- `Enqueue(T item)` / `T Dequeue()` / `T Peek()`
- `int Count` / `bool IsEmpty`
- 约束 `where T : notnull`

### 练习 2：LINQ 道具商店

创建道具列表，用 LINQ 实现：
- 按价格区间筛选（100-500）
- 按稀有度分组统计数量
- 找出每个稀有度中最贵的物品
- 计算购买力：给定金币数，列出能买得起的物品

### 练习 3：事件驱动的成就系统

```csharp
public class AchievementSystem
{
    public event EventHandler<AchievementEventArgs>? OnAchievementUnlocked;

    // 订阅战斗事件，满足条件时解锁成就
    public void SubscribeToCombat(CombatUnit unit) { }
}
```

实现：
- "初战"：第一次战斗
- "百人斩"：击杀 100 个敌人
- "不死鸟"：HP 降至 0 后复活

### 练习 4：异步关卡加载器

实现 `LevelLoader`：
- 并行加载地图、怪物、道具、UI
- 支持 `CancellationToken` 取消
- 用 `IProgress<string>` 报告进度
- 加载失败时重试（最多 3 次）

### 练习 5：扩展方法工具箱

为游戏常用类型添加扩展方法：
- `int.ToFormattedString()` → `"1,234"`
- `string.Truncate(int max)` → 截断并加 "..."
- `List<T>.RandomElement()` → 随机取一个
- `Rarity.GetColor()` → 返回颜色名称

---

## 知识检查清单

完成本章后，你应该能够：

- [ ] 定义泛型类、方法、接口
- [ ] 使用 `where` 约束泛型类型参数
- [ ] 使用 `List<T>`、`Dictionary<K,V>` 等泛型集合
- [ ] 理解委托的概念，使用 `Action`、`Func`、`Predicate`
- [ ] 定义和触发事件（`event`、`EventHandler<T>`）
- [ ] 用 Lambda 表达式简化委托和 LINQ
- [ ] 理解 Lambda 变量捕获的陷阱
- [ ] 使用 LINQ 查询语法和方法语法
- [ ] 掌握常用 LINQ 操作（Where/Select/GroupBy/OrderBy/聚合）
- [ ] 理解 LINQ 延迟执行 vs 立即执行
- [ ] 定义和使用扩展方法
- [ ] 使用 `async`/`await` 编写异步方法
- [ ] 用 `Task.WhenAll` 并行执行多个异步任务
- [ ] 使用 `CancellationToken` 取消异步操作
- [ ] 使用 `IProgress<T>` 报告进度
- [ ] 用 `nameof` 获取成员名称字符串
- [ ] 理解可空引用类型和 `?`/`??` 运算符
- [ ] 了解反射的基本用法（`Type`、`GetType`）
- [ ] 使用 switch 表达式和属性模式
- [ ] 避免常见的泛型、事件、async 错误

---

> **下一章**：[第05章 - 集合进阶与文件 I/O](../05-collections-io/) — 深入集合操作、文件读写、JSON 序列化，实现游戏存档系统。
