# 第02章：C# 基础语法

> **实战项目**：简易 RPG 角色生成器（属性分配、种族选择、输出角色表）
> **前置知识**：第01章 — C# 环境搭建与 Hello World

---

## TL;DR

本章带你掌握 C# 基础语法：变量、数据类型、运算符、控制流、循环、方法、字符串操作和类型转换。学完后，你将用这些知识构建一个 **RPG 角色生成器**，为后续的游戏开发打下坚实基础。

---

## 目录

1. [变量与数据类型](#1-变量与数据类型)
2. [值类型 vs 引用类型](#2-值类型-vs-引用类型)
3. [变量声明与初始化](#3-变量声明与初始化)
4. [常量（const / readonly）](#4-常量const--readonly)
5. [运算符](#5-运算符)
6. [控制流](#6-控制流)
7. [循环](#7-循环)
8. [方法](#8-方法)
9. [字符串操作](#9-字符串操作)
10. [类型转换](#10-类型转换)
11. [可空类型](#11-可空类型)
12. [实战：RPG 角色生成器](#12-实战rpg-角色生成器)
13. [常见错误](#13-常见错误)
14. [练习题](#14-练习题)
15. [知识检查清单](#15-知识检查清单)

---

## 1. 变量与数据类型

变量是存储数据的容器。C# 是**强类型语言**，每个变量都有明确的类型。

### 基本数据类型

| 类型 | 大小 | 范围/说明 | 示例 |
|------|------|----------|------|
| `int` | 4 字节 | -2,147,483,648 ~ 2,147,483,647 | `int hp = 100;` |
| `float` | 4 字节 | ±3.4e38，精度 7 位 | `float speed = 3.5f;` |
| `double` | 8 字节 | ±1.7e308，精度 15-17 位 | `double damage = 25.7;` |
| `decimal` | 16 字节 | 精确小数，适合货币 | `decimal price = 9.99m;` |
| `bool` | 1 字节 | `true` 或 `false` | `bool isAlive = true;` |
| `char` | 2 字节 | 单个 Unicode 字符 | `char grade = 'A';` |
| `string` | 动态 | 字符序列 | `string name = "Warrior";` |

### 整数家族

```csharp
byte    level = 255;          // 0 ~ 255
short   mana = -32768;        // -32,768 ~ 32,767
int     hp = 100;             // ±21 亿
long    experience = 999999L; // ±9.2e18

// 无符号版本（没有负数）
ushort  maxPlayers = 65535;
uint    gold = 4000000000;
ulong   totalDamage = 18000000000000000000UL;
```

### var 关键字

`var` 让编译器**自动推断**类型，编译后仍是强类型：

```csharp
var playerName = "Zhang";    // 推断为 string
var playerLevel = 10;        // 推断为 int
var isReady = true;          // 推断为 bool
```

> **何时用 var？** 当类型显而易见时（如右侧有 `new` 或字面量）。复杂类型建议显式声明。

---

## 2. 值类型 vs 引用类型

这是 C# 最重要的概念之一，直接影响游戏开发中的数据管理。

### 值类型（Value Types）

存储**实际数据**，赋值时**复制整个值**：

```csharp
int a = 10;
int b = a;     // b 是 a 的副本
b = 20;        // a 仍然是 10

struct Point { public int X, Y; }
Point p1 = new Point { X = 1, Y = 2 };
Point p2 = p1;  // p2 是 p1 的副本
p2.X = 99;      // p1.X 仍然是 1
```

**值类型包括**：`int`, `float`, `double`, `bool`, `char`, `struct`, `enum`

### 引用类型（Reference Types）

存储**数据的地址（引用）**，赋值时**复制地址**：

```csharp
int[] arr1 = { 1, 2, 3 };
int[] arr2 = arr1;    // arr2 指向同一个数组
arr2[0] = 99;         // arr1[0] 也变成 99！

string s1 = "Hello";
string s2 = s1;       // string 是不可变的，所以 s2 = s1 不会互相影响
s2 = "World";         // s1 仍然是 "Hello"
```

**引用类型包括**：`string`, `class`, `array`, `delegate`, `interface`

### 游戏开发中的意义

```csharp
// 角色属性用 struct（值类型）—— 每个角色独立
struct CharacterStats
{
    public int HP;
    public int Attack;
    public int Defense;
}

// 背包用 class（引用类型）—— 共享数据
class Inventory
{
    public List<string> Items = new List<string>();
}
```

---

## 3. 变量声明与初始化

### 基本语法

```csharp
// 声明 + 初始化
int hp = 100;
string name = "Hero";

// 先声明，后初始化
int mp;
mp = 50;

// 多变量声明（同类型）
int x = 0, y = 0, z = 0;

// 常量声明
const int MaxHP = 1000;
```

### 命名规范

```csharp
// ✅ 推荐
int playerHP;           // camelCase（局部变量、字段）
string PlayerName;      // PascalCase（属性、方法）
const int MAX_LEVEL = 99;  // UPPER_SNAKE（常量）

// ❌ 避免
int a;                  // 太短，含义不明
int player_hp;          // C# 不推荐下划线命名
int PlayerHP;           // 局部变量用 PascalCase 不规范
```

---

## 4. 常量（const / readonly）

### const — 编译时常量

```csharp
const double Pi = 3.14159265358979;
const string GameTitle = "Dragon Quest";
const int MaxPlayers = 4;

// const 必须在声明时赋值，之后不可修改
// const 只能用于基本类型（int, double, string, bool 等）
```

### readonly — 运行时常量

```csharp
class GameConfig
{
    public readonly string Version;

    public GameConfig(string version)
    {
        Version = version;  // 只能在构造函数中赋值
    }

    // public void ChangeVersion()
    // {
    //     Version = "2.0";  // ❌ 编译错误！readonly 只读
    // }
}
```

### 何时用哪个？

| 特性 | `const` | `readonly` |
|------|---------|-----------|
| 赋值时机 | 声明时 | 声明时 或 构造函数 |
| 存储位置 | 编译内联 | 运行时堆 |
| 适用类型 | 基本类型 + string | 任意类型 |
| 性能 | 略快（内联） | 正常 |

```csharp
// 游戏中常用
const int BaseHP = 100;           // 不会变的基础值
readonly List<string> SaveSlots;  // 构造时确定，之后只读
```

---

## 5. 运算符

### 算术运算符

```csharp
int a = 10, b = 3;

int sum     = a + b;    // 13
int diff    = a - b;    // 7
int product = a * b;    // 30
int quotient = a / b;   // 3（整数除法，截断小数）
int remain   = a % b;   // 1（取余）

// 浮点除法
double result = (double)a / b;  // 3.3333...

// 自增自减
int level = 1;
level++;     // level = 2
level--;     // level = 1
level += 5;  // level = 6（等价于 level = level + 5）
```

### 关系运算符

```csharp
bool isGreater = 10 > 5;      // true
bool isLess    = 3 < 7;       // true
bool isEqual   = 5 == 5;      // true
bool notEqual  = 5 != 3;      // true
bool isGreaterOrEqual = 10 >= 10; // true
bool isLessOrEqual    = 3 <= 5;   // true
```

### 逻辑运算符

```csharp
bool hasKey = true;
bool hasWeapon = false;

bool canFight = hasKey && hasWeapon;  // AND: false
bool canEnter = hasKey || hasWeapon;  // OR: true
bool is unarmed = !hasWeapon;         // NOT: true
```

### 条件运算符（三元）

```csharp
int hp = 30;
string status = hp > 0 ? "Alive" : "Dead";

// 等价于
string status2;
if (hp > 0)
    status2 = "Alive";
else
    status2 = "Dead";
```

### 运算符优先级（从高到低）

```
() [] .              // 括号、索引、成员访问
++ -- !              // 一元运算符
* / %                // 乘除取余
+ -                  // 加减
< <= > >=            // 关系比较
== !=                // 相等比较
&&                   // 逻辑 AND
||                   // 逻辑 OR
?:                   // 三元条件
= += -= *= /= %=    // 赋值
```

---

## 6. 控制流

### if / else if / else

```csharp
int hp = 75;

if (hp <= 0)
{
    Console.WriteLine("角色死亡！");
}
else if (hp < 30)
{
    Console.WriteLine("危险！HP 低于 30");
}
else if (hp < 60)
{
    Console.WriteLine("HP 中等，注意恢复");
}
else
{
    Console.WriteLine("状态良好");
}
```

### switch

```csharp
int raceChoice = 2;

switch (raceChoice)
{
    case 1:
        Console.WriteLine("人类：均衡属性");
        break;
    case 2:
        Console.WriteLine("精灵：高敏捷");
        break;
    case 3:
        Console.WriteLine("矮人：高防御");
        break;
    default:
        Console.WriteLine("未知种族");
        break;
}
```

### switch 表达式（C# 8.0+）

```csharp
string raceName = raceChoice switch
{
    1 => "人类",
    2 => "精灵",
    3 => "矮人",
    _ => "未知"  // _ 是 default
};

// 模式匹配
string DescribeHP(int hp) => hp switch
{
    <= 0  => "💀 死亡",
    < 30  => "🔴 危险",
    < 60  => "🟡 中等",
    _     => "🟢 良好"
};
```

### 三元运算符（简化版 if-else）

```csharp
int hp = 30;
string potionAction = hp < 50 ? "使用药水" : "继续前进";

// 嵌套三元（可读性差，慎用）
string grade = score >= 90 ? "A" : score >= 80 ? "B" : "C";
```

---

## 7. 循环

### for 循环

```csharp
// 基本 for
for (int i = 0; i < 10; i++)
{
    Console.WriteLine($"回合 {i + 1}");
}

// 遍历数组
int[] scores = { 85, 92, 78, 96, 88 };
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine($"玩家 {i + 1}: {scores[i]} 分");
}

// 倒序遍历
for (int i = scores.Length - 1; i >= 0; i--)
{
    Console.WriteLine($"倒序: {scores[i]}");
}
```

### while 循环

```csharp
int hp = 100;
int turn = 0;

while (hp > 0)
{
    turn++;
    int damage = new Random().Next(10, 30);
    hp -= damage;
    Console.WriteLine($"回合 {turn}: 受到 {damage} 伤害，剩余 HP: {hp}");
}
Console.WriteLine($"角色在第 {turn} 回合阵亡");
```

### do-while 循环

```csharp
int choice;
do
{
    Console.WriteLine("请选择种族：");
    Console.WriteLine("1. 人类  2. 精灵  3. 矮人");
    Console.Write("输入选项 (1-3): ");
    choice = int.Parse(Console.ReadLine() ?? "0");

    if (choice < 1 || choice > 3)
        Console.WriteLine("无效选择，请重试！");

} while (choice < 1 || choice > 3);
```

### foreach 循环

```csharp
// 遍历集合
string[] inventory = { "铁剑", "皮甲", "治疗药水", "火把" };

foreach (string item in inventory)
{
    Console.WriteLine($"背包物品: {item}");
}

// 遍历带索引（使用 LINQ）
foreach (var (item, index) in inventory.Select((v, i) => (v, i)))
{
    Console.WriteLine($"  {index + 1}. {item}");
}
```

### break 和 continue

```csharp
// break: 跳出循环
for (int i = 0; i < 100; i++)
{
    if (i == 5) break;  // 遇到 5 就停止
    Console.WriteLine(i);  // 输出 0-4
}

// continue: 跳过本次迭代
for (int i = 0; i < 10; i++)
{
    if (i % 2 == 0) continue;  // 跳过偶数
    Console.WriteLine(i);  // 输出 1, 3, 5, 7, 9
}
```

---

## 8. 方法

方法是代码复用的基本单位。

### 方法声明

```csharp
// 无参数，无返回值
void ShowTitle()
{
    Console.WriteLine("=== RPG 角色生成器 ===");
}

// 有参数，有返回值
int CalculateDamage(int attack, int defense)
{
    int damage = attack - defense;
    return Math.Max(damage, 0);  // 最小伤害为 0
}

// 调用
ShowTitle();
int dmg = CalculateDamage(50, 30);  // dmg = 20
```

### 默认参数和命名参数

```csharp
// 默认参数
void PrintCharacter(string name, int level = 1, string race = "人类")
{
    Console.WriteLine($"{name} - Lv.{level} {race}");
}

// 调用
PrintCharacter("Hero");                    // Hero - Lv.1 人类
PrintCharacter("Mage", 5);                // Mage - Lv.5 人类
PrintCharacter("Dwarf", 3, "矮人");       // Dwarf - Lv.3 矮人

// 命名参数（可跳过中间参数）
PrintCharacter(name: "Elf", race: "精灵");  // Elf - Lv.1 精灵
```

### ref / out / in 参数

```csharp
// ref: 传入并修改（必须先初始化）
void ApplyDamage(ref int hp, int damage)
{
    hp -= damage;
}

int currentHP = 100;
ApplyDamage(ref currentHP, 30);  // currentHP = 70

// out: 只传出（方法内必须赋值）
void GetStats(out int hp, out int mp)
{
    hp = 100;
    mp = 50;
}

GetStats(out int playerHP, out int playerMP);

// in: 只读传入（大结构体性能优化）
void PrintStats(in CharacterStats stats)
{
    Console.WriteLine($"HP: {stats.HP}");  // 不能修改 stats
}
```

### params 参数

```csharp
// 接受可变数量的参数
int Sum(params int[] numbers)
{
    int total = 0;
    foreach (int n in numbers)
        total += n;
    return total;
}

int result = Sum(1, 2, 3, 4, 5);  // 15
int result2 = Sum(10, 20);        // 30
```

### 方法重载

```csharp
// 同名方法，不同参数列表
int Attack(int damage)
{
    Console.WriteLine($"物理攻击: {damage}");
    return damage;
}

int Attack(int damage, string element)
{
    Console.WriteLine($"元素攻击: {damage} ({element})");
    return damage + 10;  // 元素伤害加成
}

Attack(50);           // 物理攻击: 50
Attack(50, "火");     // 元素攻击: 50 (火)
```

### 局部函数（C# 7.0+）

```csharp
void ProcessTurn(int hp, int attackPower)
{
    // 局部函数：只在这个方法内可见
    bool IsAlive(int currentHP) => currentHP > 0;
    int ApplyCritical(int damage) => new Random().Next(100) < 20 ? damage * 2 : damage;

    if (IsAlive(hp))
    {
        int finalDamage = ApplyCritical(attackPower);
        Console.WriteLine($"造成 {finalDamage} 伤害");
    }
}
```

---

## 9. 字符串操作

### 字符串插值（推荐）

```csharp
string name = "Warrior";
int level = 10;
int hp = 100;

// $"" 插值字符串
string info = $"{name} - Lv.{level} - HP:{hp}";
Console.WriteLine(info);  // Warrior - Lv.10 - HP:100

// 表达式插值
Console.WriteLine($"HP: {hp}/{hp * 2} ({(double)hp / (hp * 2) * 100:F1}%)");
// 输出: HP: 100/200 (50.0%)
```

### 字符串拼接

```csharp
// 方式1: + 拼接（不推荐，性能差）
string s1 = "Hello" + " " + "World";

// 方式2: string.Concat
string s2 = string.Concat("Hello", " ", "World");

// 方式3: string.Join（数组拼接）
string[] words = { "Hello", "World" };
string s3 = string.Join(" ", words);  // "Hello World"

// 方式4: StringBuilder（大量拼接时推荐）
var sb = new StringBuilder();
for (int i = 0; i < 1000; i++)
    sb.Append(i.ToString());
string result = sb.ToString();
```

### 常用字符串方法

```csharp
string name = "  Warrior  ";

name.Length;                // 11（包含空格）
name.Trim();                // "Warrior"（去除首尾空格）
name.TrimStart();           // "Warrior  "
name.ToLower();             // "  warrior  "
name.ToUpper();             // "  WARRIOR  "

string fullName = "Warrior-Mage";
fullName.Split('-');        // ["Warrior", "Mage"]
fullName.Replace("-", " "); // "Warrior Mage"
fullName.Contains("War");   // true
fullName.StartsWith("War"); // true
fullName.EndsWith("age");   // true
fullName.IndexOf("rior");   // 3

// 子字符串
fullName.Substring(0, 7);  // "Warrior"
fullName[..7];              // "Warrior"（范围语法）
fullName[8..];              // "Mage"

// 空值检查
string empty = "";
string? nullStr = null;
string.IsNullOrEmpty(empty);     // true
string.IsNullOrEmpty(nullStr);   // true
string.IsNullOrWhiteSpace("  "); // true
```

### 逐字字符串和转义

```csharp
// 普通字符串：需要转义
string path = "C:\\Users\\Player\\saves";

// 逐字字符串 @""：不需要转义反斜杠
string path2 = @"C:\Users\Player\saves";

// 多行字符串
string dialogue = @"
  勇者啊，你终于来了！
  王国的命运掌握在你手中。
  请选择你的道路...
";

// 转义字符
string newline = "Line1\nLine2";     // \n 换行
string tab = "Name\tValue";           // \t 制表符
string quote = "He said \"Hello\"";  // \" 双引号
```

---

## 10. 类型转换

### 隐式转换（自动）

```csharp
// 小范围 → 大范围（安全，自动）
int a = 100;
double b = a;      // int → double，自动

float f = 3.14f;
double d = f;      // float → double，自动
```

### 显式转换（强制）

```csharp
// 大范围 → 小范围（可能丢失数据）
double pi = 3.14159;
int truncated = (int)pi;    // 3（截断小数）

long bigNum = 9999999999L;
int smallNum = (int)bigNum; // 可能溢出！
```

### Parse / Convert / TryParse

```csharp
// Parse: 字符串 → 类型（失败会抛异常）
int hp = int.Parse("100");
double damage = double.Parse("25.5");

// Convert: 通用转换（null 返回 0）
int level = Convert.ToInt32("10");
int nullValue = Convert.ToInt32(null);  // 0

// TryParse: 安全转换（推荐）
string input = "abc";
if (int.TryParse(input, out int result))
{
    Console.WriteLine($"转换成功: {result}");
}
else
{
    Console.WriteLine("转换失败，输入不是有效数字");
}

// 实际应用：用户输入验证
Console.Write("请输入角色等级 (1-99): ");
string? levelInput = Console.ReadLine();

if (int.TryParse(levelInput, out int charLevel) && charLevel >= 1 && charLevel <= 99)
{
    Console.WriteLine($"角色等级: {charLevel}");
}
else
{
    Console.WriteLine("无效输入，使用默认等级 1");
    charLevel = 1;
}
```

### 游戏中的类型转换

```csharp
// 从配置文件读取（通常是字符串）
string configHP = "150";
int maxHP = int.TryParse(configHP, out int parsed) ? parsed : 100;

// 计算时的精度控制
int attack = 50;
int defense = 30;
double rawDamage = (double)attack * 1.5 - defense;  // 45.0
int finalDamage = (int)Math.Round(rawDamage);       // 45
```

---

## 11. 可空类型

### 基本概念

```csharp
// 值类型默认不能为 null
int hp = null;  // ❌ 编译错误

// 可空值类型：加 ?
int? hp = null;  // ✅ 可以为 null
hp = 100;        // ✅ 也可以赋值

// 引用类型默认可以为 null
string? name = null;  // 显式标记可空
string title = "Hero"; // 非空
```

### 空值运算符

```csharp
int? hp = null;

// ?. 安全访问（如果为 null，短路返回 null）
int? length = hp?.ToString().Length;  // null（不会抛异常）

// ?? 空合并运算符（提供默认值）
int actualHP = hp ?? 100;  // hp 为 null 时使用 100

// ??= 空合并赋值（只有左侧为 null 时才赋值）
hp ??= 50;  // hp 为 null，现在 hp = 50
hp ??= 99;  // hp 不为 null，保持 50
```

### 游戏中的可空类型

```csharp
// 装备槽位可能为空
class EquipmentSlot
{
    public string? Weapon { get; set; }
    public string? Armor { get; set; }
    public string? Accessory { get; set; }
}

// 使用可空类型
var slot = new EquipmentSlot();
string weaponName = slot.Weapon ?? "无武器";
Console.WriteLine($"装备的武器: {weaponName}");

// 安全调用方法
int? weaponDamage = slot.Weapon?.Length * 10;  // null（没有武器）
int damage = weaponDamage ?? 5;  // 5（默认徒手伤害）
```

---

## 12. 实战：RPG 角色生成器

现在用本章学到的所有知识，构建一个完整的 RPG 角色生成器！

### 设计思路

```
1. 显示欢迎信息
2. 输入角色名称
3. 选择种族（人类/精灵/矮人/兽人）
4. 分配属性点（力量/敏捷/智力/体质）
5. 计算衍生属性（HP/MP/攻击力/防御力）
6. 输出角色卡
```

### Step 1: 基础框架

```csharp
using System;

class RPGCharacterGenerator
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔══════════════════════════════════╗");
        Console.WriteLine("║      RPG 角色生成器 v1.0        ║");
        Console.WriteLine("╚══════════════════════════════════╝");
        Console.WriteLine();

        // 步骤 1: 获取角色名称
        Console.Write("请输入角色名称: ");
        string? charName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(charName))
            charName = "无名英雄";
    }
}
```

### Step 2: 种族选择

```csharp
// 种族枚举
enum Race
{
    Human = 1,   // 人类：均衡
    Elf = 2,     // 精灵：高敏捷
    Dwarf = 3,   // 矮人：高体质
    Orc = 4      // 兽人：高力量
}

// 种族选择方法
static Race SelectRace()
{
    Console.WriteLine("\n请选择种族:");
    Console.WriteLine("  1. 人类 - 均衡属性 (+5 全属性)");
    Console.WriteLine("  2. 精灵 - 高敏捷 (+15 敏捷, -5 体质)");
    Console.WriteLine("  3. 矮人 - 高体质 (+15 体质, -5 敏捷)");
    Console.WriteLine("  4. 兽人 - 高力量 (+15 力量, -5 智力)");

    int choice;
    do
    {
        Console.Write("输入选项 (1-4): ");
    }
    while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4);

    return (Race)choice;
}
```

### Step 3: 属性分配

```csharp
// 属性结构体
struct Stats
{
    public int Strength;     // 力量
    public int Agility;      // 敏捷
    public int Intelligence; // 智力
    public int Constitution; // 体质
}

// 属性分配方法
static Stats AllocateStats()
{
    const int TotalPoints = 30;
    var stats = new Stats();

    Console.WriteLine($"\n分配属性点（共 {TotalPoints} 点）:");
    Console.WriteLine("每项属性范围: 1-15\n");

    stats.Strength = GetStatAllocation("力量", TotalPoints, 0);
    stats.Agility = GetStatAllocation("敏捷", TotalPoints, stats.Strength);
    stats.Intelligence = GetStatAllocation("智力", TotalPoints, stats.Strength + stats.Agility);
    stats.Constitution = TotalPoints - stats.Strength - stats.Agility - stats.Intelligence;

    Console.WriteLine($"体质自动分配: {stats.Constitution}");
    return stats;
}

static int GetStatAllocation(string statName, int totalPoints, int usedPoints)
{
    int remaining = totalPoints - usedPoints;
    int value;

    do
    {
        Console.Write($"  {statName} (剩余 {remaining} 点): ");
    }
    while (!int.TryParse(Console.ReadLine(), out value) || value < 1 || value > 15 || value > remaining);

    return value;
}
```

### Step 4: 应用种族加成

```csharp
static Stats ApplyRaceBonus(Stats baseStats, Race race)
{
    var stats = baseStats;

    switch (race)
    {
        case Race.Human:
            stats.Strength += 5;
            stats.Agility += 5;
            stats.Intelligence += 5;
            stats.Constitution += 5;
            break;
        case Race.Elf:
            stats.Agility += 15;
            stats.Constitution -= 5;
            break;
        case Race.Dwarf:
            stats.Constitution += 15;
            stats.Agility -= 5;
            break;
        case Race.Orc:
            stats.Strength += 15;
            stats.Intelligence -= 5;
            break;
    }

    // 确保属性不低于 1
    stats.Strength = Math.Max(stats.Strength, 1);
    stats.Agility = Math.Max(stats.Agility, 1);
    stats.Intelligence = Math.Max(stats.Intelligence, 1);
    stats.Constitution = Math.Max(stats.Constitution, 1);

    return stats;
}
```

### Step 5: 计算衍生属性

```csharp
struct DerivedStats
{
    public int MaxHP;
    public int MaxMP;
    public int Attack;
    public int Defense;
    public int Speed;
    public double CritRate;
}

static DerivedStats CalculateDerivedStats(Stats stats, Race race)
{
    var derived = new DerivedStats
    {
        MaxHP = stats.Constitution * 10 + stats.Strength * 2,
        MaxMP = stats.Intelligence * 8 + 20,
        Attack = stats.Strength * 2 + stats.Agility,
        Defense = stats.Constitution * 2 + stats.Strength,
        Speed = stats.Agility * 2 + stats.Intelligence,
        CritRate = Math.Min(stats.Agility * 0.5 + 5, 50)  // 最高 50%
    };

    return derived;
}
```

### Step 6: 输出角色卡

```csharp
static void PrintCharacterCard(string name, Race race, Stats stats, DerivedStats derived)
{
    string raceName = race switch
    {
        Race.Human => "人类",
        Race.Elf => "精灵",
        Race.Dwarf => "矮人",
        Race.Orc => "兽人",
        _ => "未知"
    };

    Console.WriteLine("\n╔══════════════════════════════════╗");
    Console.WriteLine("║           角 色 卡               ║");
    Console.WriteLine("╠══════════════════════════════════╣");
    Console.WriteLine($"║  姓名: {name,-26}║");
    Console.WriteLine($"║  种族: {raceName,-26}║");
    Console.WriteLine("╠══════════════════════════════════╣");
    Console.WriteLine("║  基础属性:                       ║");
    Console.WriteLine($"║    力量: {stats.Strength,-24}║");
    Console.WriteLine($"║    敏捷: {stats.Agility,-24}║");
    Console.WriteLine($"║    智力: {stats.Intelligence,-24}║");
    Console.WriteLine($"║    体质: {stats.Constitution,-24}║");
    Console.WriteLine("╠══════════════════════════════════╣");
    Console.WriteLine("║  衍生属性:                       ║");
    Console.WriteLine($"║    HP:    {derived.MaxHP,-23}║");
    Console.WriteLine($"║    MP:    {derived.MaxMP,-23}║");
    Console.WriteLine($"║    攻击:  {derived.Attack,-22}║");
    Console.WriteLine($"║    防御:  {derived.Defense,-22}║");
    Console.WriteLine($"║    速度:  {derived.Speed,-22}║");
    Console.WriteLine($"║    暴击:  {derived.CritRate:F1}%{"",-19}║");
    Console.WriteLine("╚══════════════════════════════════╝");
}
```

### 完整代码

完整代码见 [`examples/rpg-generator/Program.cs`](examples/rpg-generator/Program.cs)。

运行方式：

```bash
cd examples/rpg-generator
dotnet run
```

---

## 13. 常见错误

### ❌ 错误 1: 使用未赋值的变量

```csharp
int hp;
Console.WriteLine(hp);  // ❌ 使用了未赋值的局部变量
```

**修复**：声明时赋值或确保使用前赋值

```csharp
int hp = 100;  // ✅
```

### ❌ 错误 2: 整数除法丢失精度

```csharp
int result = 5 / 2;  // 结果是 2，不是 2.5
```

**修复**：转换为浮点数

```csharp
double result = 5.0 / 2;      // 2.5
double result2 = (double)5 / 2; // 2.5
```

### ❌ 错误 3: 字符串比较用 ==

```csharp
string a = new string("Hello");
string b = new string("Hello");
bool equal = a == b;  // ✅ C# 中 string 重载了 ==，可以正常比较
```

C# 的 `string` 比较是值比较，这是安全的。但在 Java 中需要用 `.equals()`。

### ❌ 错误 4: 忘记可空检查

```csharp
string? input = Console.ReadLine();
int length = input.Length;  // ⚠️ input 可能为 null
```

**修复**：使用空值运算符

```csharp
string? input = Console.ReadLine();
int length = input?.Length ?? 0;  // ✅ 安全
```

### ❌ 错误 5: 循环中的闭包陷阱

```csharp
for (int i = 0; i < 5; i++)
{
    // 在 C# 中，每次迭代 i 是独立的（不同于 JavaScript）
    Console.WriteLine(i);  // 正确输出 0-4
}
```

### ❌ 错误 6: 溢出不报错

```csharp
int max = int.MaxValue;  // 2147483647
int overflow = max + 1;  // 不报错，但变成 -2147483648
```

**修复**：使用 `checked` 关键字

```csharp
try
{
    int overflow = checked(max + 1);  // 抛出 OverflowException
}
catch (OverflowException e)
{
    Console.WriteLine("数值溢出！");
}
```

---

## 14. 练习题

### 练习 1: 基础变量

创建一个程序，声明以下变量并输出：
- 角色名称（string）
- 等级（int）
- 生命值（double）
- 是否存活（bool）

### 练习 2: 属性计算器

编写方法 `CalculateStat`：
- 参数：基础值（int），加成百分比（double）
- 返回：最终值（int）
- 公式：`基础值 * (1 + 加成百分比 / 100)`

### 练习 3: 装备比较器

编写程序比较两件装备：
```
输入装备 A 的攻击力: 50
输入装备 B 的攻击力: 65
输出: 装备 B 更强，差异: 15
```

### 练习 4: 经验值表

用循环输出等级 1-10 的经验值表：
```
等级 1: 0 / 100
等级 2: 100 / 250
等级 3: 250 / 500
...
```

### 练习 5: 简易战斗模拟器

创建一个战斗模拟：
1. 两个角色（各自有 HP 和攻击力）
2. 轮流攻击
3. 每回合随机伤害（±20%）
4. 输出战斗日志
5. 显示胜者

### 练习 6: 背包系统

创建一个背包系统：
1. 用字符串数组存储物品
2. 支持添加物品
3. 支持删除物品
4. 支持查看背包
5. 支持搜索物品

---

## 15. 知识检查清单

学完本章后，你应该能够回答以下问题：

### 变量与类型
- [ ] `int` 和 `double` 有什么区别？何时用哪个？
- [ ] `var` 关键字的作用是什么？编译后还是强类型吗？
- [ ] 值类型和引用类型在赋值时有什么不同？

### 运算符
- [ ] `10 / 3` 的结果是什么？为什么？
- [ ] `&&` 和 `||` 的短路规则是什么？
- [ ] 三元运算符 `? :` 的语法是什么？

### 控制流
- [ ] `switch` 语句中 `break` 的作用？
- [ ] `switch` 表达式和 `switch` 语句有什么区别？
- [ ] `case` 标签可以匹配字符串吗？

### 循环
- [ ] `for` 和 `while` 何时选择哪个？
- [ ] `foreach` 可以修改集合元素吗？
- [ ] `break` 和 `continue` 有什么区别？

### 方法
- [ ] `ref` 和 `out` 参数有什么区别？
- [ ] `params` 关键字的作用？
- [ ] 什么是方法重载？如何区分？

### 字符串
- [ ] 字符串插值 `$""` 的语法？
- [ ] `StringBuilder` 何时使用？
- [ ] `string.IsNullOrEmpty()` 的作用？

### 类型转换
- [ ] 隐式转换和显式转换的区别？
- [ ] `Parse` 和 `TryParse` 有什么区别？推荐用哪个？
- [ ] `(int)3.7` 的结果是什么？为什么？

### 可空类型
- [ ] `int?` 和 `int` 有什么区别？
- [ ] `?.` 运算符的作用？
- [ ] `??` 运算符的作用？

---

## 下一步

恭喜完成第02章！你已经掌握了 C# 基础语法，这是游戏开发的基石。

**下一章预告**：[第03章 — 面向对象编程](../03-oop/) —— 学习类、对象、继承、多态，用 OOP 思想重构 RPG 角色系统。

---

> **学习建议**：本章内容较多，建议分两次学习。第一次学变量到循环，第二次学方法到可空类型，最后完成实战项目。
