using GameCharacters;

Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║       🎮 游戏角色系统 — OOP 实战演示 🎮         ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");
Console.WriteLine();

// ═══════════════════════════════════════════════════════
// 1. 创建角色
// ═══════════════════════════════════════════════════════
Console.WriteLine("─── 1. 创建角色 ───────────────────────────────────");
Console.WriteLine();

// 创建玩家
var player = new Player("阿尔萨斯", health: 100, attack: 12);
player.ShowDetail();
Console.WriteLine();

// 创建 NPC
var elder = NPC.CreateElder();
var healer = NPC.CreateHealer();
var merchant = NPC.CreateMerchant();

Console.WriteLine($"  NPC: {elder.Name}, {healer.Name}, {merchant.Name}");
Console.WriteLine();

// 创建敌人
var enemies = new List<Enemy>
{
    Enemy.CreateSlime(),
    Enemy.CreateGoblin(),
    Enemy.CreateSkeleton(),
    Enemy.CreateDragon()
};

Console.WriteLine("  敌人列表：");
foreach (var e in enemies)
{
    Console.WriteLine($"    - {e.Name}（{e.MonsterType}）HP:{e.Health} ATK:{e.Attack}");
}
Console.WriteLine();

// ═══════════════════════════════════════════════════════
// 2. NPC 交互（多态演示）
// ═══════════════════════════════════════════════════════
Console.WriteLine("─── 2. NPC 交互 ───────────────────────────────────");
Console.WriteLine();

// 用接口引用 → 多态
IInteractable[] npcs = { elder, healer, merchant };
foreach (var npc in npcs)
{
    Console.WriteLine($"  {npc.InteractionPrompt}");
    npc.Interact(player);
    Console.WriteLine();
}

// ═══════════════════════════════════════════════════════
// 3. 战斗模拟（回合制）
// ═══════════════════════════════════════════════════════
Console.WriteLine("─── 3. 战斗模拟 ───────────────────────────────────");
Console.WriteLine();

int battleCount = 0;

foreach (var enemy in enemies)
{
    battleCount++;
    Console.WriteLine($"  ╔══════════════════════════════════════════╗");
    Console.WriteLine($"  ║  战斗 {battleCount}: {player.Name} vs {enemy.Name}");
    Console.WriteLine($"  ╚══════════════════════════════════════════╝");
    Console.WriteLine();

    player.ShowStatus();
    enemy.ShowStatus();
    Console.WriteLine();

    int round = 0;
    while (player.IsAlive && enemy.IsAlive)
    {
        round++;
        Console.WriteLine($"  ── 回合 {round} ──");

        // 玩家攻击
        player.AttackTarget(enemy);

        if (!enemy.IsAlive)
        {
            enemy.Die();
            player.GainExp(enemy.ExpReward);
            break;
        }

        // 敌人攻击
        enemy.AttackTarget(player);

        if (!player.IsAlive)
        {
            player.Die();
            break;
        }

        Console.WriteLine();
    }

    // 战斗后治疗（模拟使用药水）
    if (player.IsAlive && player.Health < player.MaxHealth)
    {
        int healAmount = player.MaxHealth / 4;
        player.Heal(healAmount);
    }

    Console.WriteLine();
}

// ═══════════════════════════════════════════════════════
// 4. 最终状态
// ═══════════════════════════════════════════════════════
Console.WriteLine("─── 4. 最终状态 ───────────────────────────────────");
Console.WriteLine();

player.ShowDetail();

Console.WriteLine();
Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║              🏆 冒险结束！ 🏆                   ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");
