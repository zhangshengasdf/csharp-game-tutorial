// ============================================================
// 第04章 示例：泛型背包系统 + LINQ + 事件驱动战斗
// ============================================================
// 运行：dotnet run
// ============================================================

using InventorySystem;

Console.WriteLine("═══════════════════════════════════════════");
Console.WriteLine("  第04章：C# 进阶特性 — 泛型背包 + 事件战斗");
Console.WriteLine("═══════════════════════════════════════════\n");

// ─── 1. 泛型背包系统 ───────────────────────────────
DemoGenerics();

// ─── 2. LINQ 查询道具 ──────────────────────────────
DemoLinq();

// ─── 3. 事件驱动战斗 ──────────────────────────────
DemoEventDrivenCombat();

// ─── 4. 委托与 Lambda ─────────────────────────────
DemoDelegatesAndLambdas();

// ─── 5. 扩展方法 ──────────────────────────────────
DemoExtensionMethods();

Console.WriteLine("\n[完成] 所有演示结束。");

// ================================================================
//  演示方法
// ================================================================

static void DemoGenerics()
{
    Console.WriteLine("─── 1. 泛型背包系统 ───\n");

    // 创建 Item 背包（容量 5）
    var backpack = new Inventory<Item>(maxCapacity: 5);

    backpack.Add(new Item("铁剑", 100, Rarity.Common));
    backpack.Add(new Item("治疗药水", 25, Rarity.Common));
    backpack.Add(new Item("暗影匕首", 350, Rarity.Rare));
    backpack.Add(new Item("龙鳞甲", 800, Rarity.Epic));
    backpack.Add(new Item("圣光之锤", 1500, Rarity.Legendary));

    // 满了，再添加会失败
    bool added = backpack.Add(new Item("木棍", 5, Rarity.Common));
    Console.WriteLine($"  添加木棍: {(added ? "成功" : "失败（背包已满）")}");

    Console.WriteLine($"\n  背包内容 ({backpack.Count}/{backpack.MaxCapacity}):");
    foreach (var item in backpack)
        Console.WriteLine($"    {item}");

    // 使用泛型约束：只接受 IValuable
    int totalValue = backpack.GetTotalValue();
    Console.WriteLine($"\n  物品总价值: {totalValue} 金币");

    // 查找
    var found = backpack.Find(item => item.Rarity == Rarity.Epic);
    Console.WriteLine($"  找到史诗物品: {found?.Name ?? "无"}");

    Console.WriteLine();
}

static void DemoLinq()
{
    Console.WriteLine("─── 2. LINQ 查询道具 ───\n");

    var items = new List<Item>
    {
        new("铁剑",       100,  Rarity.Common),
        new("治疗药水",    25,  Rarity.Common),
        new("魔力药水",    30,  Rarity.Common),
        new("暗影匕首",   350,  Rarity.Rare),
        new("精灵弓",     400,  Rarity.Rare),
        new("龙鳞甲",     800,  Rarity.Epic),
        new("火焰法杖",   750,  Rarity.Epic),
        new("圣光之锤",  1500,  Rarity.Legendary),
        new("传送卷轴",    50,  Rarity.Common),
        new("毒蛇戒指",   600,  Rarity.Rare),
    };

    // 查询语法：按稀有度分组
    Console.WriteLine("  【按稀有度分组】");
    var grouped = from item in items
                  orderby item.Price descending
                  group item by item.Rarity into g
                  orderby g.Key
                  select g;

    foreach (var group in grouped)
    {
        Console.WriteLine($"  [{group.Key}] ({group.Count()} 件):");
        foreach (var item in group)
            Console.WriteLine($"    {item.Name} - {item.Price} 金币");
    }

    // 方法语法：筛选价格 > 300 的物品，按价格排序
    Console.WriteLine("\n  【价格 > 300 的物品（方法语法）】");
    var expensive = items
        .Where(i => i.Price > 300)
        .OrderByDescending(i => i.Price)
        .Select(i => new { i.Name, i.Price, i.Rarity });

    foreach (var item in expensive)
        Console.WriteLine($"    {item.Name} | {item.Price} 金币 | {item.Rarity}");

    // 聚合
    Console.WriteLine($"\n  【统计】");
    Console.WriteLine($"    总物品数: {items.Count}");
    Console.WriteLine($"    平均价格: {items.Average(i => i.Price):F0} 金币");
    Console.WriteLine($"    最贵物品: {items.MaxBy(i => i.Price)?.Name}");
    Console.WriteLine($"    最便宜:   {items.MinBy(i => i.Price)?.Name}");

    // LINQ + 字典：按稀有度统计
    Console.WriteLine("\n  【稀有度统计】");
    var rarityStats = items
        .GroupBy(i => i.Rarity)
        .ToDictionary(g => g.Key, g => new { Count = g.Count(), Total = g.Sum(i => i.Price) });

    foreach (var (rarity, stat) in rarityStats)
        Console.WriteLine($"    {rarity}: {stat.Count} 件, 总价值 {stat.Total} 金币");

    Console.WriteLine();
}

static void DemoEventDrivenCombat()
{
    Console.WriteLine("─── 3. 事件驱动战斗 ───\n");

    // 创建战斗单位
    var hero = new CombatUnit("勇者", health: 120, attack: 25);
    var goblin = new CombatUnit("哥布林", health: 60, attack: 10);
    var dragon = new CombatUnit("黑龙", health: 200, attack: 40);

    // 用 Lambda 订阅事件
    hero.OnDamage += (sender, e) =>
        Console.WriteLine($"  🩸 {e.UnitName} 受到 {e.Damage} 伤害 → HP: {e.RemainingHp}");

    hero.OnDeath += (sender, e) =>
        Console.WriteLine($"  💀 {e.UnitName} 阵亡了！");

    hero.OnHeal += (sender, e) =>
        Console.WriteLine($"  💚 {e.UnitName} 恢复 {e.Amount} HP → HP: {e.RemainingHp}");

    goblin.OnDamage += (sender, e) =>
        Console.WriteLine($"  🩸 {e.UnitName} 受到 {e.Damage} 伤害 → HP: {e.RemainingHp}");

    goblin.OnDeath += (sender, e) =>
        Console.WriteLine($"  💀 {e.UnitName} 被消灭！");

    dragon.OnDamage += (sender, e) =>
        Console.WriteLine($"  🩸 {e.UnitName} 受到 {e.Damage} 伤害 → HP: {e.RemainingHp}");

    dragon.OnDeath += (sender, e) =>
        Console.WriteLine($"  💀 传说中的 {e.UnitName} 被击败了！");

    // 战斗日志订阅（独立的观察者）
    var battleLog = new BattleLog();
    hero.OnDamage += battleLog.RecordDamage;
    goblin.OnDamage += battleLog.RecordDamage;
    dragon.OnDamage += battleLog.RecordDamage;

    // ── 回合 1：勇者 vs 哥布林 ──
    Console.WriteLine("  === 战斗：勇者 vs 哥布林 ===");
    hero.Attack(goblin);
    goblin.Attack(hero);
    hero.Attack(goblin);
    hero.Heal(15);

    Console.WriteLine();

    // ── 回合 2：勇者 vs 黑龙 ──
    Console.WriteLine("  === 战斗：勇者 vs 黑龙 ===");
    hero.Attack(dragon);
    dragon.Attack(hero);
    hero.Attack(dragon);
    dragon.Attack(hero);
    hero.Heal(30);
    hero.Attack(dragon);
    hero.Attack(dragon);
    hero.Attack(dragon);
    hero.Attack(dragon);

    // 战斗报告
    Console.WriteLine($"\n  【战斗日志】共 {battleLog.EntryCount} 条记录");
    battleLog.PrintReport();

    Console.WriteLine();
}

static void DemoDelegatesAndLambdas()
{
    Console.WriteLine("─── 4. 委托与 Lambda ───\n");

    // Action：无返回值
    Action<string> announce = msg => Console.WriteLine($"  📢 {msg}");
    announce("欢迎来到地下城！");

    // Func：有返回值
    Func<int, int, int> calculateDamage = (atk, def) => Math.Max(1, atk - def);
    int dmg = calculateDamage(30, 12);
    Console.WriteLine($"  ⚔️  攻击力 30 vs 防御 12 → 伤害: {dmg}");

    // Predicate：返回 bool
    Predicate<Item> isRare = item => item.Rarity >= Rarity.Rare;
    var sword = new Item("暗影匕首", 350, Rarity.Rare);
    Console.WriteLine($"  {sword.Name} 是稀有物品? {isRare(sword)}");

    // 多播委托
    Action onBattleStart = () => Console.WriteLine("  ⚔️  战斗开始！");
    onBattleStart += () => Console.WriteLine("  🎵 战斗 BGM 播放");
    onBattleStart += () => Console.WriteLine("  📷 镜头聚焦");
    onBattleStart();

    // Lambda 捕获变量
    int bonusDamage = 10;
    Func<int, int> enhancedAttack = baseDmg => baseDmg + bonusDamage;
    Console.WriteLine($"\n  基础伤害 20 + 附加 {bonusDamage} = {enhancedAttack(20)}");
    bonusDamage = 20; // 修改被捕获的变量
    Console.WriteLine($"  基础伤害 20 + 附加 {bonusDamage} = {enhancedAttack(20)}");

    Console.WriteLine();
}

static void DemoExtensionMethods()
{
    Console.WriteLine("─── 5. 扩展方法 ───\n");

    var items = new List<Item>
    {
        new("铁剑",     100, Rarity.Common),
        new("暗影匕首",  350, Rarity.Rare),
        new("龙鳞甲",    800, Rarity.Epic),
        new("圣光之锤", 1500, Rarity.Legendary),
    };

    // 使用扩展方法
    var list = items.ToInventoryString();
    Console.WriteLine(list);

    // 扩展方法链式调用
    string summary = items
        .Where(i => i.Rarity >= Rarity.Rare)
        .ToList()
        .ToInventoryString();
    Console.WriteLine($"  稀有以上物品:\n{summary}");

    Console.WriteLine();
}
