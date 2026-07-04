using System;

// ═══════════════════════════════════════════════════════════════
// OOP 概念演示
// 运行: dotnet run
// ═══════════════════════════════════════════════════════════════

Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║           🎓 C# OOP 概念演示 🎓                        ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 1. 类与对象
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 1. 类与对象 ═══");
Console.WriteLine();

var hero = new SimpleCharacter("勇者", 100, 15);
hero.ShowInfo();
hero.TakeDamage(30);
hero.ShowInfo();
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 2. 属性演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 2. 属性（Property）═══");
Console.WriteLine();

var item = new Item("铁剑", 100, "普通");
Console.WriteLine($"  物品: {item.Name}, 价格: {item.Price}, 稀有度: {item.Rarity}");
Console.WriteLine($"  显示名: {item.DisplayName}");
Console.WriteLine($"  是否昂贵: {item.IsExpensive}");

// init 属性
var config = new GameConfig { Difficulty = "困难", Volume = 80 };
Console.WriteLine($"  配置: 难度={config.Difficulty}, 音量={config.Volume}");
// config.Difficulty = "简单";  // ❌ init 属性不可修改
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 3. 构造函数演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 3. 构造函数 ═══");
Console.WriteLine();

var p1 = new Weapon("铁剑");
var p2 = new Weapon("火焰剑", 20);
var p3 = new Weapon("雷神锤", 35, "雷电");
Console.WriteLine($"  {p1}");
Console.WriteLine($"  {p2}");
Console.WriteLine($"  {p3}");
Console.WriteLine($"  武器总数: {Weapon.TotalWeapons}");
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 4. 继承演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 4. 继承 ═══");
Console.WriteLine();

var player = new GamePlayer("阿尔萨斯", 100, 15);
var enemy = new GameEnemy("哥布林", 30, 5, "人形");

player.TakeDamage(20);
enemy.TakeDamage(10);

Console.WriteLine($"  玩家: {player.Name}, HP: {player.Health}");
Console.WriteLine($"  敌人: {enemy.Name}, HP: {enemy.Health}, 类型: {enemy.MonsterType}");

// base() 构造函数调用
var boss = new Boss("火龙", 200, 25, "龙族", "第一阶段");
Console.WriteLine($"  BOSS: {boss.Name}, 阶段: {boss.Phase}");
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 5. 多态演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 5. 多态 ═══");
Console.WriteLine();

CharacterBase[] characters =
{
    new GamePlayer("勇者", 100, 15),
    new GameEnemy("骷髅", 50, 10, "不死"),
    new GameNPC("村长", "欢迎来到村庄！")
};

foreach (var c in characters)
{
    Console.Write($"  {c.Name}: ");
    c.Speak();  // 运行时调用实际类型的 Speak()
}
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 6. 抽象类演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 6. 抽象类 ═══");
Console.WriteLine();

// var shape = new Shape("图形");  // ❌ 抽象类不能实例化
var circle = new Circle(5);
var rect = new Rectangle(4, 6);

Console.WriteLine($"  圆形: 面积={circle.Area():F2}, 周长={circle.Perimeter():F2}");
Console.WriteLine($"  矩形: 面积={rect.Area():F2}, 周长={rect.Perimeter():F2}");
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 7. 接口演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 7. 接口 ═══");
Console.WriteLine();

IDrawable[] drawables =
{
    new GameCircle("红色圆形"),
    new GameSquare("蓝色方块")
};

foreach (var d in drawables)
{
    d.Draw();
}
Console.WriteLine();

// 多接口实现
var warrior = new GameWarrior("战士", 100, 20);
warrior.Attack(new DummyTarget());
warrior.Heal(30);
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 8. 记录类型演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 8. 记录类型（record）═══");
Console.WriteLine();

var pos = new Vector2(10, 20);
var pos2 = new Vector2(10, 20);
Console.WriteLine($"  pos = {pos}");
Console.WriteLine($"  pos == pos2: {pos == pos2}");  // 值相等

var sword = new WeaponItem("铁剑", 100, "普通");
var epicSword = sword with { Rarity = "史诗", Price = 500 };
Console.WriteLine($"  原始: {sword}");
Console.WriteLine($"  升级: {epicSword}");
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 9. 模式匹配演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 9. 模式匹配 ═══");
Console.WriteLine();

// is 模式
object obj = new GamePlayer("测试", 100, 10);
if (obj is GamePlayer gp)
{
    Console.WriteLine($"  is 模式: {gp.Name} 是玩家");
}

// switch 表达式
int hp = 75;
string status = hp switch
{
    > 80 => "健康",
    > 30 => "受伤",
    > 0  => "濒死",
    _    => "死亡"
};
Console.WriteLine($"  switch 表达式: HP={hp} → {status}");

// 类型模式 switch
CharacterBase testChar = new GameEnemy("测试怪", 50, 5, "魔物");
string desc = testChar switch
{
    GamePlayer  => "玩家角色",
    GameEnemy   => "敌人角色",
    GameNPC     => "NPC 角色",
    _           => "未知类型"
};
Console.WriteLine($"  类型模式: {testChar.Name} → {desc}");
Console.WriteLine();

// ─────────────────────────────────────────────────────────
// 10. static 演示
// ─────────────────────────────────────────────────────────
Console.WriteLine("═══ 10. static 静态成员 ═══");
Console.WriteLine();

Console.WriteLine($"  角色总数: {CharacterBase.TotalCharacters}");
var _ = new GamePlayer("A", 50, 5);
var __ = new GameEnemy("B", 30, 3, "魔物");
Console.WriteLine($"  创建后总数: {CharacterBase.TotalCharacters}");

// 静态类
int clamped = MathHelper.Clamp(150, 0, 100);
Console.WriteLine($"  MathHelper.Clamp(150, 0, 100) = {clamped}");
Console.WriteLine();

Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║                  🎉 演示结束！ 🎉                       ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝");


// ═══════════════════════════════════════════════════════════════
// 以下是演示用的类定义
// ═══════════════════════════════════════════════════════════════

// ── 1. 简单类 ────────────────────────────────────────────
public class SimpleCharacter
{
    public string Name;
    public int Health;
    public int Attack;

    public SimpleCharacter(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        Attack = attack;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        Console.WriteLine($"  {Name} 受到 {damage} 伤害，剩余 HP: {Health}");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"  [{Name}] HP: {Health}, ATK: {Attack}");
    }
}

// ── 2. 属性演示 ──────────────────────────────────────────
public class Item
{
    public string Name { get; set; }
    public int Price { get; set; }
    public string Rarity { get; set; }

    // 计算属性
    public string DisplayName => $"[{Rarity}] {Name}";
    public bool IsExpensive => Price > 500;

    public Item(string name, int price, string rarity)
    {
        Name = name;
        Price = price;
        Rarity = rarity;
    }
}

// init 属性
public class GameConfig
{
    public string Difficulty { get; init; } = "普通";
    public int Volume { get; init; } = 100;
}

// ── 3. 构造函数演示 ──────────────────────────────────────
public class Weapon
{
    public string Name { get; set; }
    public int Damage { get; set; }
    public string Element { get; set; }

    public static int TotalWeapons = 0;

    // 无参构造
    public Weapon() : this("未知武器") { }

    // 带参构造
    public Weapon(string name) : this(name, 10) { }

    public Weapon(string name, int damage) : this(name, damage, "无") { }

    // 完整构造
    public Weapon(string name, int damage, string element)
    {
        Name = name;
        Damage = damage;
        Element = element;
        TotalWeapons++;
    }

    public override string ToString() => $"{Name} (ATK:{Damage}, 元素:{Element})";
}

// ── 4. 继承演示 ──────────────────────────────────────────
public class CharacterBase
{
    public static int TotalCharacters = 0;

    public string Name { get; set; }
    public int Health { get; set; }
    public int Attack { get; set; }

    public CharacterBase(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        Attack = attack;
        TotalCharacters++;
    }

    public virtual void TakeDamage(int amount)
    {
        Health -= amount;
        Console.WriteLine($"  {Name} 受到 {amount} 伤害");
    }

    public virtual void Speak()
    {
        Console.WriteLine("...");
    }
}

public class GamePlayer : CharacterBase
{
    public int Level { get; set; } = 1;

    public GamePlayer(string name, int health, int attack)
        : base(name, health, attack) { }

    public override void Speak()
    {
        Console.WriteLine("我要成为最强冒险者！");
    }
}

public class GameEnemy : CharacterBase
{
    public string MonsterType { get; set; }

    public GameEnemy(string name, int health, int attack, string type)
        : base(name, health, attack)
    {
        MonsterType = type;
    }

    public override void Speak()
    {
        Console.WriteLine("吼吼吼！");
    }
}

public class GameNPC : CharacterBase
{
    public string Dialog { get; set; }

    public GameNPC(string name, string dialog)
        : base(name, health: 999, attack: 0)
    {
        Dialog = dialog;
    }

    public override void Speak()
    {
        Console.WriteLine(Dialog);
    }
}

public class Boss : GameEnemy
{
    public string Phase { get; set; }

    public Boss(string name, int health, int attack, string type, string phase)
        : base(name, health, attack, type)
    {
        Phase = phase;
    }
}

// ── 6. 抽象类演示 ────────────────────────────────────────
public abstract class Shape
{
    public string Name { get; set; }

    protected Shape(string name)
    {
        Name = name;
    }

    public abstract double Area();
    public abstract double Perimeter();
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius) : base("圆形")
    {
        Radius = radius;
    }

    public override double Area() => Math.PI * Radius * Radius;
    public override double Perimeter() => 2 * Math.PI * Radius;
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height) : base("矩形")
    {
        Width = width;
        Height = height;
    }

    public override double Area() => Width * Height;
    public override double Perimeter() => 2 * (Width + Height);
}

// ── 7. 接口演示 ──────────────────────────────────────────
public interface IDrawable
{
    string Name { get; }
    void Draw();
}

public interface IDamageable
{
    void TakeDamage(int amount);
    bool IsDead { get; }
}

public interface IHealable
{
    void Heal(int amount);
}

public class GameCircle : IDrawable
{
    public string Name { get; set; }

    public GameCircle(string name)
    {
        Name = name;
    }

    public void Draw()
    {
        Console.WriteLine($"  绘制圆形: {Name} ○");
    }
}

public class GameSquare : IDrawable
{
    public string Name { get; set; }

    public GameSquare(string name)
    {
        Name = name;
    }

    public void Draw()
    {
        Console.WriteLine($"  绘制方块: {Name} □");
    }
}

public class DummyTarget : IDamageable
{
    public string Name => "木桩";
    public bool IsDead => false;

    public void TakeDamage(int amount)
    {
        Console.WriteLine($"  木桩受到 {amount} 伤害（无效果）");
    }
}

public class GameWarrior : IDamageable, IHealable
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Attack { get; set; }
    public bool IsDead => Health <= 0;

    public GameWarrior(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        Attack = attack;
    }

    public void TakeDamage(int amount)
    {
        Health -= amount;
        Console.WriteLine($"  {Name} 受到 {amount} 伤害，HP: {Health}");
    }

    public void Attack(IDamageable target)
    {
        Console.WriteLine($"  {Name} 攻击 {target.Name}！");
        target.TakeDamage(Attack);
    }

    public void Heal(int amount)
    {
        Health += amount;
        Console.WriteLine($"  {Name} 恢复 {amount} HP，HP: {Health}");
    }
}

// ── 8. 记录类型演示 ──────────────────────────────────────
public record Vector2(float X, float Y);
public record WeaponItem(string Name, int Price, string Rarity);
