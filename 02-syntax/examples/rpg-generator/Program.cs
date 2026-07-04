using System;

namespace RPGGenerator
{
    // 种族枚举
    enum Race
    {
        Human = 1,   // 人类：均衡
        Elf = 2,     // 精灵：高敏捷
        Dwarf = 3,   // 矮人：高体质
        Orc = 4      // 兽人：高力量
    }

    // 基础属性结构体
    struct Stats
    {
        public int Strength;     // 力量
        public int Agility;      // 敏捷
        public int Intelligence; // 智力
        public int Constitution; // 体质
    }

    // 衍生属性结构体
    struct DerivedStats
    {
        public int MaxHP;
        public int MaxMP;
        public int Attack;
        public int Defense;
        public int Speed;
        public double CritRate;
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 显示标题
            ShowTitle();

            // 步骤 1: 获取角色名称
            string charName = GetCharacterName();

            // 步骤 2: 选择种族
            Race race = SelectRace();

            // 步骤 3: 分配属性点
            Stats baseStats = AllocateStats();

            // 步骤 4: 应用种族加成
            Stats finalStats = ApplyRaceBonus(baseStats, race);

            // 步骤 5: 计算衍生属性
            DerivedStats derived = CalculateDerivedStats(finalStats, race);

            // 步骤 6: 输出角色卡
            PrintCharacterCard(charName, race, baseStats, finalStats, derived);

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        static void ShowTitle()
        {
            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║      RPG 角色生成器 v1.0        ║");
            Console.WriteLine("╚══════════════════════════════════╝");
            Console.WriteLine();
        }

        static string GetCharacterName()
        {
            Console.Write("请输入角色名称: ");
            string? name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("名称为空，使用默认名称: 无名英雄");
                return "无名英雄";
            }

            return name.Trim();
        }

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

        static Stats AllocateStats()
        {
            const int TotalPoints = 30;
            var stats = new Stats();

            Console.WriteLine($"\n分配属性点（共 {TotalPoints} 点）:");
            Console.WriteLine("每项属性范围: 1-15\n");

            // 分配力量
            stats.Strength = GetStatAllocation("力量", TotalPoints, 0);

            // 分配敏捷
            stats.Agility = GetStatAllocation("敏捷", TotalPoints, stats.Strength);

            // 分配智力
            int usedPoints = stats.Strength + stats.Agility;
            stats.Intelligence = GetStatAllocation("智力", TotalPoints, usedPoints);

            // 体质自动分配剩余点数
            stats.Constitution = TotalPoints - stats.Strength - stats.Agility - stats.Intelligence;

            if (stats.Constitution < 1)
            {
                Console.WriteLine("错误：属性点分配过多！重新分配...");
                return AllocateStats();
            }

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

                if (!int.TryParse(Console.ReadLine(), out value))
                {
                    Console.WriteLine("    请输入有效数字！");
                    continue;
                }

                if (value < 1 || value > 15)
                {
                    Console.WriteLine("    属性值必须在 1-15 之间！");
                    continue;
                }

                if (value > remaining)
                {
                    Console.WriteLine($"    剩余点数不足！最多可分配 {remaining} 点");
                    continue;
                }

                break;
            }
            while (true);

            return value;
        }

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

        static DerivedStats CalculateDerivedStats(Stats stats, Race race)
        {
            var derived = new DerivedStats
            {
                MaxHP = stats.Constitution * 10 + stats.Strength * 2,
                MaxMP = stats.Intelligence * 8 + 20,
                Attack = stats.Strength * 2 + stats.Agility,
                Defense = stats.Constitution * 2 + stats.Strength,
                Speed = stats.Agility * 2 + stats.Intelligence,
                CritRate = Math.Min(stats.Agility * 0.5 + 5, 50)
            };

            return derived;
        }

        static void PrintCharacterCard(string name, Race race, Stats baseStats, Stats finalStats, DerivedStats derived)
        {
            string raceName = race switch
            {
                Race.Human => "人类",
                Race.Elf => "精灵",
                Race.Dwarf => "矮人",
                Race.Orc => "兽人",
                _ => "未知"
            };

            string raceBonus = race switch
            {
                Race.Human => "+5 全属性",
                Race.Elf => "+15 敏捷, -5 体质",
                Race.Dwarf => "+15 体质, -5 敏捷",
                Race.Orc => "+15 力量, -5 智力",
                _ => ""
            };

            Console.WriteLine("\n╔══════════════════════════════════╗");
            Console.WriteLine("║           角 色 卡               ║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine($"║  姓名: {name,-26}║");
            Console.WriteLine($"║  种族: {raceName,-26}║");
            Console.WriteLine($"║  种族特性: {raceBonus,-22}║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine("║  基础属性 (种族加成后):          ║");
            Console.WriteLine($"║    力量: {finalStats.Strength,-24}║");
            Console.WriteLine($"║    敏捷: {finalStats.Agility,-24}║");
            Console.WriteLine($"║    智力: {finalStats.Intelligence,-24}║");
            Console.WriteLine($"║    体质: {finalStats.Constitution,-24}║");
            Console.WriteLine("╠══════════════════════════════════╣");
            Console.WriteLine("║  衍生属性:                       ║");
            Console.WriteLine($"║    HP:    {derived.MaxHP,-23}║");
            Console.WriteLine($"║    MP:    {derived.MaxMP,-23}║");
            Console.WriteLine($"║    攻击:  {derived.Attack,-22}║");
            Console.WriteLine($"║    防御:  {derived.Defense,-22}║");
            Console.WriteLine($"║    速度:  {derived.Speed,-22}║");
            Console.WriteLine($"║    暴击:  {derived.CritRate:F1}%{"",-19}║");
            Console.WriteLine("╚══════════════════════════════════╝");

            // 额外：显示属性分配历史
            Console.WriteLine("\n属性分配历史:");
            Console.WriteLine($"  原始分配: 力量={baseStats.Strength}, 敏捷={baseStats.Agility}, 智力={baseStats.Intelligence}, 体质={baseStats.Constitution}");
            Console.WriteLine($"  最终属性: 力量={finalStats.Strength}, 敏捷={finalStats.Agility}, 智力={finalStats.Intelligence}, 体质={finalStats.Constitution}");
        }
    }
}
