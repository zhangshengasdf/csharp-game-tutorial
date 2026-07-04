using System;

namespace MethodExamples
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# 方法示例 ===\n");

            // 1. 基本方法
            BasicMethodDemo();

            // 2. 默认参数和命名参数
            DefaultParameterDemo();

            // 3. ref / out / in 参数
            RefOutInDemo();

            // 4. params 参数
            ParamsDemo();

            // 5. 方法重载
            OverloadDemo();

            // 6. 局部函数
            LocalFunctionDemo();

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        // ============================================================
        // 1. 基本方法
        // ============================================================
        static void BasicMethodDemo()
        {
            Console.WriteLine("【1. 基本方法】");

            // 无参数，无返回值
            ShowTitle();

            // 有参数，有返回值
            int damage = CalculateDamage(50, 30);
            Console.WriteLine($"  计算伤害: 攻击50 - 防御30 = {damage}");

            // 调用方法并使用返回值
            double critDamage = CalculateCritDamage(50, 1.5);
            Console.WriteLine($"  暴击伤害: 攻击50 * 1.5 = {critDamage:F1}");

            Console.WriteLine();
        }

        static void ShowTitle()
        {
            Console.WriteLine("  === RPG 游戏系统 ===");
        }

        static int CalculateDamage(int attack, int defense)
        {
            int damage = attack - defense;
            return Math.Max(damage, 0);  // 最小伤害为 0
        }

        static double CalculateCritDamage(double baseDamage, double critMultiplier)
        {
            return baseDamage * critMultiplier;
        }

        // ============================================================
        // 2. 默认参数和命名参数
        // ============================================================
        static void DefaultParameterDemo()
        {
            Console.WriteLine("【2. 默认参数和命名参数】");

            // 使用默认参数
            PrintCharacter("Hero");
            PrintCharacter("Mage", 5);
            PrintCharacter("Dwarf", 3, "矮人");

            // 命名参数（可跳过中间参数）
            Console.WriteLine("  命名参数:");
            PrintCharacter(name: "Elf", race: "精灵");

            Console.WriteLine();
        }

        static void PrintCharacter(string name, int level = 1, string race = "人类")
        {
            Console.WriteLine($"  {name} - Lv.{level} {race}");
        }

        // ============================================================
        // 3. ref / out / in 参数
        // ============================================================
        static void RefOutInDemo()
        {
            Console.WriteLine("【3. ref / out / in 参数】");

            // ref: 传入并修改（必须先初始化）
            int currentHP = 100;
            Console.WriteLine($"  ref 示例: 初始 HP = {currentHP}");
            ApplyDamage(ref currentHP, 30);
            Console.WriteLine($"  ref 示例: 受伤后 HP = {currentHP}");

            // out: 只传出（方法内必须赋值）
            GetPlayerStats(out int playerHP, out int playerMP);
            Console.WriteLine($"  out 示例: HP = {playerHP}, MP = {playerMP}");

            // in: 只读传入（大结构体性能优化）
            var stats = new PlayerStats { HP = 100, Attack = 50, Defense = 30 };
            PrintStats(in stats);

            Console.WriteLine();
        }

        static void ApplyDamage(ref int hp, int damage)
        {
            hp -= damage;
            if (hp < 0) hp = 0;
        }

        static void GetPlayerStats(out int hp, out int mp)
        {
            hp = 100;
            mp = 50;
        }

        struct PlayerStats
        {
            public int HP;
            public int Attack;
            public int Defense;
        }

        static void PrintStats(in PlayerStats stats)
        {
            Console.WriteLine($"  in 示例: HP={stats.HP}, Attack={stats.Attack}, Defense={stats.Defense}");
            // stats.HP = 999;  // ❌ 编译错误！in 参数只读
        }

        // ============================================================
        // 4. params 参数
        // ============================================================
        static void ParamsDemo()
        {
            Console.WriteLine("【4. params 参数】");

            // 接受可变数量的参数
            int sum1 = Sum(1, 2, 3, 4, 5);
            Console.WriteLine($"  Sum(1,2,3,4,5) = {sum1}");

            int sum2 = Sum(10, 20);
            Console.WriteLine($"  Sum(10,20) = {sum2}");

            // 传递数组
            int[] numbers = { 100, 200, 300 };
            int sum3 = Sum(numbers);
            Console.WriteLine($"  Sum(数组) = {sum3}");

            // 游戏中的应用：计算多个伤害值的总和
            int totalDamage = CalculateTotalDamage(10, 20, 15, 25, 30);
            Console.WriteLine($"  总伤害: {totalDamage}");

            Console.WriteLine();
        }

        static int Sum(params int[] numbers)
        {
            int total = 0;
            foreach (int n in numbers)
                total += n;
            return total;
        }

        static int CalculateTotalDamage(params int[] damages)
        {
            int total = 0;
            foreach (int damage in damages)
                total += damage;
            return total;
        }

        // ============================================================
        // 5. 方法重载
        // ============================================================
        static void OverloadDemo()
        {
            Console.WriteLine("【5. 方法重载】");

            // 同名方法，不同参数列表
            Attack(50);
            Attack(50, "火");
            Attack(50, "冰", 2);

            Console.WriteLine();
        }

        static int Attack(int damage)
        {
            Console.WriteLine($"  物理攻击: {damage} 伤害");
            return damage;
        }

        static int Attack(int damage, string element)
        {
            int bonus = 10;
            Console.WriteLine($"  元素攻击: {damage} + {bonus} ({element}) = {damage + bonus} 伤害");
            return damage + bonus;
        }

        static int Attack(int damage, string element, int combo)
        {
            int total = damage * combo + 10;
            Console.WriteLine($"  连击攻击: {damage} * {combo} + 10 = {total} 伤害 ({element})");
            return total;
        }

        // ============================================================
        // 6. 局部函数
        // ============================================================
        static void LocalFunctionDemo()
        {
            Console.WriteLine("【6. 局部函数】");

            int hp = 80;
            int attackPower = 45;

            // 局部函数：只在这个方法内可见
            bool IsAlive(int currentHP) => currentHP > 0;
            int ApplyCritical(int damage) => new Random().Next(100) < 20 ? damage * 2 : damage;
            string GetHPStatus(int currentHP) => currentHP switch
            {
                <= 0 => "死亡",
                < 30 => "危险",
                < 60 => "中等",
                _ => "良好"
            };

            // 使用局部函数
            if (IsAlive(hp))
            {
                int finalDamage = ApplyCritical(attackPower);
                string status = GetHPStatus(hp);
                Console.WriteLine($"  角色状态: {status}");
                Console.WriteLine($"  造成伤害: {finalDamage}");
            }

            Console.WriteLine();
        }
    }
}
