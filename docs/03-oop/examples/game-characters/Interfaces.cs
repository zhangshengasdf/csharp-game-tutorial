namespace GameCharacters;

/// <summary>
/// 可受伤接口
/// </summary>
public interface IDamageable
{
    string Name { get; }
    bool IsAlive { get; }
    void TakeDamage(int amount);
}

/// <summary>
/// 可治疗接口
/// </summary>
public interface IHealable
{
    void Heal(int amount);
}

/// <summary>
/// 可战斗接口（组合 IDamageable + IHealable）
/// </summary>
public interface ICombatant : IDamageable, IHealable
{
    int Attack { get; }
    void AttackTarget(IDamageable target);
}

/// <summary>
/// 可交互接口（NPC 对话、宝箱拾取等）
/// </summary>
public interface IInteractable
{
    string InteractionPrompt { get; }
    void Interact(Character other);
}
