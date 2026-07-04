# C# 游戏开发教程 — Unity + Godot 双引擎（从语法到游戏发布）

> **贯穿项目**：一个完整的 2D 平台跳跃游戏，从零开始，最终发布到 itch.io

[![C#](https://img.shields.io/badge/Language-C%23-239120)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Unity](https://img.shields.io/badge/Engine-Unity-000000)](https://unity.com/)
[![Godot](https://img.shields.io/badge/Engine-Godot-478CBF)](https://godotengine.org/)
[![Level](https://img.shields.io/badge/Level-Beginner%20to%20Intermediate-brightgreen)]()

---

## 为什么学这个？

如果你：
- 想学游戏开发，但不知道从哪开始
- 看到 Unity 和 Godot 都很火，不知道选哪个
- 想系统学 C#，顺便做出能玩的东西
- 已经会一点编程，想转向游戏方向

**这个教程就是为你设计的。**

我们不只教你语法，而是带你**做一个完整的游戏**，过程中自然掌握 C# 和两个主流引擎。

---

## 学习路线图

### 整体结构

```
Part 1: C# 基础 (第01-05章)
    ↓ 掌握语言基础
Part 2: Unity 开发 (第06-10章)
    ↓ 用 Unity 做第一个版本
Part 3: Godot 开发 (第11-13章)
    ↓ 用 Godot 重做，对比双引擎
Part 4: 毕业项目 (第14章)
    ↓ 完整游戏，发布上线
```

### 详细章节规划

| 部分 | 章节 | 主题 | 贯穿项目进度 |
|------|------|------|--------------|
| **Part 1: C# 基础** | | | |
| | 01 | 环境搭建 + Hello World | 搭建开发环境 |
| | 02 | 变量、类型、控制流 | 设计游戏角色属性 |
| | 03 | 方法、类、OOP 基础 | 创建 Player 类 |
| | 04 | 继承、接口、多态 | 设计敌人继承体系 |
| | 05 | 集合、泛型、文件 I/O | 实现存档系统 |
| **Part 2: Unity 开发** | | | |
| | 06 | Unity 入门 + 编辑器 | 创建游戏场景 |
| | 07 | Unity 脚本基础 | 控制角色移动 |
| | 08 | 2D 游戏开发 | 完成核心玩法 |
| | 09 | Unity 进阶 | 添加 UI、音效 |
| | 10 | Unity 实战整合 | 完整可玩版本 |
| **Part 3: Godot 开发** | | | |
| | 11 | Godot 入门 + 编辑器 | 创建 Godot 版场景 |
| | 12 | Godot + C# 开发 | 重写核心逻辑 |
| | 13 | 双引擎对比 | 功能对齐 + 性能对比 |
| **Part 4: 毕业项目** | | | |
| | 14 | 完整游戏发布 | 打包、优化、发布 |

---

## 贯穿项目：2D 平台跳跃游戏

整个教程围绕一个项目展开，每章都会添加新功能：

```
第01-05章: 设计游戏数据结构（角色、敌人、道具）
    ↓
第06-10章: 用 Unity 实现完整游戏
    ↓       - 角色移动、跳跃
    ↓       - 敌人 AI
    ↓       - 关卡设计
    ↓       - UI 系统
    ↓       - 音效和粒子
    ↓
第11-13章: 用 Godot 重做同一游戏
    ↓       - 对比两个引擎的差异
    ↓       - 理解各自的优缺点
    ↓
第14章:    选择一个引擎，完善并发布
           - 优化性能
           - 打包发布到 itch.io
```

### 游戏最终效果

- 2D 横版平台跳跃
- 3 个完整关卡
- 多种敌人类型
- 道具和能力系统
- 存档/读档功能
- 简单的 UI（主菜单、暂停、HUD）

---

## 环境准备

### 必装软件

#### 1. .NET SDK (8.0 或更高)

```bash
# Windows (winget)
winget install Microsoft.DotNet.SDK.8

# macOS (brew)
brew install dotnet-sdk

# Linux (Ubuntu/Debian)
sudo apt install dotnet-sdk-8.0

# 验证安装
dotnet --version
```

#### 2. IDE（三选一）

| IDE | 优点 | 缺点 | 推荐场景 |
|-----|------|------|----------|
| **Visual Studio 2022** | 功能最全，Unity 集成好 | 只支持 Windows/Mac | Windows 用户首选 |
| **VS Code + C# Dev Kit** | 轻量，跨平台 | 需要配置插件 | Linux 用户 / 轻量需求 |
| **JetBrains Rider** | 重构能力强，跨平台 | 收费（学生免费） | 专业开发者 |

```bash
# VS Code 插件（推荐安装）
code --install-extension ms-dotnettools.csharp
code --install-extension ms-dotnettools.csdevkit
code --install-extension unity.unity-debug
code --install-extension godot-tools.godot-tools
```

#### 3. Unity (2022.3 LTS 或更高)

1. 下载 [Unity Hub](https://unity.com/download)
2. 安装 Unity 2022.3 LTS
3. 安装模块：Android Build Support（可选）

#### 4. Godot (4.2 或更高，.NET 版本)

1. 下载 [Godot](https://godotengine.org/download)（**必须选 .NET 版本**）
2. 确保已安装 .NET SDK

### 可选工具

- **Git**：版本控制
- **Aseprite**：像素画工具
- **Tiled**：关卡编辑器

---

## 如何使用本教程

### 学习顺序

```
建议按顺序学习，每章约 2-4 小时：
├── 读完 README.md
├── 运行示例代码
├── 完成练习题
└── 尝试修改代码，实验自己的想法
```

### 每章结构

每章都包含：
- **TL;DR**：本章要点速览
- **详细讲解**：概念 + 代码示例
- **示例代码**：完整可运行的代码
- **实战练习**：动手做
- **常见错误**：避坑指南
- **知识检查清单**：确认掌握程度

### 代码示例

```bash
# 运行示例（以第01章为例）
cd 01-csharp-basics/examples/hello-world
dotnet run

# 运行猜数字游戏
cd ../guess-number
dotnet run
```

---

## 章节详细说明

### Part 1: C# 基础（第01-05章）

**目标**：从零掌握 C# 语言，为游戏开发打基础

| 章节 | 核心内容 | 你会学到 |
|------|----------|----------|
| 01 | 环境搭建 | .NET SDK、IDE、第一个程序 |
| 02 | 基础语法 | 变量、类型、条件、循环 |
| 03 | OOP 基础 | 类、方法、封装 |
| 04 | OOP 进阶 | 继承、接口、多态 |
| 05 | 集合和 I/O | List、Dictionary、文件操作 |

### Part 2: Unity 开发（第06-10章）

**目标**：用 Unity 引擎实现完整游戏

| 章节 | 核心内容 | 你会学到 |
|------|----------|----------|
| 06 | Unity 入门 | 编辑器、GameObject、Component |
| 07 | 脚本基础 | MonoBehaviour、生命周期、输入 |
| 08 | 2D 开发 | Sprite、动画、物理、碰撞 |
| 09 | 进阶功能 | UI、音效、粒子、场景管理 |
| 10 | 实战整合 | 完整游戏、优化、打包 |

### Part 3: Godot 开发（第11-13章）

**目标**：用 Godot 重做同一游戏，对比双引擎

| 章节 | 核心内容 | 你会学到 |
|------|----------|----------|
| 11 | Godot 入门 | 编辑器、节点、场景树 |
| 12 | C# 开发 | GDScript vs C#、信号、资源 |
| 13 | 双引擎对比 | 架构差异、性能对比、选择建议 |

### Part 4: 毕业项目（第14章）

**目标**：选择一个引擎，完善游戏并发布

| 章节 | 核心内容 | 你会学到 |
|------|----------|----------|
| 14 | 完整发布 | 优化、打包、发布到 itch.io |

---

## 学习建议

### 时间规划

| 学习强度 | 预计完成时间 |
|----------|--------------|
| 每天 1-2 小时 | 3-4 个月 |
| 每天 3-4 小时 | 1.5-2 个月 |
| 全职学习 | 3-4 周 |

### 学习方法

1. **先读再写**：理解概念后再动手
2. **多实验**：改代码看会发生什么
3. **记笔记**：用自己的话总结
4. **做项目**：每章结束后尝试扩展
5. **求助**：遇到问题先查文档，再问 AI

### 常见问题

**Q: 我应该先学 Unity 还是 Godot？**
A: 先跟教程学 C#，然后两个都试试。最后选一个深入。

**Q: 需要什么编程基础？**
A: 零基础也可以，但有其他语言经验会更快。

**Q: Unity 和 Godot 哪个更好？**
A: 没有"更好"，只有"更适合"。Unity 生态更成熟，Godot 更轻量开源。

---

## 与其他教程的关系

本教程是**游戏开发系列**的一部分：

| 教程 | 语言 | 引擎 | 适合人群 |
|------|------|------|----------|
| **本教程** | C# | Unity + Godot | 想做游戏的 C# 学习者 |
| Python 游戏开发 | Python | Pygame | Python 爱好者 |
| JavaScript 游戏开发 | JS/TS | Phaser | Web 开发者 |
| Rust 游戏开发 | Rust | Bevy | 系统编程爱好者 |

### 延伸学习

- [Unity 官方文档](https://docs.unity3d.com/)
- [Godot 官方文档](https://docs.godotengine.org/)
- [C# 官方文档](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [itch.io 游戏发布指南](https://itch.io/docs/creators/html5)

---

## 目录

```
csharp-game-tutorial/
├── README.md                    ← 你在这里
├── 01-csharp-basics/           ← 第01章：环境搭建 + Hello World
│   ├── README.md
│   └── examples/
│       ├── hello-world/
│       └── guess-number/
├── 02-variables-types/         ← 第02章：变量和类型（即将发布）
├── 03-oop-basics/              ← 第03章：OOP 基础（即将发布）
├── ...                         ← 更多章节
└── 14-publish/                 ← 第14章：发布游戏（即将发布）
```

---

## 开始学习

准备好了吗？从第一章开始：

**[→ 第01章：环境搭建 + Hello World](./01-csharp-basics/README.md)**

---

## 反馈和贡献

- 发现错误？提交 Issue
- 有改进建议？欢迎 PR
- 学习心得？在 Discussions 分享

---

**祝你学习愉快，做出好玩的游戏！**
