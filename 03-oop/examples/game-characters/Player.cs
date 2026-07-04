namespace GameCharacters;

/// <summary>
/// 玩家角色
/// 拥有经验值、等级系统、技能和治疗能力
/// </summary>
public class Player : Character, ICombatant
{
    // ── 玩家特有属性 ──────────────────────────────────────
    public int Level { get; set; } = 1;
    public int Experience { get; set; }
    public int ExpToNextLevel => Level * 50;
    public List<string> Skills { get; set; } = new();

    // ── 构造函数 ──────────────────────────────────────────
    public Player(string name, int health, int attack)
        : base(name, health, attack)
    {
        Skills.Add("普通攻击");
    }

    // ── 战斗方法 ──────────────────────────────────────────
    public override void AttackTarget(IDamageable target)
    {
        var rng = new Random();
        bool crit = rng.Next(100) < 20;  // 20% 暴击率

        int damage = crit ? Attack * 2 : Attack;

        if (crit)
        {
            Console.WriteLine($"  ⚡ {Name} 暴击！");
        }

        Console.WriteLine($"  ⚔️  {Name} 发动攻击！");
        target.TakeDamage(damage);
    }

    // ── 治疗 ─────────────────────────────────────────────
    public void Heal(int amount)
    {
        Health = Math.Min(MaxHealth, Health + amount);
        Console.WriteLine($"  💚 {Name} 恢复 {amount} HP → {Health}/{MaxHealth}");
    }

    // ── 经验与升级 ────────────────────────────────────────
    public void GainExp(int exp)
    {
        Experience += exp;
        Console.WriteLine($"  ✨ {Name} 获得 {exp} 经验 (当前: {Experience}/{ExpToNextLevel})");

        while (Experience >= ExpToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        Experience -= ExpToNextLevel;
        Level++;
        MaxHealth += 15;
        Health = MaxHealth;  // 升级满血
        Attack += 3;

        Console.WriteLine($"  🎉 {Name} 升级到 Lv.{Level}!");
        Console.WriteLine($"     HP: {MaxHealth}  ATK: {Attack}");

        // 每 3 级学一个新技能
        if (Level % 3 == 0)
        {
            string newSkill = Level switch
            {
                3  => "旋风斩",
                6  => "烈焰剑",
                9  => "雷霆一击",
                12 => "终极奥义",
                _  => $" Lv.{Level} 技能"
            };
            Skills.Add(newSkill);
            Console.WriteLine($"  📖 学会新技能：{newSkill}");
        }
    }

    // ── 显示详细状态 ──────────────────────────────────────
    public void ShowDetail()
    {
        Console.WriteLine($"  ═══ {Name} (Lv.{Level}) ═══");
        Console.WriteLine($"  HP: {Health}/{MaxHealth}  ATK: {Attack}");
        Console.WriteLine($"  EXP: {Experience}/{ExpToNextLevel}");
        Console.WriteLine($"  技能: {string.Join(", ", Skills)}");
    }
}
