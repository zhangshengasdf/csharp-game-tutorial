// ============================================================
// 猜数字游戏
// 这是一个完整的控制台小游戏，演示：
// - 循环和条件语句
// - 用户输入处理
// - 随机数生成
// - 方法的使用
// 运行方式：dotnet run
// ============================================================

using System;

class GuessNumberGame
{
    // 游戏配置
    static readonly int MinNumber = 1;
    static readonly int MaxNumber = 100;
    static readonly int MaxGuesses = 7;
    
    static void Main(string[] args)
    {
        // 显示欢迎信息
        ShowWelcome();
        
        // 游戏主循环
        bool playAgain = true;
        int totalGames = 0;
        int totalWins = 0;
        
        while (playAgain)
        {
            bool won = PlayGame();
            totalGames++;
            
            if (won)
            {
                totalWins++;
            }
            
            // 显示统计
            Console.WriteLine();
            Console.WriteLine($"游戏统计：{totalWins}/{totalGames} 胜");
            Console.WriteLine();
            
            // 询问是否再玩
            Console.Write("再玩一次？(y/n): ");
            string? answer = Console.ReadLine();
            playAgain = answer?.ToLower() == "y";
            Console.WriteLine();
        }
        
        // 显示结束信息
        ShowGoodbye(totalGames, totalWins);
    }
    
    /// <summary>
    /// 显示欢迎信息
    /// </summary>
    static void ShowWelcome()
    {
        Console.WriteLine("╔═══════════════════════════════════════════╗");
        Console.WriteLine("║           猜 数 字 游 戏                 ║");
        Console.WriteLine("╚═══════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine($"规则：我想一个 {MinNumber}-{MaxNumber} 的数字");
        Console.WriteLine($"      你有 {MaxGuesses} 次机会猜中它");
        Console.WriteLine();
    }
    
    /// <summary>
    /// 显示结束信息
    /// </summary>
    static void ShowGoodbye(int totalGames, int totalWins)
    {
        Console.WriteLine("╔═══════════════════════════════════════════╗");
        Console.WriteLine("║              游 戏 结 束                 ║");
        Console.WriteLine("╚═══════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine($"总游戏次数：{totalGames}");
        Console.WriteLine($"胜利次数：{totalWins}");
        
        if (totalGames > 0)
        {
            double winRate = (double)totalWins / totalGames * 100;
            Console.WriteLine($"胜率：{winRate:F1}%");
        }
        
        Console.WriteLine();
        Console.WriteLine("感谢游玩，再见！");
    }
    
    /// <summary>
    /// 进行一局游戏
    /// </summary>
    /// <returns>是否胜利</returns>
    static bool PlayGame()
    {
        // 生成随机数
        Random random = new Random();
        int secretNumber = random.Next(MinNumber, MaxNumber + 1);
        int guessCount = 0;
        
        Console.WriteLine($"新游戏开始！我想了一个 {MinNumber}-{MaxNumber} 的数字");
        Console.WriteLine();
        
        // 猜测循环
        while (guessCount < MaxGuesses)
        {
            // 获取用户输入
            Console.Write($"第 {guessCount + 1}/{MaxGuesses} 次猜测：");
            string? input = Console.ReadLine();
            
            // 验证输入
            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("请输入有效数字！");
                continue;
            }
            
            if (guess < MinNumber || guess > MaxNumber)
            {
                Console.WriteLine($"请输入 {MinNumber}-{MaxNumber} 之间的数字！");
                continue;
            }
            
            guessCount++;
            
            // 判断猜测结果
            if (guess == secretNumber)
            {
                // 猜对了
                Console.WriteLine();
                Console.WriteLine($"恭喜！你用了 {guessCount} 次猜对了！");
                Console.WriteLine($"答案就是 {secretNumber}");
                
                // 显示评价
                string rating = GetRating(guessCount);
                Console.WriteLine($"评价：{rating}");
                
                return true;
            }
            else if (guess < secretNumber)
            {
                Console.WriteLine("太小了！");
                
                // 提示距离
                int distance = secretNumber - guess;
                if (distance <= 10)
                {
                    Console.WriteLine("很接近了！");
                }
            }
            else
            {
                Console.WriteLine("太大了！");
                
                // 提示距离
                int distance = guess - secretNumber;
                if (distance <= 10)
                {
                    Console.WriteLine("很接近了！");
                }
            }
            
            // 显示剩余机会
            int remaining = MaxGuesses - guessCount;
            if (remaining > 0)
            {
                Console.WriteLine($"还剩 {remaining} 次机会");
            }
            Console.WriteLine();
        }
        
        // 用完所有机会
        Console.WriteLine($"游戏结束！正确答案是 {secretNumber}");
        return false;
    }
    
    /// <summary>
    /// 根据猜测次数返回评价
    /// </summary>
    static string GetRating(int guesses)
    {
        if (guesses == 1)
            return "天才！一次就中！";
        if (guesses <= 3)
            return "太厉害了！";
        if (guesses <= 5)
            return "不错！";
        if (guesses <= 6)
            return "还行吧";
        return "险胜！";
    }
}
