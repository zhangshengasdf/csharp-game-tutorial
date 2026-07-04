# 第03章：面向对象编程（OOP）

> **目标**：掌握 C# 面向对象编程的核心概念——类、继承、多态、接口，并用它们构建一个完整的游戏角色系统。
>
> **实战项目**：设计玩家、敌人、NPC 的类层次结构，实现战斗模拟。
>
> **前置知识**：[第02章 - C# 语法基础](../02-basics/)

---

## TL;DR

```
类 = 数据（字段/属性）+ 行为（方法）
继承 = class Child : Parent  → 复用 + 扩展
多态 = virtual/override → 同一方法，不同表现
接口 = interface → 契约，不关心"是什么"，只关心"能做什么"
抽象类 = abstract → 不能实例化，强制子类实现
记录 = record → 不可变数据，自动生成 Equals/ToString
模式匹配 = is/switch → 类型判断 + 解构
```

---

## 目录

- [类与对象](#类与对象)
- [属性（Property）](#属性property)
- [构造函数](#构造函数)
- [this 关键字](#this-关键字)
- [访问修饰符](#访问修饰符)
- [继承](#继承)
- [多态](#多态)
- [抽象类与抽象方法](#抽象类与抽象方法)
- [接口](#接口)
- [密封类与密封方法](#密封类与密封方法)
- [static 静态成员](#static-静态成员)
- [记录类型（record）](#记录类型record)
- [模式匹配](#模式匹配)
- [实战：游戏角色系统](#实战游戏角色系统)
- [常见错误](#常见错误)
- [练习题](#练习题)
- [知识检查清单](#知识检查清单)

---

## 类与对象

**类（Class）** 是对象的蓝图，**对象（Object）** 是类的实例。

```csharp
// 定义类
public class Character
{
    // 字段（存储数据）
    public string Name;
    public int Health;

    // 方法（定义行为）
    public void TakeDamage(int damage)
    {
        Health -= damage;
        Console.WriteLine($"{Name} 受到 {damage} 点伤害，剩余 HP: {Health}");
    }
}

// 创建对象
Character hero = new Character();
hero.Name = "勇者";
hero.Health = 100;
hero.TakeDamage(20);  // 勇者 受到 20 点伤害，剩余 HP: 80
```

### 字段 vs 属性

| 特性 | 字段（Field） | 属性（Property） |
|------|--------------|-----------------|
| 语法 | `public int hp;` | `public int Hp { get; set; }` |
| 封装 | 直接访问 | 通过 get/set 访问器 |
| 验证 | 不支持 | 支持（在 set 中加逻辑） |
| 推荐 | 私有数据 | 公开接口 |

---

## 属性（Property）

属性是 C# 封装的核心，提供对字段的受控访问。

### 自动属性

```csharp
public class Character
{
    // 编译器自动生成私有字段
    public string Name { get; set; }
    public int Health { get; set; }
}
```

### 只读属性（init）

```csharp
public class Character
{
    // 只能在对象初始化时赋值，之后不可修改
    public string Name { get; init; }
    public int BaseAttack { get; init; }
}

var hero = new Character { Name = "勇者", BaseAttack = 10 };
// hero.Name = "修改";  // ❌ 编译错误：init 属性只能在初始化时赋值
```

### 计算属性

```csharp
public class Character
{
    public int CurrentHp { get; set; }
    public int MaxHp { get; set; }

    // 没有字段支撑，每次访问时计算
    public double HealthPercent => (double)CurrentHp / MaxHp * 100;
    public bool IsAlive => CurrentHp > 0;
}
```

### 带验证的属性

```csharp
public class Character
{
    private int _health;

    public int Health
    {
        get => _health;
        set
        {
            if (value < 0) value = 0;
            _health = value;
        }
    }
}
```

---

## 构造函数

构造函数在创建对象时自动调用，用于初始化。

### 默认构造函数

```csharp
public class Character
{
    public string Name;
    public int Health;

    // 无参构造
    public Character()
    {
        Name = "未命名";
        Health = 100;
    }
}
```

### 带参构造函数

```csharp
public class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Attack { get; set; }

    public Character(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        Attack = attack;
    }
}

// 使用
var hero = new Character("勇者", 100, 15);
```

### 构造函数链（this）

```csharp
public class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Attack { get; set; }

    // 基础构造
    public Character(string name)
        : this(name, health: 100, attack: 10)  // 调用下面的构造函数
    { }

    public Character(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        Attack = attack;
    }
}
```

### 静态构造函数

```csharp
public class Character
{
    public static int TotalCount;

    // 静态构造：类首次使用时执行一次
    static Character()
    {
        TotalCount = 0;
        Console.WriteLine("Character 类已初始化");
    }

    public Character()
    {
        TotalCount++;
    }
}
```

---

## this 关键字

`this` 指向当前实例。

```csharp
public class Character
{
    public string Name;

    // 1. 区分字段与参数
    public Character(string name)
    {
        this.Name = name;  // this.Name 是字段，name 是参数
    }

    // 2. 传递自身给其他方法
    public void Register()
    {
        GameManager.AddCharacter(this);  // 把自己传进去
    }

    // 3. 流式调用（返回 this）
    public Character WithHealth(int hp)
    {
        this.Health = hp;
        return this;  // 返回自身，支持链式调用
    }
}

// 链式调用
var hero = new Character("勇者")
    .WithHealth(100)
    .WithAttack(15);
```

---

## 访问修饰符

控制类成员的可见性。

| 修饰符 | 类内 | 子类 | 同程序集 | 其他程序集 |
|--------|------|------|---------|-----------|
| `public` | ✅ | ✅ | ✅ | ✅ |
| `private` | ✅ | ❌ | ❌ | ❌ |
| `protected` | ✅ | ✅ | ❌ | ❌ |
| `internal` | ✅ | ✅ | ✅ | ❌ |
| `protected internal` | ✅ | ✅ | ✅ | ✅（仅子类） |

```csharp
public class Character
{
    public string Name { get; set; }           // 任何地方都能访问
    private int _secretPower;                   // 只有本类能访问
    protected int BaseHealth { get; set; }      // 子类也能访问
    internal string Guild { get; set; }         // 同项目内可访问

    private void HiddenMethod() { }             // 私有方法
    protected virtual void OnDamaged() { }      // 子类可重写
}
```

---

## 继承

继承让子类复用父类的代码，并可以扩展或修改。

### 基本继承

```csharp
// 基类（父类）
public class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Attack { get; set; }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        Console.WriteLine($"{Name} 受到 {damage} 点伤害");
    }
}

// 派生类（子类）
public class Player : Character
{
    public int Experience { get; set; }
    public int Level { get; set; } = 1;

    public void GainExp(int exp)
    {
        Experience += exp;
        if (Experience >= Level * 100)
        {
            Level++;
            Health += 20;       // 升级加血
            Attack += 5;        // 升级加攻击
            Experience = 0;
            Console.WriteLine($"{Name} 升级到 Lv.{Level}!");
        }
    }
}

// 使用
var player = new Player { Name = "勇者", Health = 100, Attack = 15 };
player.TakeDamage(30);      // 继承自 Character
player.GainExp(100);        // Player 自己的方法
```

### 调用基类构造函数

```csharp
public class Enemy : Character
{
    public string MonsterType { get; set; }

    // 用 base() 调用父类构造函数
    public Enemy(string name, int health, int attack, string type)
        : base(name, health, attack)  // 调用 Character 的构造函数
    {
        MonsterType = type;
    }
}
```

### virtual / override

```csharp
public class Character
{
    public string Name { get; set; }
    public int Health { get; set; }

    // virtual = 允许子类重写
    public virtual void Attack()
    {
        Console.WriteLine($"{Name} 进行普通攻击");
    }

    public virtual void Die()
    {
        Console.WriteLine($"{Name} 倒下了");
    }
}

public class Player : Character
{
    // override = 重写父类方法
    public override void Attack()
    {
        Console.WriteLine($"{Name} 释放技能攻击！");
    }
}

public class Enemy : Character
{
    public override void Attack()
    {
        Console.WriteLine($"{Name} 发动怪物攻击！");
    }
}
```

### sealed（阻止进一步继承）

```csharp
// sealed 类：不能被继承
public sealed class Boss : Enemy
{
    public string Phase { get; set; }
}

// public class FinalBoss : Boss { }  // ❌ 编译错误：Boss 是 sealed
```

---

## 多态

**多态（Polymorphism）** = 同一接口，不同表现。运行时根据实际类型调用对应方法。

```csharp
public class Character
{
    public string Name { get; set; }

    public virtual void Speak()
    {
        Console.WriteLine("...");
    }
}

public class Player : Character
{
    public override void Speak()
    {
        Console.WriteLine("我要成为最强冒险者！");
    }
}

public class Enemy : Character
{
    public override void Speak()
    {
        Console.WriteLine("吼吼吼！");
    }
}

public class NPC : Character
{
    public override void Speak()
    {
        Console.WriteLine("欢迎来到小镇，冒险者。");
    }
}

// 多态的核心：用基类引用指向子类对象
Character[] characters = new Character[]
{
    new Player { Name = "勇者" },
    new Enemy { Name = "哥布林" },
    new NPC { Name = "村长" }
};

foreach (var c in characters)
{
    c.Speak();  // 运行时调用实际类型的 Speak()
}
// 输出：
// 我要成为最强冒险者！
// 吼吼吼！
// 欢迎来到小镇，冒险者。
```

**为什么多态重要？**

```
没有多态：你得写 if/else 判断类型
    if (c is Player) ((Player)c).Speak();
    else if (c is Enemy) ((Enemy)c).Speak();

有了多态：直接 c.Speak()，编译器帮你分发
```

---

## 抽象类与抽象方法

**抽象类** 不能实例化，只能被继承。**抽象方法** 强制子类实现。

```csharp
// 抽象类：不能 new Character()
public abstract class Character
{
    public string Name { get; set; }
    public int Health { get; set; }

    // 抽象方法：没有实现，子类必须重写
    public abstract void Attack();

    // 普通方法：有实现，子类可以选择重写
    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Health = 0;
            Die();
        }
    }

    // 虚方法：有默认实现，子类可重写
    public virtual void Die()
    {
        Console.WriteLine($"{Name} 倒下了");
    }
}

public class Player : Character
{
    public override void Attack()
    {
        Console.WriteLine($"{Name} 释放剑技！");
    }

    public override void Die()
    {
        Console.WriteLine($"{Name} 被击败了...游戏结束");
    }
}

// var c = new Character();  // ❌ 抽象类不能实例化
var p = new Player();         // ✅ 具体类可以
```

### 抽象类 vs 接口

| 特性 | 抽象类 | 接口 |
|------|--------|------|
| 实例化 | ❌ | ❌ |
| 字段 | ✅ | ❌ |
| 构造函数 | ✅ | ❌ |
| 实现方法 | ✅ | ✅（C# 8+ 默认实现） |
| 多继承 | ❌ 单继承 | ✅ 多接口 |
| 语义 | "是什么"（is-a） | "能做什么"（can-do） |

---

## 接口

接口定义契约——实现接口的类必须提供接口中所有成员的实现。

### 基本接口

```csharp
// 定义接口
public interface IInteractable
{
    void Interact(Character other);       // 方法
    string InteractionPrompt { get; }     // 属性
}

// 实现接口
public class NPC : Character, IInteractable
{
    public string Dialog { get; set; }
    public string InteractionPrompt => "按 E 对话";

    public void Interact(Character other)
    {
        Console.WriteLine($"{Name} 对 {other.Name} 说：{Dialog}");
    }
}

public class Treasure : IInteractable
{
    public string InteractionPrompt => "按 E 拾取";
    public int Gold { get; set; }

    public void Interact(Character other)
    {
        Console.WriteLine($"{other.Name} 获得 {Gold} 金币！");
    }
}
```

### 多接口实现

```csharp
public interface IDamageable
{
    void TakeDamage(int amount);
    bool IsDead { get; }
}

public interface IHealable
{
    void Heal(int amount);
}

public interface ICombatant : IDamageable, IHealable
{
    int AttackPower { get; }
    void Attack(IDamageable target);
}

// Player 同时实现多个接口
public class Player : Character, ICombatant, IInteractable
{
    public int AttackPower => Attack;
    public bool IsDead => Health <= 0;
    public string InteractionPrompt => "按 E 对话";

    public void TakeDamage(int amount)
    {
        Health -= amount;
        Console.WriteLine($"{Name} 受到 {amount} 伤害，HP: {Health}");
    }

    public void Heal(int amount)
    {
        Health += amount;
        Console.WriteLine($"{Name} 恢复 {amount} HP");
    }

    public void Attack(IDamageable target)
    {
        target.TakeDamage(AttackPower);
    }

    public void Interact(Character other)
    {
        Console.WriteLine($"{Name}: 你好，{other.Name}！");
    }
}
```

### 接口作为参数类型

```csharp
// 不关心具体类型，只关心"能做什么"
public static void Battle(ICombatant a, ICombatant b)
{
    while (!a.IsDead && !b.IsDead)
    {
        a.Attack(b);
        if (b.IsDead) break;
        b.Attack(a);
    }
}
```

### 默认接口方法（C# 8+）

```csharp
public interface ILoggable
{
    string Name { get; }

    // 默认实现：实现类可以不重写
    void Log()
    {
        Console.WriteLine($"[{DateTime.Now}] {Name}");
    }
}
```

---

## 密封类与密封方法

```csharp
// sealed class：不能被继承
public sealed class GameManager
{
    // 单例模式常用 sealed
}

// sealed override：阻止子类继续重写
public class Player : Character
{
    public sealed override void Die()
    {
        Console.WriteLine("玩家死亡，不可被子类重写");
    }
}

// public class AdvancedPlayer : Player
// {
//     public override void Die() { }  // ❌ Die 是 sealed
// }
```

---

## static 静态成员

```csharp
public class Character
{
    // 静态字段：所有实例共享
    public static int TotalCharacters = 0;

    // 实例字段：每个对象独立
    public string Name { get; set; }

    public Character(string name)
    {
        Name = name;
        TotalCharacters++;  // 每创建一个实例，计数+1
    }

    // 静态方法：通过类名调用，不能访问实例成员
    public static void PrintTotal()
    {
        Console.WriteLine($"角色总数: {TotalCharacters}");
        // Console.WriteLine(Name);  // ❌ 不能访问实例成员
    }
}

// 使用
var a = new Character("A");
var b = new Character("B");
Character.PrintTotal();  // 角色总数: 2
```

### 静态类

```csharp
// 静态类：不能实例化，只能包含静态成员
public static class MathHelper
{
    public static int Clamp(int value, int min, int max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    public static int RandomDamage(int baseDamage, int variance)
    {
        var rng = new Random();
        return baseDamage + rng.Next(-variance, variance + 1);
    }
}

// 使用
int hp = MathHelper.Clamp(150, 0, 100);  // 100
```

---

## 记录类型（record）

C# 9+ 引入的 **record** 是不可变数据类型，自动生成 `Equals`、`GetHashCode`、`ToString`。

```csharp
// 位置参数 record
public record Vector2(float X, float Y);
public record Item(string Name, int Price, string Rarity);

// 使用
var pos = new Vector2(10, 20);
var sword = new Item("铁剑", 100, "普通");

Console.WriteLine(sword);  // Item { Name = 铁剑, Price = 100, Rarity = 普通 }

// 不可变：用 with 表达式创建副本
var epicSword = sword with { Rarity = "史诗", Price = 500 };
Console.WriteLine(epicSword);  // Item { Name = 铁剑, Price = 500, Rarity = 史诗 }

// 值相等
var sword2 = new Item("铁剑", 100, "普通");
Console.WriteLine(sword == sword2);  // True（值相等）
```

### record vs class

| 特性 | class | record |
|------|------|--------|
| 相等性 | 引用相等（默认） | 值相等 |
| 不可变 | 需手动实现 | 天然支持（init） |
| with 表达式 | ❌ | ✅ |
| 继承 | ✅ | ✅ |
| 适用场景 | 需要可变状态 | 数据传输、值对象 |

### record struct（C# 10+）

```csharp
// 值类型的 record
public record struct Point(float X, float Y);
public readonly record struct ImmutablePoint(float X, float Y);
```

---

## 模式匹配

模式匹配让类型判断和条件分支更简洁。

### is 模式

```csharp
Character c = new Player { Name = "勇者" };

// 类型模式
if (c is Player p)
{
    Console.WriteLine($"{p.Name} 是玩家，等级 {p.Level}");
}

// 常量模式
if (c.Health is 0)
{
    Console.WriteLine("已死亡");
}

// 关系模式（C# 9+）
string rank = c.Health switch
{
    > 80 => "健康",
    > 30 => "受伤",
    > 0  => "濒死",
    _    => "死亡"
};
```

### switch 表达式

```csharp
// 传统 switch
string GetDamageType(int id)
{
    switch (id)
    {
        case 1: return "物理";
        case 2: return "魔法";
        case 3: return "真实";
        default: return "未知";
    }
}

// switch 表达式（更简洁）
string GetDamageType(int id) => id switch
{
    1 => "物理",
    2 => "魔法",
    3 => "真实",
    _ => "未知"
};

// 类型模式 + switch
string Describe(Character c) => c switch
{
    Player  => "玩家角色",
    Enemy   => "敌人",
    NPC     => "友好 NPC",
    _       => "未知类型"
};
```

### 属性模式

```csharp
string GetStatus(Character c) => c switch
{
    { Health: 0 }          => "已死亡",
    { Health: < 20 }       => "濒死",
    { IsPoisoned: true }   => "中毒中",
    _                      => "正常"
};
```

---

## 实战：游戏角色系统

现在把所有概念整合，构建一个完整的游戏角色系统。

### 设计思路

```
Character (abstract)
├── Player   — 玩家（经验、等级、技能）
├── Enemy    — 敌人（AI行为、怪物类型）
└── NPC      — NPC（对话、商店）

接口：
├── IInteractable   — 可交互（对话/拾取）
├── IDamageable     — 可受伤
└── ICombatant      — 可战斗（继承上面两个）
```

### 代码结构

```
examples/game-characters/
├── Character.cs        — 基类
├── Player.cs           — 玩家
├── Enemy.cs            — 敌人
├── NPC.cs              — NPC
├── Interfaces.cs       — 接口定义
├── Program.cs          — 战斗模拟主程序
└── GameCharacters.csproj
```

### 核心代码预览

**Character.cs — 基类**
```csharp
public abstract class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Attack { get; set; }
    public bool IsAlive => Health > 0;

    protected Character(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        MaxHealth = health;
        Attack = attack;
    }

    public abstract void AttackTarget(IDamageable target);

    public virtual void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
        Console.WriteLine($"  {Name} 受到 {amount} 伤害 → HP: {Health}/{MaxHealth}");
    }

    public virtual void Die()
    {
        Console.WriteLine($"  💀 {Name} 被击败了！");
    }
}
```

**Player.cs — 玩家**
```csharp
public class Player : Character, ICombatant
{
    public int Level { get; set; } = 1;
    public int Experience { get; set; }
    public List<string> Skills { get; set; } = new();

    public Player(string name, int health, int attack)
        : base(name, health, attack) { }

    public override void AttackTarget(IDamageable target)
    {
        var rng = new Random();
        bool crit = rng.Next(100) < 20;  // 20% 暴击
        int damage = crit ? Attack * 2 : Attack;
        if (crit) Console.WriteLine($"  ⚡ 暴击！");
        target.TakeDamage(damage);
    }

    public void GainExp(int exp)
    {
        Experience += exp;
        while (Experience >= Level * 50)
        {
            Experience -= Level * 50;
            Level++;
            MaxHealth += 15;
            Health = MaxHealth;
            Attack += 3;
            Console.WriteLine($"  🎉 {Name} 升级到 Lv.{Level}! HP:{MaxHealth} ATK:{Attack}");
        }
    }

    public void Heal(int amount)
    {
        Health = Math.Min(MaxHealth, Health + amount);
        Console.WriteLine($"  💚 {Name} 恢复 {amount} HP → {Health}/{MaxHealth}");
    }
}
```

**Enemy.cs — 敌人**
```csharp
public class Enemy : Character, IDamageable
{
    public string MonsterType { get; set; }
    public int ExpReward { get; set; }

    public Enemy(string name, int health, int attack, string type, int exp)
        : base(name, health, attack)
    {
        MonsterType = type;
        ExpReward = exp;
    }

    public override void AttackTarget(IDamageable target)
    {
        Console.WriteLine($"  👾 {Name}（{MonsterType}）发动攻击！");
        target.TakeDamage(Attack);
    }

    public override void Die()
    {
        Console.WriteLine($"  💀 {Name}（{MonsterType}）被击败！获得 {ExpReward} 经验");
    }
}
```

**Interfaces.cs — 接口**
```csharp
public interface IDamageable
{
    string Name { get; }
    bool IsAlive { get; }
    void TakeDamage(int amount);
}

public interface IHealable
{
    void Heal(int amount);
}

public interface ICombatant : IDamageable, IHealable
{
    int Attack { get; }
    void AttackTarget(IDamageable target);
}

public interface IInteractable
{
    string InteractionPrompt { get; }
    void Interact(Character other);
}
```

**NPC.cs — NPC**
```csharp
public class NPC : Character, IInteractable
{
    public string Dialog { get; set; }
    public string InteractionPrompt => $"按 E 与 {Name} 对话";

    public NPC(string name, string dialog)
        : base(name, health: 999, attack: 0)
    {
        Dialog = dialog;
    }

    public void Interact(Character other)
    {
        Console.WriteLine($"  💬 {Name}：{Dialog}");
    }

    public override void AttackTarget(IDamageable target)
    {
        Console.WriteLine($"  {Name} 不会攻击！");
    }
}
```

完整代码见 [examples/game-characters/](examples/game-characters/)。

---

## 常见错误

### ❌ 忘记 base() 调用

```csharp
public class Enemy : Character
{
    public string Type;

    // 错误：Character 没有无参构造函数
    // public Enemy(string type) { Type = type; }

    // 正确：调用 base()
    public Enemy(string name, int hp, int atk, string type)
        : base(name, hp, atk)
    {
        Type = type;
    }
}
```

### ❌ 用 new 隐藏而非 override

```csharp
public class Character
{
    public virtual void Speak() => Console.WriteLine("...");
}

public class Player : Character
{
    // ⚠️ 警告：用 new 隐藏了基类方法，不是多态！
    public new void Speak() => Console.WriteLine("你好");

    // ✅ 正确：用 override
    public override void Speak() => Console.WriteLine("你好");
}
```

### ❌ 接口引用忘记实现方法

```csharp
public interface IHealable
{
    void Heal(int amount);
}

public class Potion : IHealable  // ❌ 编译错误：未实现 Heal
{
    // 需要添加：
    // public void Heal(int amount) { ... }
}
```

### ❌ 在构造函数中调用虚方法

```csharp
public class Character
{
    public Character()
    {
        Initialize();  // ⚠️ 危险！子类还没构造完
    }

    public virtual void Initialize() { }
}

public class Player : Character
{
    private int _level;

    public Player() : base()  // base() 先执行
    {
        _level = 1;
    }

    public override void Initialize()
    {
        Console.WriteLine(_level.ToString());  // _level 还是 0！
    }
}
```

---

## 练习题

### 练习 1：扩展角色系统

给 `Player` 类添加：
- 魔法值（MP）属性
- `CastSpell(string spell, IDamageable target)` 方法（消耗 MP，造成额外伤害）
- MP 自然恢复（每回合恢复 5 点）

### 练习 2：实现 BOSS 类

创建 `Boss : Enemy`：
- 多阶段战斗（HP < 50% 时进入狂暴阶段，攻击力翻倍）
- 重写 `AttackTarget`，有概率释放范围攻击
- 掉落物品列表（用 `record` 定义 `Loot`）

### 练习 3：背包系统

用接口实现：
```csharp
public interface IInventory
{
    void AddItem(Item item);
    bool RemoveItem(string name);
    Item FindItem(string name);
}
```

让 `Player` 实现 `IInventory`，支持物品管理。

### 练习 4：回合制战斗

实现一个完整的回合制战斗系统：
- 玩家可以选择：攻击 / 技能 / 道具 / 逃跑
- 敌人使用简单 AI（随机攻击或使用技能）
- 战斗日志记录每回合的操作

### 练习 5：record 实践

用 `record` 定义：
- `DamageResult(int Amount, bool IsCritical, string Element)`
- `BattleLog(List<DamageResult> Log, string Winner)`

在战斗中记录数据，最后输出战斗报告。

---

## 知识检查清单

完成本章后，你应该能够：

- [ ] 定义类和创建对象
- [ ] 使用属性（自动属性、init、计算属性）
- [ ] 编写构造函数（含参数、链式调用、静态构造）
- [ ] 理解 `this` 关键字的三种用法
- [ ] 正确使用访问修饰符（public/private/protected/internal）
- [ ] 实现类的继承（`: base`、构造函数调用）
- [ ] 使用 `virtual`/`override` 实现多态
- [ ] 定义和实现抽象类与抽象方法
- [ ] 定义接口并实现多接口
- [ ] 理解 `sealed` 的用途
- [ ] 使用 `static` 成员和静态类
- [ ] 使用 `record` 定义不可变数据
- [ ] 用模式匹配（is/switch）处理不同类型
- [ ] 设计类层次结构（基类 + 接口组合）
- [ ] 避免常见 OOP 错误（new 隐藏、构造函数调用虚方法）

---

> **下一章**：[第04章 - 集合与 LINQ](../04-collections/) — 学习 List、Dictionary、LINQ 查询，管理游戏中的物品、敌人列表等数据。
