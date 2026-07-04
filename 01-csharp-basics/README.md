# 第01章：环境搭建 + Hello World

> **目标**：搭建 C# 开发环境，写出第一个程序，理解项目结构

[![C#](https://img.shields.io/badge/C%23-Basics-239120)]()
[![Time](https://img.shields.io/badge/Time-2%20hours-blue)]()

---

## TL;DR

本章你会学到：
- 安装 .NET SDK（C# 的运行环境）
- 选择并配置 IDE（代码编辑器）
- 使用 `dotnet` 命令行工具
- 写出第一个 "Hello World" 程序
- 理解 C# 项目的基本结构
- 完成一个"猜数字"小游戏

**核心命令**：
```bash
dotnet new console -n MyApp   # 创建新项目
dotnet run                     # 运行项目
dotnet build                   # 编译项目
```

---

## 1. 安装 .NET SDK

.NET SDK 是 C# 的开发工具包，包含编译器、运行时和命令行工具。

### Windows

```bash
# 方法1：使用 winget（推荐）
winget install Microsoft.DotNet.SDK.8

# 方法2：手动下载
# 访问 https://dotnet.microsoft.com/download
# 下载 .NET 8.0 SDK 并安装
```

### macOS

```bash
# 使用 Homebrew（推荐）
brew install dotnet-sdk

# 或者手动下载
# 访问 https://dotnet.microsoft.com/download
```

### Linux

```bash
# Ubuntu / Debian
sudo apt update
sudo apt install dotnet-sdk-8.0

# Fedora
sudo dnf install dotnet-sdk-8.0

# Arch Linux
sudo pacman -S dotnet-sdk
```

### 验证安装

```bash
dotnet --version
# 输出类似：8.0.100

dotnet --list-sdks
# 输出类似：8.0.100 [/usr/share/dotnet/sdk]
```

如果命令找不到，检查 PATH 环境变量。

---

## 2. 选择 IDE

IDE（集成开发环境）是写代码的工具，有语法高亮、自动补全、调试等功能。

### 选项对比

| IDE | 平台 | 价格 | 优点 | 缺点 |
|-----|------|------|------|------|
| **Visual Studio 2022** | Windows/Mac | 社区版免费 | 功能最全，Unity 集成好 | 体积大，只支持 Win/Mac |
| **VS Code** | 全平台 | 免费 | 轻量，插件丰富 | 需要配置插件 |
| **JetBrains Rider** | 全平台 | 收费（学生免费） | 重构能力强，智能提示好 | 收费 |

### 推荐配置

**Windows 用户**：Visual Studio 2022 Community
- 下载：https://visualstudio.microsoft.com/
- 安装时选择 ".NET 桌面开发" 工作负载

**VS Code 用户**（全平台）：
```bash
# 安装必要插件
code --install-extension ms-dotnettools.csharp
code --install-extension ms-dotnettools.csdevkit
```

**专业开发者**：JetBrains Rider
- 学生免费：https://www.jetbrains.com/student/

---

## 3. dotnet CLI 基础

`dotnet` 是命令行工具，用于创建、构建、运行项目。

### 常用命令

```bash
# 创建新项目
dotnet new console -n MyApp        # 创建控制台应用
dotnet new classlib -n MyLib       # 创建类库
dotnet new sln -n MySolution       # 创建解决方案

# 进入项目目录
cd MyApp

# 运行项目
dotnet run                         # 编译并运行

# 只编译
dotnet build                       # 编译项目
dotnet build -c Release            # Release 模式编译

# 清理
dotnet clean                       # 删除编译产物

# 添加包
dotnet add package Newtonsoft.Json # 添加 NuGet 包

# 发布
dotnet publish                     # 发布项目
dotnet publish -c Release -r win-x64  # 发布为 Windows 可执行文件
```

### 项目模板

```bash
# 查看所有可用模板
dotnet new list

# 常用模板
dotnet new console    # 控制台应用
dotnet new classlib   # 类库
dotnet new webapi     # Web API
dotnet new mvc        # ASP.NET MVC
dotnet new winforms   # Windows 窗体应用
```

---

## 4. 第一个程序：Hello World

### 创建项目

```bash
# 创建新项目
dotnet new console -n hello-world

# 进入项目目录
cd hello-world

# 查看项目结构
ls
```

### 项目结构

```
hello-world/
├── hello-world.csproj   # 项目文件（配置）
├── Program.cs           # 主程序文件
└── obj/                 # 编译中间文件（自动生成）
```

### 编辑代码

打开 `Program.cs`，你会看到：

```csharp
// 这是 C# 的顶级语句（.NET 6+ 新语法）
// 以前需要写完整的 Main 方法

Console.WriteLine("Hello, World!");
```

### 运行程序

```bash
dotnet run
# 输出：Hello, World!
```

### 程序解析

```csharp
Console.WriteLine("Hello, World!");
//  ↑          ↑          ↑
//  类       方法       参数
//
// Console  = 控制台类（System 命名空间）
// WriteLine = 写一行文本并换行
// "Hello, World!" = 字符串参数
```

---

## 5. 项目结构详解

### .csproj 文件

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>      <!-- 输出类型：可执行文件 -->
    <TargetFramework>net8.0</TargetFramework>  <!-- 目标框架 -->
    <RootNamespace>hello_world</RootNamespace> <!-- 命名空间 -->
  </PropertyGroup>
</Project>
```

### Program.cs 文件

```csharp
// 顶级语句语法（.NET 6+）
// 等价于：

using System;

namespace hello_world
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
```

### 命名空间

```csharp
// 命名空间用于组织代码，避免名称冲突
namespace MyGame
{
    // 这里的类都属于 MyGame 命名空间
    class Player { }
    class Enemy { }
}
```

---

## 6. 代码详解：更多输出

让我们扩展 Hello World 程序：

```csharp
// Program.cs - 更多输出示例

// 基本输出
Console.WriteLine("Hello, World!");
Console.WriteLine("欢迎来到 C# 游戏开发教程！");

// 输出变量
string name = "玩家";
int level = 1;
Console.WriteLine($"你好，{name}！你的等级是 {level}");

// 不同的输出方式
Console.Write("不会换行");
Console.Write("，继续输出");
Console.WriteLine(); // 手动换行

// 转义字符
Console.WriteLine("这是\t制表符");
Console.WriteLine("这是\n换行符");
Console.WriteLine("这是\"引号\"");
Console.WriteLine("这是\\反斜杠");

// 逐字字符串（@前缀）
Console.WriteLine(@"这是
多行
文本");

// 格式化输出
double price = 99.99;
Console.WriteLine($"价格：{price:C2}");  // 货币格式：¥99.99
Console.WriteLine($"百分比：{0.856:P1}"); // 百分比：85.6%
```

---

## 7. 输入和交互

让程序能接收用户输入：

```csharp
// 读取用户输入
Console.Write("请输入你的名字：");
string? userName = Console.ReadLine();

Console.WriteLine($"你好，{userName}！");

// 读取数字
Console.Write("请输入你的年龄：");
string? ageInput = Console.ReadLine();
int age = int.Parse(ageInput);  // 字符串转整数

Console.WriteLine($"你 {age} 岁了！");

// 安全的数字解析
Console.Write("请输入一个数字：");
string? numberInput = Console.ReadLine();

if (int.TryParse(numberInput, out int number))
{
    Console.WriteLine($"你输入了：{number}");
}
else
{
    Console.WriteLine("输入的不是有效数字！");
}
```

---

## 8. 实战：猜数字游戏

现在来做一个小游戏！完整代码在 `examples/guess-number/Program.cs`。

### 游戏规则

1. 电脑随机生成 1-100 的数字
2. 玩家输入猜测的数字
3. 电脑提示"太大"、"太小"或"猜对了"
4. 记录猜测次数

### 代码预览

```csharp
// 核心逻辑
Random random = new Random();
int secretNumber = random.Next(1, 101);
int guessCount = 0;

Console.WriteLine("=== 猜数字游戏 ===");
Console.WriteLine("我想了一个 1-100 的数字，猜猜看！");

while (true)
{
    Console.Write("你的猜测：");
    string? input = Console.ReadLine();
    
    if (!int.TryParse(input, out int guess))
    {
        Console.WriteLine("请输入有效数字！");
        continue;
    }
    
    guessCount++;
    
    if (guess == secretNumber)
    {
        Console.WriteLine($"恭喜！你用了 {guessCount} 次猜对了！");
        break;
    }
    else if (guess < secretNumber)
    {
        Console.WriteLine("太小了，再试试！");
    }
    else
    {
        Console.WriteLine("太大了，再试试！");
    }
}
```

### 运行游戏

```bash
cd examples/guess-number
dotnet run
```

---

## 9. 完整示例代码

### Hello World（完整版）

```csharp
// examples/hello-world/Program.cs

// 基本输出
Console.WriteLine("Hello, World!");
Console.WriteLine("这是我的第一个 C# 程序！");
Console.WriteLine();

// 变量和插值
string gameName = "2D 平台跳跃";
int version = 1;
Console.WriteLine($"游戏：{gameName} v{version}");
Console.WriteLine();

// 日期时间
DateTime now = DateTime.Now;
Console.WriteLine($"当前时间：{now:yyyy-MM-dd HH:mm:ss}");
Console.WriteLine();

// 简单计算
int hp = 100;
int damage = 25;
int remaining = hp - damage;
Console.WriteLine($"生命值：{hp} - {damage} = {remaining}");
Console.WriteLine();

// 等待用户按键
Console.WriteLine("按任意键退出...");
Console.ReadKey();
```

### 猜数字游戏（完整版）

```csharp
// examples/guess-number/Program.cs

using System;

class GuessNumberGame
{
    static void Main(string[] args)
    {
        Console.WriteLine("╔═══════════════════════════════════╗");
        Console.WriteLine("║        猜 数 字 游 戏             ║");
        Console.WriteLine("╚═══════════════════════════════════╝");
        Console.WriteLine();
        
        bool playAgain = true;
        
        while (playAgain)
        {
            PlayGame();
            
            Console.Write("\n再玩一次？(y/n): ");
            string? answer = Console.ReadLine();
            playAgain = answer?.ToLower() == "y";
            Console.WriteLine();
        }
        
        Console.WriteLine("感谢游玩，再见！");
    }
    
    static void PlayGame()
    {
        Random random = new Random();
        int secretNumber = random.Next(1, 101);
        int guessCount = 0;
        int maxGuesses = 7;
        
        Console.WriteLine($"我想了一个 1-100 的数字，你有 {maxGuesses} 次机会！");
        Console.WriteLine();
        
        while (guessCount < maxGuesses)
        {
            Console.Write($"第 {guessCount + 1} 次猜测：");
            string? input = Console.ReadLine();
            
            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("请输入有效数字！");
                continue;
            }
            
            if (guess < 1 || guess > 100)
            {
                Console.WriteLine("请输入 1-100 之间的数字！");
                continue;
            }
            
            guessCount++;
            
            if (guess == secretNumber)
            {
                Console.WriteLine($"恭喜！你用了 {guessCount} 次猜对了！");
                return;
            }
            else if (guess < secretNumber)
            {
                Console.WriteLine("太小了！");
            }
            else
            {
                Console.WriteLine("太大了！");
            }
            
            // 提示范围
            if (guessCount < maxGuesses)
            {
                Console.WriteLine($"还剩 {maxGuesses - guessCount} 次机会");
            }
            Console.WriteLine();
        }
        
        Console.WriteLine($"游戏结束！正确答案是 {secretNumber}");
    }
}
```

---

## 10. 常见错误

### 错误1：找不到 dotnet 命令

```
错误：'dotnet' 不是内部或外部命令
```

**原因**：.NET SDK 没有安装，或者 PATH 没有配置好

**解决**：
1. 确认安装了 .NET SDK
2. 重启终端
3. Windows：重新安装 SDK，勾选"添加到 PATH"

### 错误2：编译错误 - 找不到类型

```
错误 CS0103: 当前上下文中不存在名称"Console"
```

**原因**：缺少 `using System;` 或者使用的是顶级语句语法

**解决**：
```csharp
// 方法1：添加 using
using System;
Console.WriteLine("Hello");

// 方法2：使用完整命名空间
System.Console.WriteLine("Hello");
```

### 错误3：字符串格式错误

```
错误 CS1003: 语法错误，应输入","
```

**原因**：字符串插值 `$` 前缀和花括号不匹配

**解决**：
```csharp
// 错误
Console.WriteLine($"Hello {name);  // 括号不匹配

// 正确
Console.WriteLine($"Hello {name}");
```

### 错误4：空引用警告

```
警告 CS8600: 将 null 字面量或可能的 null 值转换为非 null 类型
```

**原因**：`Console.ReadLine()` 可能返回 null

**解决**：
```csharp
// 使用 null 检查
string? input = Console.ReadLine();
if (input != null)
{
    Console.WriteLine(input);
}

// 或者使用空合并运算符
string input = Console.ReadLine() ?? "";
```

### 错误5：类型转换错误

```
错误 CS0029: 无法将类型"string"隐式转换为"int"
```

**原因**：字符串不能直接转为数字

**解决**：
```csharp
// 错误
string input = "123";
int number = input;  // 编译错误

// 正确方法1：Parse（可能抛出异常）
int number = int.Parse(input);

// 正确方法2：TryParse（推荐，安全）
if (int.TryParse(input, out int number))
{
    Console.WriteLine(number);
}
```

---

## 11. 练习题

### 练习1：个人信息卡

编写程序，输出格式化的个人信息：

```
=== 个人信息卡 ===
姓名：张三
年龄：25
职业：游戏开发者
爱好：编程、游戏、音乐
==================
```

### 练习2：简单计算器

编写程序：
1. 提示用户输入两个数字
2. 提示用户选择运算符（+、-、*、/）
3. 计算并输出结果

```
请输入第一个数字：10
请输入第二个数字：5
请选择运算符（+、-、*、/）：+
结果：10 + 5 = 15
```

### 练习3：九九乘法表

使用循环输出九九乘法表：

```
1x1=1
1x2=2  2x2=4
1x3=3  2x3=6  3x3=9
...
```

### 练习4：猜数字改进版

改进猜数字游戏：
1. 添加难度选择（简单：1-50，普通：1-100，困难：1-200）
2. 添加历史记录功能
3. 显示猜测统计（平均猜测次数）

---

## 12. 知识检查清单

完成本章后，你应该能回答以下问题：

### 基础概念
- [ ] .NET SDK 是什么？它包含什么？
- [ ] C# 和 .NET 是什么关系？
- [ ] 什么是 IDE？为什么需要它？

### 命令行
- [ ] 如何创建新的 C# 项目？
- [ ] 如何运行 C# 程序？
- [ ] `dotnet build` 和 `dotnet run` 有什么区别？

### 代码结构
- [ ] `.csproj` 文件的作用是什么？
- [ ] 什么是命名空间？
- [ ] 顶级语句和传统 Main 方法有什么区别？

### 基本语法
- [ ] 如何输出文本到控制台？
- [ ] 如何读取用户输入？
- [ ] 字符串插值 `$"..."` 怎么用？
- [ ] 如何安全地将字符串转为数字？

### 实践能力
- [ ] 能独立创建一个控制台项目
- [ ] 能编写带输入输出的简单程序
- [ ] 能使用循环和条件语句

---

## 13. 下一步

恭喜完成第一章！你已经：
- 搭建好了 C# 开发环境
- 写出了第一个程序
- 完成了一个小游戏
- 理解了项目基本结构

**下一章预告**：[第02章：变量、类型、控制流](../02-variables-types/README.md)

我们将学习：
- C# 的基本数据类型
- 变量声明和使用
- 条件语句（if/else）
- 循环语句（for/while）
- 为游戏角色设计属性系统

---

## 参考资源

- [C# 官方文档](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [.NET CLI 文档](https://docs.microsoft.com/en-us/dotnet/core/tools/)
- [dotnet new 模板](https://docs.microsoft.com/en-us/dotnet/core/tools/dotnet-new)

---

**有问题？** 回到[总导读](../README.md)查看更多信息。
