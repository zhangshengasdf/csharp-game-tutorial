using System;
using System.Text;

namespace SyntaxDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== C# 基础语法演示 ===\n");

            // 1. 变量与数据类型
            VariableDemo();

            // 2. 运算符
            OperatorDemo();

            // 3. 控制流
            ControlFlowDemo();

            // 4. 循环
            LoopDemo();

            // 5. 字符串操作
            StringDemo();

            // 6. 类型转换
            TypeConversionDemo();

            // 7. 可空类型
            NullableDemo();

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        static void VariableDemo()
        {
            Console.WriteLine("【1. 变量与数据类型】");

            // 基本数据类型
            int hp = 100;
            float speed = 3.5f;
            double damage = 25.7;
            decimal price = 9.99m;
            bool isAlive = true;
            char grade = 'A';
            string name = "Warrior";

            Console.WriteLine($"  int:    {hp}");
            Console.WriteLine($"  float:  {speed}");
            Console.WriteLine($"  double: {damage}");
            Console.WriteLine($"  decimal:{price}");
            Console.WriteLine($"  bool:   {isAlive}");
            Console.WriteLine($"  char:   {grade}");
            Console.WriteLine($"  string: {name}");

            // var 关键字
            var playerName = "Zhang";  // 推断为 string
            var playerLevel = 10;      // 推断为 int
            var isReady = true;        // 推断为 bool

            Console.WriteLine($"  var 推断: {playerName}, Lv.{playerLevel}, Ready={isReady}");

            // 值类型 vs 引用类型
            int a = 10;
            int b = a;     // b 是 a 的副本
            b = 20;        // a 仍然是 10
            Console.WriteLine($"\n  值类型示例: a={a}, b={b} (a 不受 b 影响)");

            int[] arr1 = { 1, 2, 3 };
            int[] arr2 = arr1;    // arr2 指向同一个数组
            arr2[0] = 99;         // arr1[0] 也变成 99
            Console.WriteLine($"  引用类型示例: arr1[0]={arr1[0]}, arr2[0]={arr2[0]} (共享数据)");

            Console.WriteLine();
        }

        static void OperatorDemo()
        {
            Console.WriteLine("【2. 运算符】");

            // 算术运算符
            int a = 10, b = 3;
            Console.WriteLine($"  算术: {a}+{b}={a + b}, {a}-{b}={a - b}, {a}*{b}={a * b}");
            Console.WriteLine($"  整数除法: {a}/{b}={a / b}, 取余: {a}%{b}={a % b}");
            Console.WriteLine($"  浮点除法: (double){a}/{b}={(double)a / b:F2}");

            // 关系运算符
            Console.WriteLine($"\n  关系: {a}>{b}={a > b}, {a}=={b}={a == b}, {a}!={b}={a != b}");

            // 逻辑运算符
            bool hasKey = true, hasWeapon = false;
            Console.WriteLine($"  逻辑: AND={hasKey && hasWeapon}, OR={hasKey || hasWeapon}, NOT={!hasWeapon}");

            // 三元运算符
            int hp = 30;
            string status = hp > 0 ? "存活" : "死亡";
            Console.WriteLine($"\n  三元: HP={hp}, 状态={status}");

            // 复合赋值
            int level = 1;
            level += 5;
            Console.WriteLine($"  复合赋值: level += 5 → {level}");

            Console.WriteLine();
        }

        static void ControlFlowDemo()
        {
            Console.WriteLine("【3. 控制流】");

            // if/else if/else
            int hp = 75;
            if (hp <= 0)
                Console.WriteLine("  if: 角色死亡！");
            else if (hp < 30)
                Console.WriteLine("  if: 危险！HP 低于 30");
            else if (hp < 60)
                Console.WriteLine("  if: HP 中等");
            else
                Console.WriteLine("  if: 状态良好");

            // switch
            int raceChoice = 2;
            switch (raceChoice)
            {
                case 1:
                    Console.WriteLine("  switch: 人类");
                    break;
                case 2:
                    Console.WriteLine("  switch: 精灵");
                    break;
                case 3:
                    Console.WriteLine("  switch: 矮人");
                    break;
                default:
                    Console.WriteLine("  switch: 未知种族");
                    break;
            }

            // switch 表达式 (C# 8.0+)
            string raceName = raceChoice switch
            {
                1 => "人类",
                2 => "精灵",
                3 => "矮人",
                _ => "未知"
            };
            Console.WriteLine($"  switch 表达式: {raceName}");

            // 模式匹配
            string hpStatus = hp switch
            {
                <= 0 => "💀 死亡",
                < 30 => "🔴 危险",
                < 60 => "🟡 中等",
                _ => "🟢 良好"
            };
            Console.WriteLine($"  模式匹配: HP={hp} → {hpStatus}");

            Console.WriteLine();
        }

        static void LoopDemo()
        {
            Console.WriteLine("【4. 循环】");

            // for 循环
            Console.Write("  for: ");
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();

            // while 循环
            Console.Write("  while: ");
            int count = 0;
            while (count < 5)
            {
                Console.Write($"{count} ");
                count++;
            }
            Console.WriteLine();

            // do-while 循环
            Console.Write("  do-while: ");
            int num = 0;
            do
            {
                Console.Write($"{num} ");
                num++;
            }
            while (num < 5);
            Console.WriteLine();

            // foreach 循环
            string[] items = { "铁剑", "皮甲", "药水" };
            Console.Write("  foreach: ");
            foreach (string item in items)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();

            // break 和 continue
            Console.Write("  break (遇到3停止): ");
            for (int i = 0; i < 10; i++)
            {
                if (i == 3) break;
                Console.Write($"{i} ");
            }
            Console.WriteLine();

            Console.Write("  continue (跳过偶数): ");
            for (int i = 0; i < 10; i++)
            {
                if (i % 2 == 0) continue;
                Console.Write($"{i} ");
            }
            Console.WriteLine();

            Console.WriteLine();
        }

        static void StringDemo()
        {
            Console.WriteLine("【5. 字符串操作】");

            string name = "Warrior";
            int level = 10;
            int hp = 100;

            // 字符串插值
            string info = $"{name} - Lv.{level} - HP:{hp}";
            Console.WriteLine($"  插值: {info}");

            // 字符串拼接
            string concat = "Hello" + " " + "World";
            Console.WriteLine($"  拼接: {concat}");

            // string.Join
            string[] words = { "Hello", "World" };
            string joined = string.Join(" ", words);
            Console.WriteLine($"  Join: {joined}");

            // StringBuilder
            var sb = new StringBuilder();
            for (int i = 0; i < 5; i++)
                sb.Append(i.ToString());
            Console.WriteLine($"  StringBuilder: {sb}");

            // 常用方法
            string text = "  Hello World  ";
            Console.WriteLine($"  Trim: '{text.Trim()}'");
            Console.WriteLine($"  ToLower: '{text.Trim().ToLower()}'");
            Console.WriteLine($"  Contains 'World': {text.Contains("World")}");
            Console.WriteLine($"  Replace: '{text.Trim().Replace("World", "C#")}'");
            Console.WriteLine($"  Split: [{string.Join(", ", "a-b-c".Split('-'))}]");

            // 逐字字符串
            string path = @"C:\Users\Player\saves";
            Console.WriteLine($"  逐字字符串: {path}");

            Console.WriteLine();
        }

        static void TypeConversionDemo()
        {
            Console.WriteLine("【6. 类型转换】");

            // 隐式转换
            int a = 100;
            double b = a;  // int → double
            Console.WriteLine($"  隐式转换: int {a} → double {b}");

            // 显式转换
            double pi = 3.14159;
            int truncated = (int)pi;  // 截断小数
            Console.WriteLine($"  显式转换: double {pi} → int {truncated}");

            // Parse
            int parsed = int.Parse("123");
            Console.WriteLine($"  Parse: \"123\" → {parsed}");

            // Convert
            int converted = Convert.ToInt32("456");
            Console.WriteLine($"  Convert: \"456\" → {converted}");

            // TryParse（推荐）
            string input = "abc";
            if (int.TryParse(input, out int result))
            {
                Console.WriteLine($"  TryParse: \"{input}\" → {result}");
            }
            else
            {
                Console.WriteLine($"  TryParse: \"{input}\" → 转换失败");
            }

            // 安全转换示例
            string? nullInput = null;
            int safeResult = int.TryParse(nullInput, out int parsed2) ? parsed2 : 0;
            Console.WriteLine($"  安全转换: null → {safeResult}");

            Console.WriteLine();
        }

        static void NullableDemo()
        {
            Console.WriteLine("【7. 可空类型】");

            // 可空值类型
            int? nullableHP = null;
            Console.WriteLine($"  int? 为 null: {nullableHP}");

            nullableHP = 100;
            Console.WriteLine($"  int? 赋值后: {nullableHP}");

            // ?. 安全访问
            string? name = null;
            int? length = name?.Length;
            Console.WriteLine($"  ?. 安全访问: null?.Length = {length}");

            // ?? 空合并运算符
            int? hp = null;
            int actualHP = hp ?? 100;
            Console.WriteLine($"  ?? 空合并: null ?? 100 = {actualHP}");

            // ??= 空合并赋值
            int? mp = null;
            mp ??= 50;
            Console.WriteLine($"  ??= 赋值: null ??= 50 → {mp}");
            mp ??= 99;
            Console.WriteLine($"  ??= 再赋值: 50 ??= 99 → {mp} (保持不变)");

            // 实际应用
            string? userInput = null;
            string safeName = userInput ?? "默认名称";
            Console.WriteLine($"  实际应用: null ?? \"默认名称\" = \"{safeName}\"");

            Console.WriteLine();
        }
    }
}
