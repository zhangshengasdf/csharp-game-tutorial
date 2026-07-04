namespace GameCharacters;

/// <summary>
/// 敌人角色
/// 拥有怪物类型、经验奖励和简单 AI 行为
/// </summary>
public class Enemy : Character, IDamageable
{
    // ── 敌人特有属性 ──────────────────────────────────────
    public string MonsterType { get; set; }
    public int ExpReward { get; set; }

    // ── 构造函数 ──────────────────────────────────────────
    public Enemy(string name, int health, int attack, string type, int exp)
        : base(name, health, attack)
    {
        MonsterType = type;
        ExpReward = exp;
    }

    // ── 战斗方法（简单 AI）────────────────────────────────
    public override void AttackTarget(IDamageable target)
    {
        var rng = new Random();
        int roll = rng.Next(100);

        if (roll < 15)
        {
            // 15% 概率强化攻击
            int heavyDamage = (int)(Attack * 1.5);
            Console.WriteLine($"  👾 {Name}（{MonsterType}）蓄力重击！");
            target.TakeDamage(heavyDamage);
        }
        else if (roll < 30 && Health < MaxHealth / 2)
        {
            // 低血量时 15% 概率回血
            int healAmount = MaxHealth / 5;
            Health = Math.Min(MaxHealth, Health + healAmount);
            Console.WriteLine($"  👾 {Name}（{MonsterType}）吞噬血肉，恢复 {healAmount} HP！");
        }
        else
        {
            // 普通攻击
            Console.WriteLine($"  👾 {Name}（{MonsterType}）发动攻击！");
            target.TakeDamage(Attack);
        }
    }

    // ── 死亡（掉落经验）───────────────────────────────────
    public override void Die()
    {
        Console.WriteLine($"  💀 {Name}（{MonsterType}）被击败！掉落 {ExpReward} 经验");
    }

    // ── 工厂方法：创建不同类型的敌人 ──────────────────────
    public static Enemy CreateGoblin() =>
        new("哥布林", health: 30, attack: 5, type: "人形", exp: 20);

    public static Enemy CreateSkeleton() =>
        new("骷髅兵", health: 45, attack: 8, type: "不死", exp: 35);

    public static Enemy CreateDragon() =>
        new("火龙", health: 120, attack: 18, type: "龙族", exp: 100);

    public static Enemy CreateSlime() =>
        new("史莱姆", health: 20, attack: 3, type: "魔物", exp: 10);
}
