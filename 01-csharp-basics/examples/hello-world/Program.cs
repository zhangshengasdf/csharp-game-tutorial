// ============================================================
// Hello World 示例
// 这是 C# 的第一个程序，演示基本输出功能
// 运行方式：dotnet run
// ============================================================

// 基本输出
Console.WriteLine("Hello, World!");
Console.WriteLine("这是我的第一个 C# 程序！");
Console.WriteLine(); // 空行

// 变量和字符串插值
string gameName = "2D 平台跳跃";
int version = 1;
Console.WriteLine($"游戏：{gameName} v{version}");
Console.WriteLine();

// 日期时间
DateTime now = DateTime.Now;
Console.WriteLine($"当前时间：{now:yyyy-MM-dd HH:mm:ss}");
Console.WriteLine();

// 简单计算 - 模拟游戏角色属性
int hp = 100;       // 生命值
int damage = 25;     // 伤害
int remaining = hp - damage;  // 剩余生命值
Console.WriteLine($"生命值：{hp} - {damage} = {remaining}");
Console.WriteLine();

// 更多输出方式
Console.Write("这行不会换行");
Console.Write("，继续输出在同一行");
Console.WriteLine(); // 手动换行
Console.WriteLine();

// 转义字符
Console.WriteLine("这是\t制表符");
Console.WriteLine("这是\n换行符");
Console.WriteLine("这是\"引号\"");
Console.WriteLine("这是\\反斜杠");
Console.WriteLine();

// 逐字字符串（@前缀）- 保留原始格式
Console.WriteLine(@"这是
多行
文本
不需要转义\");
Console.WriteLine();

// 格式化输出
double price = 99.99;
Console.WriteLine($"价格：{price:C2}");      // 货币格式
Console.WriteLine($"百分比：{0.856:P1}");     // 百分比格式
Console.WriteLine($"数字：{12345678:N0}");    // 千分位格式
Console.WriteLine();

// 等待用户按键
Console.WriteLine("按任意键退出...");
Console.ReadKey();
