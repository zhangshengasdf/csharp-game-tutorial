# 第14章：毕业项目 — 完整 2D 游戏 + 发布

> **目标**：整合第01-13章全部知识，独立完成一个**可发布的完整 2D 平台跳跃游戏**——多关卡、音效、存档、UI、打包导出，真正上线。
>
> **实战项目**：选择 Unity 或 Godot，在前几章原型的基础上，扩展为一个包含 3 个关卡、存档系统、完整菜单、音效、粒子特效的成品游戏，并发布到 itch.io。
>
> **前置知识**：全书第01-13章
> - [第01章 C# 基础](../01-csharp-basics/) — 变量、类型、控制流
> - [第02章 语法进阶](../02-syntax/) — 方法、数组、字符串
> - [第03章 OOP 基础](../03-oop/) — 类、封装、构造函数
> - [第04章 OOP 进阶](../04-advanced/) — 继承、接口、多态
> - [第05章 集合与 I/O](../05-collections-io/) — List、Dictionary、文件读写、JSON
> - [第06章 Unity 基础](../06-unity-basics/) — 编辑器、GameObject、Component
> - [第07章 Unity 脚本](../07-unity-scripting/) — MonoBehaviour、生命周期
> - [第08章 Unity 2D](../08-unity-2d/) — 物理、碰撞、Tilemap
> - [第09章 Unity 进阶](../09-unity-advanced/) — UI、动画、音频、场景管理
> - [第10章 Unity 实战](../10-unity-platformer/) — 完整平台跳跃原型
> - [第11章 Godot 入门](../11-godot-basics/) — 节点、场景、编辑器
> - [第12章 Godot C#](../12-godot-csharp/) — 信号、物理、输入
> - [第13章 Godot 实战](../13-godot-platformer/) — 双引擎对比、Godot 版原型

---

## TL;DR

> - 这是**全书收官**——13 章知识的终极整合，做出一个可发布的完整游戏
> - **10 个阶段**：GDD → 架构 → 核心玩法 → 多关卡 → 存档 → 菜单 → 音效 → 美术打磨 → 平衡测试 → 发布
> - **知识整合表**：第01-13章每章知识点在毕业项目中的具体应用
> - **双引擎路线**：Unity 和 Godot 均可完成，提供两套发布流程
> - **发布渠道**：itch.io 免费发布（推荐首选）、Steam 上架简介
> - 最终成果：一个有 3 个关卡、存档、完整 UI、音效的**可发布 2D 平台跳跃游戏**
> - 🎉 完成本章 = 你已具备独立开发并发布游戏的能力

---

## 你将构建什么

```
┌──────────────────────────────────────────────────────────────┐
│                    完整游戏 — 最终效果                         │
│                                                              │
│   ┌──────────────────────────────────────────────────────┐   │
│   │              主菜单 (MainMenu)                        │   │
│   │                                                      │   │
│   │          🎮  平台跳跃大冒险                           │   │
│   │                                                      │   │
│   │         [ ▶ 开始游戏 ]                               │   │
│   │         [ 📂 继续游戏 ]                               │   │
│   │         [ ⚙ 设置 ]                                   │   │
│   │         [ ❌ 退出 ]                                   │   │
│   └──────────────────────────────────────────────────────┘   │
│                                                              │
│   ┌──────────────────────────────────────────────────────┐   │
│   │              关卡选择 (Level Select)                   │   │
│   │                                                      │   │
│   │    ┌─────┐    ┌─────┐    ┌─────┐                     │   │
│   │    │ ⭐⭐ │    │ ⭐☆☆ │    │ 🔒  │                     │   │
│   │    │ Lv.1│    │ Lv.2│    │ Lv.3│                     │   │
│   │    │ ✅  │    │ ✅  │    │     │                     │   │
│   │    └─────┘    └─────┘    └─────┘                     │   │
│   └──────────────────────────────────────────────────────┘   │
│                                                              │
│   ┌──────────────────────────────────────────────────────┐   │
│   │              游戏关卡 (Gameplay)                       │   │
│   │                                                      │   │
│   │  ♥♥♥  Score: 3250  🪙 12/15  ⏱ 02:35                │   │
│   │                                                      │   │
│   │         🪙  🪙                                        │   │
│   │     🧑                                               │   │
│   │    ═══╩═════════╩═══                                 │   │
│   │           👾    💎    👾                              │   │
│   │   ════════════════════════                            │   │
│   │                    🚩                                 │   │
│   └──────────────────────────────────────────────────────┘   │
│                                                              │
│   ┌──────────────────────────────────────────────────────┐   │
│   │              设置界面 (Settings)                       │   │
│   │                                                      │   │
│   │    🔊 BGM:  ████████░░  80%                          │   │
│   │    🔈 SFX:  ██████░░░░  60%                          │   │
│   │    🖥 全屏:  [✓]                                     │   │
│   │    ↩ 返回主菜单                                       │   │
│   └──────────────────────────────────────────────────────┘   │
└──────────────────────────────────────────────────────────────┘
```

**最终游戏特性清单**：

| 类别 | 特性 | 说明 |
|------|------|------|
| **核心玩法** | 移动 + 跳跃 | 土狼时间、缓冲跳跃、可变高度 |
| **核心玩法** | 多种敌人 | 巡逻、飞行、Boss |
| **核心玩法** | 收集系统 | 金币、宝石、隐藏道具 |
| **关卡** | 3 个完整关卡 | 不同主题（森林、洞穴、城堡） |
| **关卡** | 关卡选择界面 | 解锁机制、星级评价 |
| **系统** | 存档系统 | 自动存档 + 手动存档，跨会话 |
| **系统** | 生命 + 分数 | 生命系统、计分、最高分 |
| **UI** | 主菜单 | 开始/继续/设置/退出 |
| **UI** | 暂停菜单 | 继续/重试/设置/退出 |
| **UI** | 设置界面 | 音量、全屏、语言（可选） |
| **UI** | HUD | 生命、分数、金币、计时器 |
| **音频** | BGM | 每关不同背景音乐 |
| **音频** | 音效 | 跳跃、拾取、死亡、通关 |
| **美术** | 粒子特效 | 跳跃尘土、金币闪光、死亡爆炸 |
| **美术** | 屏幕震动 | 受伤、Boss 出场 |
| **发布** | 多平台导出 | Windows / Mac / Web (HTML5) |
| **发布** | itch.io 上线 | 免费发布，可被全球玩家体验 |

---

## 知识整合表

本章是全书的**终极整合**。下表展示第01-13章每章知识在毕业项目中的具体应用：

| 章节 | 核心知识点 | 毕业项目中的应用 |
|------|-----------|-----------------|
| **第01章** C# 基础 | 变量、类型、控制流 | 游戏中所有数据定义：生命值 `int lives`、速度 `float speed`、状态 `bool isAlive`；条件判断驱动游戏逻辑 |
| **第02章** 语法进阶 | 方法、数组、字符串 | 关卡数据用数组存储；字符串拼接显示 UI 文本；方法封装游戏行为 |
| **第03章** OOP 基础 | 类、封装、构造函数 | `Player`、`Enemy`、`Coin` 等游戏实体封装为类；构造函数初始化属性 |
| **第04章** OOP 进阶 | 继承、接口、多态 | `Enemy` 基类 → `PatrolEnemy`、`FlyingEnemy`、`BossEnemy` 子类；`IDamageable` 接口统一伤害处理 |
| **第05章** 集合与 I/O | List、Dictionary、文件读写、JSON | 存档系统用 JSON 序列化；关卡列表用 `List<LevelData>`；设置用 `Dictionary` 存储 |
| **第06章** Unity 基础 | GameObject、Component、Transform | 所有游戏对象的创建、组合、位置控制 |
| **第07章** Unity 脚本 | MonoBehaviour、生命周期 | `Awake` 初始化、`Update` 输入处理、`FixedUpdate` 物理、`LateUpdate` 摄像机 |
| **第08章** Unity 2D | 物理、碰撞、Tilemap | 玩家物理移动、碰撞检测、Tilemap 绘制关卡地形 |
| **第09章** Unity 进阶 | UI、动画、音频、场景管理 | 完整 UI 系统、动画状态机、BGM + 音效、场景切换 |
| **第10章** Unity 实战 | 完整平台跳跃原型 | 毕业项目的基础框架——在此扩展 |
| **第11章** Godot 入门 | 节点、场景、编辑器 | Godot 路线的项目结构、节点树设计 |
| **第12章** Godot C# | 信号、物理、输入 | Godot 路线的事件系统、物理移动、输入处理 |
| **第13章** Godot 实战 | 双引擎对比、Godot 版原型 | Godot 路线的基础框架——在此扩展 |

### 知识点使用频率热力图

```
高频 ████████████████████████████  第03章 OOP（类无处不在）
高频 ███████████████████████████   第05章 集合/I/O（存档、关卡数据）
高频 ██████████████████████████    第04章 继承/多态（敌人体系、接口）
高频 █████████████████████████     第08章/12章 物理碰撞（核心玩法）
中频 ████████████████████          第09章 UI/音频（菜单、音效）
中频 ███████████████████           第07章 生命周期（脚本框架）
中频 ██████████████████            第06章/11章 编辑器基础（搭建关卡）
低频 ████████████████              第01-02章 基础语法（底层支撑）
低频 ██████████████                第10章/13章 原型（起点，已超越）
```

---

## 项目要求清单

### 功能标准

| # | 要求 | 最低标准 | 加分项 |
|---|------|----------|--------|
| 1 | 核心玩法 | 移动 + 跳跃 + 碰撞 | 土狼时间、缓冲跳跃 |
| 2 | 关卡数量 | 3 个关卡 | 5+ 关卡、隐藏关卡 |
| 3 | 敌人类型 | 2 种（巡逻 + 飞行） | Boss 战 |
| 4 | 收集物 | 金币 | 宝石、隐藏道具、能力道具 |
| 5 | 存档 | 自动存档进度 | 手动存档槽、云存档 |
| 6 | 菜单系统 | 主菜单 + 暂停 | 设置、关卡选择、Credits |
| 7 | 音频 | BGM + 基础音效 | 每关不同音乐、混音 |
| 8 | 视觉效果 | 基础动画 | 粒子、屏幕震动、缓动 |
| 9 | 发布 | Web 版可玩 | Windows + Mac + Web 三平台 |

### 质量标准

| # | 要求 | 说明 |
|---|------|------|
| 1 | 无崩溃 | 完整通关不会闪退 |
| 2 | 无死循环 | 敌人不会卡墙、玩家不会卡地形 |
| 3 | 存档可靠 | 退出后重进，进度不丢失 |
| 4 | 帧率稳定 | Web 版 60fps、桌面版 60fps+ |
| 5 | 代码整洁 | 命名规范、注释合理、无硬编码 |

---

## 技术栈选择

### Unity 路线 vs Godot 路线

| 维度 | Unity 路线 | Godot 路线 |
|------|-----------|-----------|
| **适合场景** | 3D 扩展、商业发布、主机平台 | 2D 独立游戏、开源、快速迭代 |
| **编辑器** | Unity 2022.3 LTS+ | Godot 4.2+ (.NET 版) |
| **语言** | C# (.NET Standard 2.1) | C# (.NET 6+) |
| **项目基础** | 第10章 Unity 版原型 | 第13章 Godot 版原型 |
| **发布难度** | 中（需安装各平台模块） | 低（Web 导出开箱即用） |
| **文件大小** | 较大（~30MB+ Web） | 较小（~10MB Web） |
| **学习资源** | 极其丰富 | 快速增长 |
| **费用** | 个人版免费（年收入 < $200K） | 完全免费，MIT 许可证 |

### 如何选择？

```
你之前哪章做得更顺手？
    │
    ├── Unity 版（第06-10章）更舒服 → 选 Unity
    │
    ├── Godot 版（第11-13章）更舒服 → 选 Godot
    │
    └── 都差不多 →
        ├── 想发布到手机/主机 → Unity
        ├── 想快速发布 Web 版 → Godot
        └── 想深入学习开源引擎 → Godot
```

> **建议**：不要纠结太久。**选一个，做完，发布。** 这比"选最好的引擎"重要 100 倍。

---

## 实战步骤

### Phase 1: 游戏设计文档（GDD）

在写一行代码之前，先写清楚你要做什么。

> 📄 GDD 模板见 [`examples/game-design-doc-template.md`](examples/game-design-doc-template.md)

#### 1.1 GDD 核心内容

| 部分 | 内容 | 示例 |
|------|------|------|
| **游戏概述** | 一句话描述 | "2D 横版平台跳跃，收集星星拯救王国" |
| **核心玩法** | 玩家做什么 | 移动、跳跃、收集、躲避/消灭敌人 |
| **关卡设计** | 每关主题和目标 | 森林（教学）→ 洞穴（挑战）→ 基地（Boss） |
| **美术风格** | 视觉方向 | 像素风 16×16、色调明快 |
| **音效设计** | 音乐和音效 | 每关 BGM、跳跃/拾取/死亡音效 |
| **技术约束** | 引擎、平台 | Godot 4.2 + C#，Web + Windows |

#### 1.2 关卡设计速写

```
关卡 1：翡翠森林（教学关）
┌────────────────────────────────────────────────────┐
│  目标：学会移动和跳跃                                │
│  长度：短（30秒通关）                                │
│  敌人：1 个巡逻敌人（教踩头）                        │
│  金币：8 枚（引导路径）                              │
│  特色：安全的练习区域、明确的前进方向                 │
└────────────────────────────────────────────────────┘

关卡 2：水晶洞穴（挑战关）
┌────────────────────────────────────────────────────┐
│  目标：精确跳跃 + 敌人组合                           │
│  长度：中（60-90秒通关）                             │
│  敌人：巡逻 × 2、飞行 × 1                           │
│  金币：12 枚（含 3 枚隐藏）                          │
│  特色：移动平台、单向平台、暗区探索                   │
└────────────────────────────────────────────────────┘

关卡 3：暗影城堡（Boss 关）
┌────────────────────────────────────────────────────┐
│  目标：击败 Boss                                     │
│  长度：长（90-120秒 + Boss 战）                      │
│  敌人：巡逻 × 3、飞行 × 2、Boss × 1                 │
│  金币：15 枚（含 Boss 房间奖励）                      │
│  特色：多阶段 Boss 战、紧张节奏                       │
└────────────────────────────────────────────────────┘
```

#### 1.3 星级评价系统

| 星级 | 条件 | 说明 |
|------|------|------|
| ⭐ | 通关 | 到达终点即可 |
| ⭐⭐ | 收集 ≥ 80% 金币 | 鼓励探索 |
| ⭐⭐⭐ | 收集 100% 金币 + 无死亡 | 完美通关 |

---

### Phase 2: 项目搭建

#### 2.1 目录结构

**Unity 路线**：

```
Assets/
├── Scenes/
│   ├── MainMenu.unity
│   ├── LevelSelect.unity
│   ├── Level01.unity
│   ├── Level02.unity
│   └── Level03.unity
├── Scripts/
│   ├── Player/
│   │   ├── PlayerController2D.cs
│   │   └── PlayerHealth.cs
│   ├── Enemy/
│   │   ├── EnemyBase.cs          ← 基类
│   │   ├── PatrolEnemy.cs
│   │   ├── FlyingEnemy.cs
│   │   └── BossEnemy.cs
│   ├── Collectibles/
│   │   ├── Coin.cs
│   │   └── Gem.cs
│   ├── Level/
│   │   ├── LevelManager.cs       ← 关卡管理
│   │   ├── LevelGoal.cs
│   │   ├── CameraFollow.cs
│   │   ├── MovingPlatform.cs
│   │   └── Checkpoint.cs
│   ├── Manager/
│   │   ├── GameManager.cs        ← 全局单例
│   │   ├── SaveSystem.cs         ← 存档系统
│   │   ├── AudioManager.cs       ← 音频管理
│   │   └── SettingsManager.cs    ← 设置管理
│   └── UI/
│       ├── MainMenuUI.cs
│       ├── LevelSelectUI.cs
│       ├── PauseMenuUI.cs
│       ├── HUD.cs
│       └── SettingsUI.cs
├── Prefabs/
├── Tilemaps/
├── Sprites/
├── Animations/
├── Audio/
│   ├── BGM/
│   └── SFX/
└── Resources/
```

**Godot 路线**：

```
项目根目录/
├── project.godot
├── Scenes/
│   ├── MainMenu.tscn
│   ├── LevelSelect.tscn
│   ├── Level01.tscn
│   ├── Level02.tscn
│   ├── Level03.tscn
│   ├── Player.tscn
│   ├── EnemyPatrol.tscn
│   ├── EnemyFlying.tscn
│   ├── Boss.tscn
│   ├── Coin.tscn
│   └── Gem.tscn
├── Scripts/
│   ├── Player.cs
│   ├── EnemyBase.cs
│   ├── PatrolEnemy.cs
│   ├── FlyingEnemy.cs
│   ├── BossEnemy.cs
│   ├── Coin.cs
│   ├── LevelManager.cs
│   ├── GameManager.cs
│   ├── SaveSystem.cs
│   ├── AudioManager.cs
│   └── UI/
│       ├── MainMenuUI.cs
│       ├── PauseMenuUI.cs
│       └── HUD.cs
├── Assets/
│   ├── Sprites/
│   └── Audio/
└── Tilesets/
```

#### 2.2 GameManager 架构

GameManager 是整个游戏的**中枢神经**，管理全局状态：

```csharp
public class GameManager : MonoBehaviour  // 或 Godot Node
{
    // ═══ 单例 ═══
    public static GameManager Instance { get; private set; }

    // ═══ 游戏状态 ═══
    public enum GameState { MainMenu, LevelSelect, Playing, Paused, GameOver, Victory }
    public GameState CurrentState { get; private set; }

    // ═══ 玩家数据 ═══
    public int TotalScore { get; private set; }
    public int CurrentLives { get; private set; } = 3;
    public int MaxLives { get; private set; } = 5;

    // ═══ 关卡数据 ═══
    public int CurrentLevel { get; private set; }
    public LevelData[] Levels { get; private set; }

    // ═══ 事件 ═══
    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<GameState> OnStateChanged;

    // ═══ 核心方法 ═══
    public void AddScore(int amount) { ... }
    public void LoseLife() { ... }
    public void CompleteLevel(int stars) { ... }
    public void LoadLevel(int index) { ... }
    public void SaveGame() { ... }
    public void LoadGame() { ... }
}
```

#### 2.3 关卡数据结构

```csharp
[System.Serializable]
public class LevelData
{
    public string sceneName;       // 场景名
    public string displayName;     // 显示名（"翡翠森林"）
    public bool isUnlocked;        // 是否解锁
    public int bestStars;          // 最高星级
    public int bestScore;          // 最高分
    public int totalCoins;         // 关卡总金币数
}
```

---

### Phase 3: 核心玩法

在第10章（Unity）或第13章（Godot）原型基础上，扩展核心玩法。

#### 3.1 扩展玩家能力

在原有移动 + 跳跃基础上，添加：

| 能力 | 实现思路 | 知识来源 |
|------|----------|----------|
| 二段跳 | `jumpCount` 计数器，最大 2 | 第02章 变量 + 第08章 物理 |
| 墙壁滑行 | 射线检测墙壁 + 减慢下落速度 | 第08章 射线检测 |
| 冲刺 | 按 Shift 瞬间加速，Timer 冷却 | 第02章 控制流 + 协程/Timer |

> **建议**：不要全部加上。选 1-2 个能力，做精做好。

#### 3.2 敌人体系（继承 + 多态）

```
EnemyBase (抽象基类)
├── health, damage, moveSpeed
├── abstract void Move()
├── virtual void Die()
│
├── PatrolEnemy : EnemyBase      ← 左右巡逻
│   └── override Move() → 边沿/墙壁检测转向
│
├── FlyingEnemy : EnemyBase      ← 上下/环形飞行
│   └── override Move() → Sin 波形路径
│
└── BossEnemy : EnemyBase        ← 多阶段 Boss
    └── override Move() → 状态机：巡逻→冲锋→休息
    └── phase system → 每 25% 血量切换阶段
```

**第04章知识应用**：
- **继承**：`EnemyBase` 定义通用属性和方法
- **抽象类**：`abstract void Move()` 强制子类实现
- **多态**：`List<EnemyBase>` 统一管理，调用各自的 `Move()`
- **接口**：`IDamageable` 接口让玩家和敌人都能受伤

#### 3.3 IDamageable 接口

```csharp
public interface IDamageable
{
    void TakeDamage(int amount);
    void Die();
}

// Player 和 Enemy 都实现此接口
public class Player : MonoBehaviour, IDamageable { ... }
public class EnemyBase : MonoBehaviour, IDamageable { ... }
```

> 这是第04章接口知识的直接应用——通过接口统一不同类型的伤害处理。

---

### Phase 4: 多关卡系统

#### 4.1 关卡管理器

> 📄 完整代码见 [`examples/level-manager.cs`](examples/level-manager.cs)

关卡管理器负责：加载关卡、追踪进度、解锁机制。

```csharp
// 核心功能
public class LevelManager
{
    LevelData[] levels;           // 所有关卡数据
    int currentLevelIndex;        // 当前关卡索引

    void LoadLevel(int index);    // 加载指定关卡
    void CompleteLevel(int stars); // 通关 → 记录星级 → 解锁下一关
    void LoadNextLevel();         // 加载下一关
    bool IsLevelUnlocked(int index); // 检查是否解锁
}
```

#### 4.2 关卡选择界面

```
┌─────────────────────────────────────────────┐
│              选择关卡                         │
│                                             │
│  ┌─────────┐  ┌─────────┐  ┌─────────┐     │
│  │  ⭐⭐⭐  │  │  ⭐⭐☆  │  │   🔒    │     │
│  │  Lv. 1  │  │  Lv. 2  │  │  Lv. 3  │     │
│  │ 翡翠森林 │  │ 水晶洞穴 │  │ 暗影城堡 │     │
│  │ [进入]   │  │ [进入]   │  │ [锁定]  │     │
│  └─────────┘  └─────────┘  └─────────┘     │
│                                             │
│           [ ← 返回主菜单 ]                    │
└─────────────────────────────────────────────┘
```

**解锁逻辑**：
- 第 1 关默认解锁
- 通关第 N 关 → 解锁第 N+1 关
- 星级独立记录（可重复挑战刷星）

#### 4.3 场景切换流程

```
MainMenu → LevelSelect → Level01 → (通关) → LevelSelect (更新星级)
                                     → Level02 → (通关) → LevelSelect
                                     → Level03 → (通关) → VictoryScreen
```

**Unity 实现**：
```csharp
SceneManager.LoadScene("Level02");
```

**Godot 实现**：
```csharp
GetTree().ChangeSceneToFile("res://Scenes/Level02.tscn");
```

---

### Phase 5: 存档系统

整合第05章（JSON 文件读写）知识，实现跨会话保存。

#### 5.1 存档数据结构

```csharp
[System.Serializable]
public class SaveData
{
    public int currentLevel;
    public int totalScore;
    public int lives;
    public LevelSaveData[] levels;
    public float bgmVolume;
    public float sfxVolume;
    public bool isFullscreen;
}

[System.Serializable]
public class LevelSaveData
{
    public bool unlocked;
    public int bestStars;
    public int bestScore;
    public int bestCoins;
}
```

#### 5.2 存档实现

**Unity 路线**：

```csharp
using UnityEngine;
using System.IO;

public static class SaveSystem
{
    static string SavePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);
        Debug.Log($"存档保存到: {SavePath}");
    }

    public static SaveData Load()
    {
        if (!File.Exists(SavePath)) return null;
        string json = File.ReadAllText(SavePath);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public static void Delete()
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
    }
}
```

**Godot 路线**：

```csharp
using Godot;
using System.IO;
using System.Text.Json;

public static class SaveSystem
{
    static string SavePath => Path.Combine(
        OS.GetUserDataDir(), "save.json"
    );

    public static void Save(SaveData data)
    {
        string json = JsonSerializer.Serialize(data,
            new JsonSerializerOptions { WriteIndented = true });
        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);
        file.StoreString(json);
    }

    public static SaveData Load()
    {
        if (!FileAccess.FileExists(SavePath)) return null;
        using var file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);
        string json = file.GetAsText();
        return JsonSerializer.Deserialize<SaveData>(json);
    }
}
```

#### 5.3 自动存档触发点

| 触发时机 | 保存内容 |
|----------|----------|
| 通关某关 | 解锁状态、星级、最高分 |
| 到达存档点 | 当前关卡进度（可选） |
| 修改设置 | 音量、全屏状态 |
| 退出游戏 | 全部数据 |

#### 5.4 第05章知识回顾

| 知识点 | 存档系统中的应用 |
|--------|-----------------|
| 文件 I/O | `File.WriteAllText` / `File.ReadAllText` |
| JSON 序列化 | `JsonUtility.ToJson` / `JsonSerializer.Serialize` |
| 路径处理 | `Path.Combine` 拼接路径 |
| 异常处理 | `try-catch` 处理文件损坏 |
| `System.Serializable` | 标记可序列化类 |

---

### Phase 6: 菜单系统

#### 6.1 菜单结构

```
主菜单 (MainMenu)
├── [开始游戏] → 新游戏（清空存档）或继续（加载存档）
├── [关卡选择] → LevelSelect 场景
├── [设置]     → 设置面板（叠加显示）
├── [制作人员] → Credits 面板
└── [退出]     → Application.Quit()

暂停菜单 (PauseMenu) — 游戏中按 ESC
├── [继续]     → 恢复游戏
├── [重试]     → 重新加载当前关卡
├── [设置]     → 设置面板
├── [主菜单]   → 回到 MainMenu
└── [退出]     → 退出游戏

设置界面 (Settings)
├── 🔊 BGM 音量  — Slider (0~100)
├── 🔈 音效音量  — Slider (0~100)
├── 🖥 全屏      — Toggle
└── [返回]       → 关闭设置面板
```

#### 6.2 暂停功能实现

**Unity**：
```csharp
public void Pause()
{
    Time.timeScale = 0f;           // 暂停物理和 Update
    pauseMenu.SetActive(true);
    // 注意：UI 动画需要用 unscaledTime
}

public void Resume()
{
    Time.timeScale = 1f;
    pauseMenu.SetActive(false);
}
```

**Godot**：
```csharp
public void Pause()
{
    GetTree().Paused = true;
    pauseMenu.Visible = true;
    // 注意：暂停菜单节点的 ProcessMode 需设为 Always
}

public void Resume()
{
    GetTree().Paused = false;
    pauseMenu.Visible = false;
}
```

#### 6.3 Credits 界面

简单的滚动文本，展示制作人员：

```
┌──────────────────────────────────┐
│            制作人员               │
│                                  │
│    游戏设计: 你的名字             │
│    程序开发: 你的名字             │
│    美术素材: Kenney.nl            │
│    音效素材: freesound.org        │
│    引擎: Godot 4.2 / Unity 2022  │
│                                  │
│    特别感谢:                      │
│    C# 游戏开发教程                │
│                                  │
│         [ 返回 ]                  │
└──────────────────────────────────┘
```

---

### Phase 7: 音频完善

#### 7.1 音频清单

| 类型 | 文件 | 触发场景 | 循环 |
|------|------|----------|------|
| BGM | forest_theme.ogg | 关卡 1 | ✅ |
| BGM | cave_theme.ogg | 关卡 2 | ✅ |
| BGM | castle_theme.ogg | 关卡 3 | ✅ |
| BGM | menu_theme.ogg | 主菜单 | ✅ |
| SFX | jump.wav | 跳跃 | ❌ |
| SFX | double_jump.wav | 二段跳 | ❌ |
| SFX | land.wav | 落地 | ❌ |
| SFX | coin.wav | 拾取金币 | ❌ |
| SFX | gem.wav | 拾取宝石 | ❌ |
| SFX | hurt.wav | 受伤 | ❌ |
| SFX | death.wav | 死亡 | ❌ |
| SFX | stomp.wav | 踩头 | ❌ |
| SFX | victory.wav | 通关 | ❌ |
| SFX | boss_intro.wav | Boss 出场 | ❌ |
| SFX | button_click.wav | UI 按钮 | ❌ |
| SFX | checkpoint.wav | 存档点 | ❌ |

#### 7.2 AudioManager 设计

```csharp
public class AudioManager  // 单例
{
    // BGM
    void PlayBGM(string name);     // 切换 BGM（淡入淡出）
    void StopBGM();                // 停止 BGM
    void SetBGMVolume(float vol);  // 0~1

    // SFX
    void PlaySFX(string name);     // 播放一次性音效
    void SetSFXVolume(float vol);  // 0~1

    // 混音
    void FadeIn(float duration);   // 淡入
    void FadeOut(float duration);  // 淡出
}
```

#### 7.3 免费音效资源

| 资源 | 网址 | 说明 |
|------|------|------|
| Kenney | https://kenney.nl/assets | 高质量免费素材包 |
| freesound | https://freesound.org | 社区音效库 |
| OpenGameArt | https://opengameart.org | 游戏素材社区 |
| Mixkit | https://mixkit.co/free-sound-effects | 免费音效 |
| Pixabay | https://pixabay.com/sound-effects | 免费音效 |

---

### Phase 8: 美术打磨

#### 8.1 粒子特效

| 特效 | 触发 | 参数建议 |
|------|------|----------|
| 跳跃尘土 | 起跳瞬间 | 少量灰色粒子，向上散射，0.3s 消失 |
| 落地尘土 | 着地瞬间 | 环形灰色粒子，水平散射 |
| 金币闪光 | 拾取金币 | 黄色星星粒子，向外扩散 |
| 死亡爆炸 | 玩家死亡 | 红色粒子，全方位散射 |
| Boss 出场 | Boss 战开始 | 大量暗紫色粒子，持续 2s |

**Unity 实现**：ParticleSystem 组件

**Godot 实现**：GPUParticles2D 节点

#### 8.2 屏幕震动

```csharp
// 简单的屏幕震动效果
IEnumerator ScreenShake(float duration, float magnitude)
{
    Vector3 originalPos = camera.transform.localPosition;
    float elapsed = 0f;

    while (elapsed < duration)
    {
        float x = Random.Range(-1f, 1f) * magnitude;
        float y = Random.Range(-1f, 1f) * magnitude;
        camera.transform.localPosition = originalPos + new Vector3(x, y, 0);
        elapsed += Time.unscaledDeltaTime;
        yield return null;
    }

    camera.transform.localPosition = originalPos;
}
```

**触发时机**：受伤（小震）、Boss 攻击（大震）、Boss 死亡（超大震）

#### 8.3 缓动效果

| 效果 | 用途 | 实现 |
|------|------|------|
| UI 弹入 | 面板出现 | Scale 从 0 → 1，带弹性 |
| 分数飞字 | 加分反馈 | 数字向上飘动 + 淡出 |
| 关卡过渡 | 场景切换 | 淡入淡出 / 百叶窗 |
| 金币吸引 | 靠近自动吸取 | 缓动靠近玩家 |

**Unity**：DOTween 插件（推荐）或手写 Coroutine

**Godot**：内置 Tween 类

```csharp
// Godot Tween 示例
var tween = CreateTween();
tween.TweenProperty(panel, "scale", Vector2.One, 0.3f)
     .SetEase(Tween.EaseType.Out)
     .SetTrans(Tween.TransitionType.Back);
```

---

### Phase 9: 平衡与测试

#### 9.1 难度曲线

```
难度
  ↑
  │            ┌─── Boss
  │        ┌───┘
  │    ┌───┘     ← 逐步增加敌人和跳跃难度
  │ ┌──┘
  │─┘           ← 教学关，简单
  └──────────────────────→ 关卡进度
     Lv.1    Lv.2    Lv.3
```

**调优清单**：

| 参数 | 检查点 | 调整方向 |
|------|--------|----------|
| 玩家速度 | 是否能精确控制落点 | 太快 → 降低，太慢 → 提升 |
| 跳跃高度 | 能否跳到最高平台 | 差一点 → 增加 10% |
| 敌人速度 | 能否反应过来 | 太快 → 降低 20% |
| 金币位置 | 是否引导路径 | 放在"应该跳的地方" |
| 存档点间隔 | 死亡后重跑距离 | 不超过 30 秒路程 |
| Boss 血量 | 战斗时长 | 60-90 秒为宜 |

#### 9.2 测试清单

| # | 测试项 | 预期 | ✓ |
|---|--------|------|---|
| 1 | 新游戏启动 | 进入主菜单，无存档时"继续"灰色 | |
| 2 | 开始新游戏 | 进入关卡 1，生命 = 3 | |
| 3 | 通关关卡 1 | 星级评价正确，关卡 2 解锁 | |
| 4 | 返回关卡选择 | 星级显示正确 | |
| 5 | 退出重进 | 存档加载，进度不丢失 | |
| 6 | 继续游戏 | 从上次关卡继续 | |
| 7 | 死亡重生 | 生命 -1，在存档点重生 | |
| 8 | 生命耗尽 | Game Over 界面，可重试 | |
| 9 | 暂停/继续 | ESC 暂停，再按继续 | |
| 10 | 设置保存 | 调整音量后退出重进，设置还在 | |
| 11 | 全屏切换 | F11 或设置中切换，分辨率正确 | |
| 12 | BGM 切换 | 过关后 BGM 平滑切换 | |
| 13 | 粒子效果 | 跳跃/死亡/拾取粒子正常 | |
| 14 | Boss 战 | 多阶段切换正常，击败后通关 | |
| 15 | Web 版 | 浏览器中可玩，帧率稳定 | |
| 16 | 全通关 | 3 关全过，显示 Congratulations | |
| 17 | 边界检测 | 不会走出地图外 | |
| 18 | 连续跳跃 | 快速连按不会卡住 | |
| 19 | 存档损坏 | 手动改坏 save.json，游戏不崩溃 | |
| 20 | 最低配置 | 低配电脑/Web 也能流畅运行 | |

---

### Phase 10: 发布准备

#### Unity 路线发布

##### 10.1 Build Settings

```
File > Build Settings
```

| 平台 | 设置 | 说明 |
|------|------|------|
| **Windows** | Architecture: x86_64 | 桌面版 |
| **Mac** | Architecture: Intel + Apple Silicon | macOS 通用 |
| **WebGL** | Compression: Gzip | 浏览器版 |

**场景列表**（确保所有场景都在 Build 中）：

```
Scenes In Build:
  ☑ MainMenu    (Index 0)
  ☑ LevelSelect (Index 1)
  ☑ Level01     (Index 2)
  ☑ Level02     (Index 3)
  ☑ Level03     (Index 4)
```

##### 10.2 Player Settings

```
Edit > Project Settings > Player
```

| 设置项 | 值 | 说明 |
|--------|-----|------|
| Company Name | 你的名字/工作室 | |
| Product Name | 游戏名称 | |
| Default Icon | 游戏图标 | 512×512 PNG |
| Resolution | 1920×1080 | 默认分辨率 |
| Fullscreen Mode | Fullscreen Window | 全屏模式 |
| Run In Background | ✅ | 后台运行 |

##### 10.3 导出步骤

```
Windows:
  Build Settings > PC > Build > 选择输出文件夹 > 等待完成

Mac:
  Build Settings > Mac > Build > 选择输出文件夹 > 等待完成

WebGL:
  Build Settings > WebGL > Build > 选择输出文件夹 > 等待完成
  （WebGL 构建较慢，可能需要 5-15 分钟）
```

#### Godot 路线发布

##### 10.4 Export Presets

```
项目 > 导出
```

| 平台 | Preset | 说明 |
|------|--------|------|
| **Windows Desktop** | Windows Desktop | .exe + 数据文件 |
| **macOS** | macOS | .app 包 |
| **Web** | Web | .html + .wasm + .pck |

**Web 导出设置**：

```
Runnable: ✅
HTML5 Export:
  Head Include: <meta ...>  ← 自定义 HTML
  Canvas Resize Policy: Project
```

##### 10.5 Godot 导出步骤

```
1. 安装导出模板：项目 > 导出 > 管理导出模板 > 下载
2. 配置 Preset：添加平台、设置参数
3. 导出项目：选择 Preset > 导出项目 > 选择文件夹
```

> **Godot Web 导出优势**：文件体积小（~10MB），加载快，开箱即用。

#### 发布到 itch.io

##### 10.6 itch.io 发布流程

```
1. 注册 itch.io 账号：https://itch.io/register
2. 创建新项目：https://itch.io/game/new
3. 填写信息：
   - 游戏名称
   - 简短描述
   - 详细描述（支持 Markdown）
   - 分类：Game > Platformer
   - 标签：2D, Platformer, C#, Indie
   - 价格：免费（或自行定价）
4. 上传文件：
   - Windows 版：zip 压缩包
   - Mac 版：zip 压缩包
   - Web 版：HTML5 格式（zip 或直接上传文件夹）
5. 设置封面图和截图
6. 发布！
```

##### 10.7 上传文件建议

| 平台 | 文件格式 | 说明 |
|------|----------|------|
| Windows | .zip | 包含 .exe 和 _Data 文件夹 |
| macOS | .zip | 包含 .app 包 |
| Web | .zip 或直接上传 | itch.io 自动解压 HTML5 |

> **提示**：Web 版最容易被试玩——玩家只需点一下"Run"，无需下载。**强烈建议优先提供 Web 版。**

#### Steam 上架简介

| 步骤 | 说明 | 费用 |
|------|------|------|
| 1. 注册 Steamworks | https://partner.steamgames.com | $100（一次性） |
| 2. 创建商店页面 | 填写游戏信息、截图、视频 | — |
| 3. 构建上传 | 使用 SteamCMD 或 Steamworks 工具 | — |
| 4. 审核 | Valve 审核商店页面（约 2-5 天） | — |
| 5. 发布 | 设置发布日期，点击发布 | — |

> **建议**：先在 itch.io 免费发布，积累玩家反馈。如果游戏受欢迎，再考虑上 Steam。

---

## 发布后运营

### 更新策略

| 阶段 | 时间 | 内容 |
|------|------|------|
| Day 1 | 发布当天 | 在社交媒体分享链接 |
| Week 1 | 发布后一周 | 收集反馈，修复紧急 bug |
| Month 1 | 发布后一月 | 发布 1.1 更新（新关卡/Bug 修复） |
| Ongoing | 持续 | 根据社区反馈迭代 |

### 社区反馈

| 渠道 | 用途 |
|------|------|
| itch.io 评论 | 直接玩家反馈 |
| Reddit r/gamedev | 社区讨论 |
| Twitter/X | 展示开发过程 |
| Discord | 建立玩家社区 |

### 分析工具

| 工具 | 用途 | 说明 |
|------|------|------|
| itch.io 内置统计 | 下载量、页面浏览 | 基础但够用 |
| Google Analytics | Web 版玩家行为 | 需要嵌入代码 |
| Unity Analytics | Unity 版数据 | 内置，免费 |

---

## 扩展方向

### 短期扩展（发布后更新）

| 扩展 | 说明 | 难度 |
|------|------|------|
| 新关卡 | 第 4、5 关 | ★★☆ |
| 新敌人 | 更多敌人类型 | ★★☆ |
| 成就系统 | 完成特定条件解锁 | ★★☆ |
| 排行榜 | 本地或在线排行 | ★★★ |
| 手柄支持 | Xbox/PS 手柄 | ★★☆ |

### 中期扩展（新版本）

| 扩展 | 说明 | 难度 |
|------|------|------|
| 关卡编辑器 | 玩家自制关卡 | ★★★ |
| 多语言 | 中/英/日 | ★★☆ |
| 色盲模式 | 可访问性 | ★★☆ |
| 速通模式 | 计时挑战 | ★★☆ |

### 长期扩展（商业化方向）

| 扩展 | 说明 | 平台 |
|------|------|------|
| 手机版 | iOS + Android | Unity 更适合 |
| Steam 上架 | 付费发布 | 两引擎都支持 |
| DLC | 新世界、新关卡 | 需要内容规划 |
| 续作 | 新故事、新机制 | 长期规划 |

---

## 知识检查清单

### 全书终极检查

完成毕业项目后，你是否掌握了以下能力？

#### C# 语言（第01-05章）

- [ ] 能否用 `int`、`float`、`string`、`bool` 定义游戏数据？
- [ ] 能否用 `if/else`、`switch`、`for`、`while` 实现游戏逻辑？
- [ ] 能否用类和对象封装游戏实体（Player、Enemy）？
- [ ] 能否用继承和多态设计敌人体系？
- [ ] 能否用接口统一不同类型的伤害处理？
- [ ] 能否用 `List<T>` 管理动态集合（金币列表、敌人列表）？
- [ ] 能否用 `Dictionary<TKey, TValue>` 存储键值对数据？
- [ ] 能否用 JSON 序列化实现存档系统？
- [ ] 能否用文件 I/O 读写存档文件？

#### Unity 开发（第06-10章）

- [ ] 能否在 Unity 中创建完整的 2D 游戏场景？
- [ ] 能否用 Rigidbody2D 实现物理移动？
- [ ] 能否用 Collider2D 和 Trigger 实现碰撞检测？
- [ ] 能否用 Tilemap 绘制关卡地形？
- [ ] 能否用 Animator 状态机驱动动画？
- [ ] 能否用 Canvas + TextMeshPro 搭建 UI？
- [ ] 能否用 AudioSource 播放 BGM 和音效？
- [ ] 能否用 SceneManager 实现场景切换？
- [ ] 能否用单例模式管理全局状态？

#### Godot 开发（第11-13章）

- [ ] 能否在 Godot 中用节点树组织游戏结构？
- [ ] 能否用 CharacterBody2D 实现角色移动？
- [ ] 能否用 Area2D + Signal 实现触发检测？
- [ ] 能否用 RayCast2D 实现射线检测？
- [ ] 能否用 Autoload 创建跨场景单例？
- [ ] 能否用 Control 节点搭建 UI？
- [ ] 能否用 TileMap 绘制关卡？

#### 毕业项目（第14章）

- [ ] 能否编写 GDD 游戏设计文档？
- [ ] 能否设计合理的项目文件夹结构？
- [ ] 能否实现多关卡系统（关卡选择、解锁、进度）？
- [ ] 能否实现 JSON 存档系统（自动存档 + 手动存档）？
- [ ] 能否搭建完整的菜单系统（主菜单、暂停、设置）？
- [ ] 能否管理 BGM + 音效的播放和切换？
- [ ] 能否添加粒子特效和屏幕震动？
- [ ] 能否进行难度平衡和 Bug 测试？
- [ ] 能否导出 Windows / Mac / Web 版本？
- [ ] 能否发布到 itch.io 让别人玩到你的游戏？

---

## 全书回顾

### 你的学习旅程

```
第01章: Hello World          → "原来 C# 这样写"
        ↓
第02章: 变量和控制流          → "我能做判断和循环了"
        ↓
第03章: 类和对象              → "游戏中的角色就是一个对象"
        ↓
第04章: 继承和多态            → "敌人可以有不同的类型"
        ↓
第05章: 集合和文件            → "存档就是写文件"
        ↓
第06章: Unity 入门            → "原来游戏引擎长这样"
        ↓
第07章: Unity 脚本            → "代码能让东西动起来"
        ↓
第08章: 2D 物理               → "角色会跳了！"
        ↓
第09章: UI 和音效             → "有界面有声音了"
        ↓
第10章: Unity 完整游戏        → "我做了一个能玩的游戏！"
        ↓
第11章: Godot 入门            → "另一个引擎，节点树很直观"
        ↓
第12章: Godot C#              → "信号系统真好用"
        ↓
第13章: Godot 完整游戏        → "两个引擎我都会了"
        ↓
第14章: 毕业项目              → "我做了一个可以发布的游戏！"  ← 你在这里 🎉
```

### 你掌握的技能

| 技能类别 | 具体能力 |
|----------|----------|
| **编程语言** | C# 基础到中级——变量、类、继承、接口、集合、文件 I/O |
| **游戏引擎** | Unity 和 Godot 双引擎——2D 游戏开发全流程 |
| **游戏设计** | 关卡设计、难度平衡、玩家体验 |
| **软件工程** | 项目结构、代码组织、单例模式、事件系统 |
| **发布运营** | 多平台导出、itch.io 发布、社区反馈 |

---

## 🎉 恭喜完成 C# 游戏开发教程！

**你做到了。**

从第一行 `Console.WriteLine("Hello World")` 到发布一个完整的游戏——这是一段了不起的旅程。

### 你现在能做什么

- ✅ 用 C# 编写游戏逻辑
- ✅ 用 Unity 或 Godot 开发 2D 游戏
- ✅ 设计关卡和游戏系统
- ✅ 实现存档、菜单、音频
- ✅ 发布游戏到 itch.io

### 后续学习路径

| 方向 | 推荐资源 | 说明 |
|------|----------|------|
| **深入 Unity** | [Unity Learn](https://learn.unity.com) | 官方教程，3D、Shader、多人 |
| **深入 Godot** | [Godot Docs](https://docs.godotengine.org) | 官方文档，GDExtension、插件 |
| **游戏设计** | [Game Design Patterns](https://gameprogrammingpatterns.com) | 游戏编程模式 |
| **3D 开发** | Unity URP / Godot 3D | 从 2D 过渡到 3D |
| **多人游戏** | Netcode / Mirror / Godot 多人 | 网络同步 |
| **Shader** | Shader Graph / Godot Shader | 视觉特效 |
| **持续发布** | 每月一个小游戏 | 练习 > 完美 |

### 最后的建议

> **不要追求完美，追求完成。**
>
> 你的第一个游戏不需要惊艳。它需要的是——**被做完、被发布、被人玩到。**
>
> 每完成一个游戏，你都会比上一个更好。这才是真正的成长。
>
> 现在，去发布你的游戏吧。🎮

---

## 完整代码列表

| 文件 | 说明 |
|------|------|
| [`examples/game-design-doc-template.md`](examples/game-design-doc-template.md) | GDD 游戏设计文档模板 |
| [`examples/level-manager.cs`](examples/level-manager.cs) | 多关卡管理器（双引擎通用思路） |
| [`examples/release-checklist.md`](examples/release-checklist.md) | 发布前检查清单 |
| [`examples/portfolio-projects.md`](examples/portfolio-projects.md) | 后续项目建议 |

---

## 参考资源

### 发布平台

- [itch.io](https://itch.io) — 独立游戏发布平台，免费
- [Steam](https://partner.steamgames.com) — Steamworks 开发者平台
- [Game Jolt](https://gamejolt.com) — 另一个独立游戏平台

### 学习资源

- [Unity Learn](https://learn.unity.com) — Unity 官方学习平台
- [Godot Docs](https://docs.godotengine.org) — Godot 官方文档
- [Game Programming Patterns](https://gameprogrammingpatterns.com) — 游戏编程模式（免费在线书）
- [Juice it or Lose it](https://www.youtube.com/watch?v=Fy0aCDmgnxg) — 游戏"手感"提升经典演讲

### 素材资源

- [Kenney.nl](https://kenney.nl) — 高质量免费游戏素材
- [OpenGameArt](https://opengameart.org) — 社区游戏素材
- [freesound](https://freesound.org) — 免费音效库

---

**上一章**：[第13章：Godot 实战 — 双引擎对比](../13-godot-platformer/) — 用 Godot 重建同一游戏，完成双引擎对比学习。

**全书目录**：[C# 游戏开发教程总览](../README.md)
