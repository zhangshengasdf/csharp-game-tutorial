namespace GameCharacters;

/// <summary>
/// 角色基类（抽象类）
/// 所有游戏角色的公共属性和行为
/// </summary>
public abstract class Character
{
    // ── 属性 ──────────────────────────────────────────────
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Attack { get; set; }
    public bool IsAlive => Health > 0;

    // ── 构造函数 ──────────────────────────────────────────
    protected Character(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        MaxHealth = health;
        Attack = attack;
    }

    // ── 抽象方法：子类必须实现 ────────────────────────────
    public abstract void AttackTarget(IDamageable target);

    // ── 虚方法：子类可重写 ────────────────────────────────
    public virtual void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
        Console.WriteLine($"  {Name} 受到 {amount} 伤害 → HP: {Health}/{MaxHealth}");
    }

    public virtual void Die()
    {
        Console.WriteLine($"  💀 {Name} 被击败了！");
    }

    // ── 通用方法 ──────────────────────────────────────────
    public void ShowStatus()
    {
        string bar = GenerateHealthBar();
        Console.WriteLine($"  [{Name}] HP: {Health}/{MaxHealth} {bar}  ATK: {Attack}");
    }

    private string GenerateHealthBar()
    {
        int barLength = 10;
        int filled = (int)((double)Health / MaxHealth * barLength);
        return "[" + new string('█', filled) + new string('░', barLength - filled) + "]";
    }
}
