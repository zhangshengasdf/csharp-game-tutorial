namespace InventorySystem;

// ─── 事件参数定义 ───────────────────────────────────

/// <summary>
/// 伤害事件参数
/// </summary>
public class DamageEventArgs : EventArgs
{
    public string UnitName { get; }
    public int Damage { get; }
    public int RemainingHp { get; }

    public DamageEventArgs(string unitName, int damage, int remainingHp)
    {
        UnitName = unitName;
        Damage = damage;
        RemainingHp = remainingHp;
    }
}

/// <summary>
/// 死亡事件参数
/// </summary>
public class DeathEventArgs : EventArgs
{
    public string UnitName { get; }
    public DeathEventArgs(string unitName) => UnitName = unitName;
}

/// <summary>
/// 治疗事件参数
/// </summary>
public class HealEventArgs : EventArgs
{
    public string UnitName { get; }
    public int Amount { get; }
    public int RemainingHp { get; }

    public HealEventArgs(string unitName, int amount, int remainingHp)
    {
        UnitName = unitName;
        Amount = amount;
        RemainingHp = remainingHp;
    }
}

// ─── 战斗单位（事件发布者）─────────────────────────

/// <summary>
/// 战斗单位 — 发布 OnDamage / OnDeath / OnHeal 事件
/// </summary>
public class CombatUnit
{
    public string Name { get; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public int Attack { get; }
    public bool IsAlive => Health > 0;

    // ── 事件声明（用 EventHandler<T> 模式）──
    public event EventHandler<DamageEventArgs>? OnDamage;
    public event EventHandler<DeathEventArgs>? OnDeath;
    public event EventHandler<HealEventArgs>? OnHeal;

    public CombatUnit(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        MaxHealth = health;
        Attack = attack;
    }

    /// <summary>
    /// 攻击目标，触发目标的 OnDamage 事件
    /// </summary>
    public void AttackTarget(CombatUnit target)
    {
        if (!IsAlive || !target.IsAlive) return;

        Console.WriteLine($"  ⚔️  {Name} 攻击 {target.Name}！");
        target.TakeDamage(Attack);
    }

    /// <summary>
    /// 受到伤害，触发 OnDamage 事件；死亡时触发 OnDeath 事件
    /// </summary>
    public void TakeDamage(int damage)
    {
        if (!IsAlive) return;

        Health = Math.Max(0, Health - damage);

        // 触发伤害事件
        OnDamage?.Invoke(this, new DamageEventArgs(Name, damage, Health));

        if (Health <= 0)
        {
            // 触发死亡事件
            OnDeath?.Invoke(this, new DeathEventArgs(Name));
        }
    }

    /// <summary>
    /// 治疗，触发 OnHeal 事件
    /// </summary>
    public void Heal(int amount)
    {
        if (!IsAlive) return;

        Health = Math.Min(MaxHealth, Health + amount);

        // 触发治疗事件
        OnHeal?.Invoke(this, new HealEventArgs(Name, amount, Health));
    }

    // 简化调用：hero.Attack(enemy)
    public void Attack(CombatUnit target) => AttackTarget(target);
}

// ─── 事件订阅者：战斗日志 ──────────────────────────

/// <summary>
/// 战斗日志 — 独立的观察者，订阅伤害事件记录历史
/// </summary>
public class BattleLog
{
    private readonly List<string> _entries = new();

    public int EntryCount => _entries.Count;

    /// <summary>
    /// 供事件订阅的方法（签名匹配 EventHandler<DamageEventArgs>）
    /// </summary>
    public void RecordDamage(object? sender, DamageEventArgs e)
    {
        string entry = $"{e.UnitName} 受到 {e.Damage} 伤害 (剩余 {e.RemainingHp} HP)";
        _entries.Add(entry);
    }

    public void PrintReport()
    {
        for (int i = 0; i < _entries.Count; i++)
            Console.WriteLine($"    [{i + 1}] {_entries[i]}");
    }
}
