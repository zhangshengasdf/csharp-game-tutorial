# 第10章：Unity 实战 — 2D 平台跳跃游戏

> **目标**：整合第06-09章全部知识，从零构建一个**完整可玩**的 2D 平台跳跃游戏。
>
> **实战项目**：玩家角色（移动/跳跃/土狼时间）、金币收集、巡逻敌人、关卡搭建、胜负条件、UI 系统、音效——一个真正意义上的小游戏。
>
> **前置知识**：
> - [第06章 Unity 基础](../06-unity-basics/) — 编辑器、GameObject、Component、Transform
> - [第07章 Unity 脚本](../07-unity-scripting/) — MonoBehaviour 生命周期、脚本通信
> - [第08章 Unity 2D](../08-unity-2d/) — Sprite、Rigidbody2D、Collider2D、Tilemap
> - [第09章 Unity 进阶](../09-unity-advanced/) — UI、动画状态机、音频、场景管理

---

## TL;DR

> - 本章是**贯穿项目的里程碑**——把前4章学到的所有 Unity 知识组合成一个完整游戏
> - **PlayerController2D**：水平移动 + 跳跃 + 土狼时间 + 缓冲跳跃 + 可变跳跃高度 + 动画状态机
> - **PatrolEnemy**：左右巡逻 + 边沿/墙壁检测转向 + 踩头消灭 + 碰撞致死
> - **Coin**：旋转浮动动画 + Trigger 拾取 + 音效 + 计数
> - **GameManager**（单例）：分数 / 生命 / 金币计数 / 游戏状态机 / 场景重启
> - **CameraFollow**：SmoothDamp 平滑跟随 + 死区 + 边界限制
> - **LevelGoal**：终点 Trigger → 通关 → 事件通知 UI
> - 使用 **事件系统**（C# event）解耦 GameManager ↔ UI，避免紧耦合
> - 最终成果：一个有开始界面、HUD、胜负判定、音效的**可发布小游戏**

---

## 你将构建什么

```
┌─────────────────────────────────────────────────────┐
│                    最终效果示意                       │
│                                                     │
│   ┌─────────┐                                       │
│   │ HUD     │  ♥♥♥  Score: 1250  🪙 5/8            │
│   └─────────┘                                       │
│                                                     │
│          🪙    🪙                                    │
│                                                     │
│     🧑 ← 玩家                                       │
│    ═══╩═════════╩═══  ← Tilemap 地形                │
│                                                     │
│           👾 ← 巡逻敌人                              │
│                                                     │
│   ════════════════════════                          │
│                    🚩 ← 终点                         │
└─────────────────────────────────────────────────────┘
```

**游戏特性清单**：

| 特性 | 说明 |
|------|------|
| 玩家移动 | 水平移动、跳跃、土狼时间、缓冲跳跃 |
| 动画状态 | Idle / Run / Jump / Fall / Die |
| 关卡地形 | Tilemap 绘制，带碰撞 |
| 金币收集 | 8 枚金币，旋转浮动，拾取音效 |
| 敌人 | 巡逻敌人，可踩头消灭，侧面碰撞致死 |
| 生命系统 | 3 条命，死亡后重生 |
| 胜利条件 | 到达终点旗帜 |
| 失败条件 | 生命耗尽 |
| UI | HUD（分数/生命/金币）、胜利/失败界面 |
| 音效 | BGM + 跳跃/拾取/死亡/通关音效 |
| 摄像机 | 平滑跟随 + 边界限制 |

---

## 知识整合表

本章是前4章知识的**集大成者**。下表展示每章知识点在本项目中的具体应用：

| 章节 | 核心知识点 | 本项目中的应用 |
|------|-----------|---------------|
| **第06章** | GameObject & Component | 所有游戏对象（Player、Enemy、Coin、Camera）的创建与组合 |
| **第06章** | Transform | 位置、旋转、缩放控制；金币浮动、敌人翻转 |
| **第06章** | Prefab | 金币预制件、敌人预制件，实例化到场景 |
| **第06章** | Tag & Layer | "Player" 标签用于碰撞识别；Layer 用于地面检测过滤 |
| **第07章** | MonoBehaviour 生命周期 | Awake → Start → Update → FixedUpdate 全流程 |
| **第07章** | 脚本通信 | GetComponent、Trigger 碰撞、单例模式 |
| **第07章** | 静态成员 | GameManager.Instance 单例访问 |
| **第08章** | Rigidbody2D | 玩家/敌人的物理运动、速度控制 |
| **第08章** | Collider2D | BoxCollider2D 碰撞体、Trigger 检测金币/终点 |
| **第08章** | Physics2D 射线 | OverlapCircle 地面检测、Raycast 边沿/墙壁检测 |
| **第08章** | Tilemap | 关卡地形绘制 |
| **第09章** | Animator 状态机 | Idle ↔ Run ↔ Jump ↔ Fall ↔ Die 动画切换 |
| **第09章** | Blend Tree | 根据水平速度混合 Idle/Run |
| **第09章** | UI 系统 | Canvas + TextMeshPro 显示 HUD |
| **第09章** | Button | 主菜单按钮、重试按钮 |
| **第09章** | AudioSource | BGM 循环播放、音效触发 |
| **第09章** | SceneManager | 场景重启、主菜单切换 |

---

## 目录

1. [Phase 1: 项目设置](#phase-1-项目设置)
2. [Phase 2: 玩家角色](#phase-2-玩家角色)
3. [Phase 3: 关卡搭建](#phase-3-关卡搭建)
4. [Phase 4: 收集系统](#phase-4-收集系统)
5. [Phase 5: 敌人系统](#phase-5-敌人系统)
6. [Phase 6: 游戏管理](#phase-6-游戏管理)
7. [Phase 7: UI 完善](#phase-7-ui-完善)
8. [Phase 8: 添加音频](#phase-8-添加音频)
9. [Phase 9: 测试调优](#phase-9-测试调优)
10. [完整代码列表](#完整代码列表)
11. [扩展方向](#扩展方向)
12. [常见错误](#常见错误)
13. [知识检查清单](#知识检查清单)

---

## Phase 1: 项目设置

### 1.1 创建项目

```
Unity Hub > New Project > 2D (URP) 或 2D Core
Project Name: PlatformerGame
```

> **推荐使用 2D Core 模板**（更轻量）。如果选择 2D URP，确保了解 URP 的 2D 渲染管线。

### 1.2 文件夹结构

```
Assets/
├── Scenes/
│   ├── MainMenu.unity      ← 主菜单场景
│   └── Level01.unity        ← 第一关
├── Scripts/
│   ├── Player/
│   │   └── PlayerController2D.cs
│   ├── Enemy/
│   │   └── PatrolEnemy.cs
│   ├── Collectibles/
│   │   └── Coin.cs
│   ├── Level/
│   │   ├── CameraFollow.cs
│   │   └── LevelGoal.cs
│   ├── Manager/
│   │   └── GameManager.cs
│   └── UI/
│       └── UIManager.cs
├── Prefabs/
│   ├── Coin.prefab
│   ├── Enemy.prefab
│   └── LevelGoal.prefab
├── Tilemaps/
│   └── TilePalette.asset
├── Sprites/
│   ├── Player/
│   ├── Enemy/
│   ├── Items/
│   └── Tiles/
├── Animations/
│   ├── Player/
│   └── Enemy/
├── Audio/
│   ├── BGM/
│   └── SFX/
└── UI/
    └── Fonts/
```

### 1.3 Layer 设置

Layer 用于物理检测过滤，**必须正确设置**：

```
Edit > Project Settings > Tags and Layers
```

| Layer 编号 | 名称 | 用途 |
|-----------|------|------|
| 6 | Ground | 地形（Tilemap） |
| 7 | Player | 玩家 |
| 8 | Enemy | 敌人 |
| 9 | Collectible | 金币等收集物 |
| 10 | Platform | 单向平台（可选） |

### 1.4 Tag 设置

```
Edit > Project Settings > Tags and Layers > Tags
```

添加以下 Tag：
- `Player` — 玩家角色
- `Enemy` — 敌人
- `Coin` — 金币（可选，也可以统一用 Collectible）
- `KillZone` — 掉落死亡区域

### 1.5 Layer 碰撞矩阵

```
Edit > Project Settings > Physics 2D > Layer Collision Matrix
```

建议配置：
- Player ↔ Ground ✅（玩家站在地面上）
- Player ↔ Enemy ✅（碰撞判定）
- Player ↔ Collectible ✅（金币拾取）
- Enemy ↔ Ground ✅（敌人巡逻在地面上）
- Enemy ↔ Enemy ❌（敌人之间不碰撞）
- Collectible ↔ Ground ❌（金币悬空，不受重力）

### 1.6 导入精灵素材

本教程使用简单的彩色方块作为占位精灵。你可以：

**方案 A：使用 Unity 内置素材**

```
右键 > 2D > Sprites > Square / Circle
```

**方案 B：使用免费素材包**

推荐资源：
- [Kenney.nl](https://kenney.nl/assets/platformer-pack-redux) — 高质量免费像素素材
- [itch.io](https://itch.io/game-assets/free/tag-2d) — 大量免费 2D 素材

**导入设置**（选中精灵 > Inspector）：

```
Sprite Mode: Single（单张）或 Multiple（图集）
Pixels Per Unit: 16（像素风格）或 100（高清风格）
Filter Mode: Point (no filter)（像素风格必须！）
Compression: None（像素风格）或 Default（高清风格）
```

### 1.7 场景列表

```
File > Build Settings > Add Open Scenes
```

确保场景顺序：
| Index | 场景 | 说明 |
|-------|------|------|
| 0 | MainMenu | 主菜单 |
| 1 | Level01 | 第一关 |

---

## Phase 2: 玩家角色

这是本项目的**核心脚本**，整合了第08章（物理）和第09章（动画）的知识。

### 2.1 创建 Player 对象

```
Hierarchy > 2D Object > Sprites > Square
Rename: Player
Tag: Player
Layer: Player
```

添加组件：
- **Rigidbody2D**：Gravity Scale = 3（重力感更好），Freeze Rotation Z = ✅
- **BoxCollider2D**：调整大小匹配精灵
- **Animator**：关联动画控制器
- **SpriteRenderer**：关联精灵图片

### 2.2 创建地面检测点

```
Player 右键 > Create Empty
Rename: GroundCheck
Position: (0, -0.5, 0)  ← 放在角色脚下
```

这个空物体的位置决定了地面检测圆的中心。

### 2.3 PlayerController2D 完整实现

> 📄 完整代码见 [`examples/PlayerController2D.cs`](examples/PlayerController2D.cs)

**核心设计思路**：

```
Update()（每帧）
├── 读取输入（Input.GetAxisRaw）
├── 地面检测（Physics2D.OverlapCircle）
├── 土狼时间计数器
├── 跳跃缓冲计数器
├── 执行跳跃（速度赋值）
├── 可变跳跃高度（松手截断）
├── 翻转朝向
└── 更新动画参数

FixedUpdate()（物理帧）
└── 水平移动（rb.velocity）
```

**关键知识点拆解**：

#### 土狼时间（Coyote Time）

```csharp
// 离开平台后，仍有短暂时间可以跳跃
// 解决"刚离开平台边缘就无法跳跃"的问题
if (isGrounded)
    coyoteTimeCounter = coyoteTime;  // 在地面时重置
else
    coyoteTimeCounter -= Time.deltaTime;  // 离开后倒计时

// 跳跃时检查：coyoteTimeCounter > 0
```

**为什么需要土狼时间？**

玩家在平台边缘时，视觉上认为自己"还在平台上"，但物理检测已经判定为"不在地面"。土狼时间给了一个宽容窗口，让游戏手感更好。

#### 缓冲跳跃（Jump Buffering）

```csharp
// 在落地前按跳跃键，落地瞬间自动跳跃
if (Input.GetButtonDown("Jump"))
    jumpBufferCounter = jumpBufferTime;  // 按下时重置
else
    jumpBufferCounter -= Time.deltaTime;  // 倒计时

// 跳跃时检查：jumpBufferCounter > 0
```

**为什么需要缓冲跳跃？**

玩家在空中提前按了跳跃键，如果没有缓冲，落地时按键已经释放，需要再按一次。缓冲跳跃让操作更流畅。

#### 可变跳跃高度

```csharp
// 松开跳跃键时，截断上升速度
if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
{
    rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
}
```

这让玩家可以通过**按键时长**控制跳跃高度：短按小跳，长按大跳。

### 2.4 动画状态机设置

```
Assets/Animations/Player > 右键 > Create > Animator Controller
命名: PlayerAnimator
```

**状态列表**：

| 状态 | 动画 | 过渡条件 |
|------|------|----------|
| Idle | 站立动画 | Speed < 0.1 && IsGrounded |
| Run | 跑步动画 | Speed > 0.1 && IsGrounded |
| Jump | 跳跃上升 | YVelocity > 0.1 && !IsGrounded |
| Fall | 下落 | YVelocity < -0.1 && !IsGrounded |
| Die | 死亡 | Trigger: Die |

**Parameters（参数）**：

| 参数名 | 类型 | 用途 |
|--------|------|------|
| Speed | Float | 水平速度绝对值 |
| IsGrounded | Bool | 是否在地面 |
| YVelocity | Float | 垂直速度 |
| Die | Trigger | 触发死亡 |

**过渡设置**（选中过渡箭头）：

```
Has Exit Time: ✗（使用条件过渡，不使用固定时间）
Settings:
  Transition Duration: 0.1s
  Transition Offset: 0
  Interruption Source: None
```

### 2.5 掉落死亡区域

在地图底部创建一个 KillZone：

```
Hierarchy > Create Empty
Rename: KillZone
Position: (地图底部)
Add Component: BoxCollider2D（勾选 Is Trigger，宽度覆盖整个地图）
Add Component: KillZone.cs（自定义脚本）
```

```csharp
using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController2D player = other.GetComponent<PlayerController2D>();
            player?.FallDeath();
        }
    }
}
```

---

## Phase 3: 关卡搭建

### 3.1 创建 Tilemap

```
Hierarchy > 2D Object > Tilemap > Rectangular
Rename: GroundTilemap
Layer: Ground
```

**自动添加的组件**：
- Grid（父物体）
- Tilemap
- TilemapRenderer
- **TilemapCollider2D**（需要手动添加！）

```
选中 GroundTilemap > Add Component > Tilemap Collider 2D
勾选 Used By Composite（如果使用 Composite Collider）
```

### 3.2 绘制地形

打开 Tile Palette：

```
Window > 2D > Tile Palette
```

**绘制流程**：
1. 创建 Palette：Tile Palette 窗口 > Create New Palette
2. 拖入精灵到 Palette
3. 选择 Paint 工具
4. 在 Scene 视图中绘制

**关卡设计建议（Level01）**：

```
关卡布局（从左到右）：

起点      金币区     敌人区     终点
  ↓         ↓          ↓        ↓
  🧑   🪙🪙🪙      👾👾      🚩
  ═══   ════    ════════════
      平台    跳台    跳台
```

设计原则：
- 起始区域简单，让玩家熟悉操作
- 中间引入金币引导路径
- 敌人出现在平坦区域，给玩家反应时间
- 终点有明显标志

### 3.3 使用 Composite Collider

如果地形有多个碰撞体拼接，使用 Composite Collider 合并：

```
GroundTilemap:
  TilemapCollider2D: Used By Composite ✅
  Add Component: Rigidbody2D (Body Type: Static)
  Add Component: CompositeCollider2D
```

**好处**：消除拼接缝隙，防止角色卡在两块地形之间。

### 3.4 单向平台（可选）

玩家可以从下方穿过、从上方站立的平台：

```
1. 创建新 Tilemap: OneWayPlatform
2. Layer: Platform
3. 添加组件: PlatformEffector2D
   - Use One Way: ✅
   - Surface Arc: 180
4. TilemapCollider2D: Used By Effector ✅
5. Player 的 BoxCollider2D: 不需要特殊设置
```

### 3.5 摄像机跟随

> 📄 完整代码见 [`examples/CameraFollow.cs`](examples/CameraFollow.cs)

```
Main Camera > Add Component > CameraFollow.cs
Target: 拖入 Player
Offset: (0, 1, -10)  ← 稍微偏上，Z=-10 在 2D 中是标准值
Smooth Speed: 8
```

**关键参数说明**：

| 参数 | 推荐值 | 说明 |
|------|--------|------|
| Offset Y | 1 | 摄像机略高于玩家，看到更多前方 |
| Offset Z | -10 | 2D 游戏标准值，太近会裁剪 |
| Smooth Speed | 5-10 | 越大跟随越紧密 |
| Use Bounds | ✅ | 防止摄像机看到地图外 |

**边界设置**（根据地图大小调整）：

```
Use Bounds: ✅
Min X: 0
Max X: 30（地图右边界）
Min Y: -2
Max Y: 10
```

---

## Phase 4: 收集系统

### 4.1 创建金币预制件

```
Hierarchy > 2D Object > Sprites > Circle
Rename: Coin
Tag: (可选) Coin
Layer: Collectible
Color: 黄色（SpriteRenderer > Color）
Scale: (0.5, 0.5, 1)  ← 稍小一点
```

添加组件：
- **CircleCollider2D**：Is Trigger ✅
- **Coin.cs** 脚本
- （可选）Animator：如果需要播放消失动画

拖入 `Assets/Prefabs/` 保存为预制件。

### 4.2 Coin 脚本

> 📄 完整代码见 [`examples/Coin.cs`](examples/Coin.cs)

**核心逻辑**：

```csharp
// 旋转动画
transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

// 上下浮动
float newY = startPosition.y + Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;

// 拾取检测（Trigger）
private void OnTriggerEnter2D(Collider2D other)
{
    if (!other.CompareTag("Player")) return;
    GameManager.Instance?.AddScore(scoreValue);
    Destroy(gameObject);
}
```

**知识点回顾**：
- `OnTriggerEnter2D`：第08章 Collider2D Trigger 模式
- `CompareTag`：第06章 Tag 系统
- `AudioSource.PlayClipAtPoint`：第09章音频播放
- `Sin` 函数：数学周期函数实现平滑浮动

### 4.3 在场景中放置金币

将 Coin 预制件拖入场景，按照设计图放置：

```
建议数量：8 枚
放置位置：
  - 平台上方悬浮（引导跳跃路径）
  - 敌人巡逻路径旁（风险与收益）
  - 隐藏角落（探索奖励）
```

### 4.4 金币计数 UI

在 GameManager 中已实现 `CoinsCollected` 和 `TotalCoins` 属性。
UI 显示在 Phase 7 中完成。

---

## Phase 5: 敌人系统

### 5.1 创建敌人预制件

```
Hierarchy > 2D Object > Sprites > Square
Rename: PatrolEnemy
Tag: Enemy
Layer: Enemy
Color: 红色
Scale: (0.8, 0.8, 1)
```

添加组件：
- **Rigidbody2D**：Gravity Scale = 3，Freeze Rotation Z ✅
- **BoxCollider2D**：调整大小
- **PatrolEnemy.cs** 脚本

### 5.2 创建检测点

```
PatrolEnemy 右键 > Create Empty (×2)
```

**EdgeCheck（边沿检测）**：
```
Rename: EdgeCheck
Position: (0.5, -0.5, 0)  ← 前方脚下
```

**WallCheck（墙壁检测）**：
```
Rename: WallCheck
Position: (0.5, 0, 0)  ← 前方中间
```

拖入脚本的对应字段。

### 5.3 PatrolEnemy 脚本

> 📄 完整代码见 [`examples/PatrolEnemy.cs`](examples/PatrolEnemy.cs)

**核心逻辑**：

```
Update() 每帧：
├── 向当前方向移动（rb.velocity）
├── 边沿检测（向下的射线）
├── 墙壁检测（向前的射线）
└── 如果无地面或碰到墙壁 → 转向

OnCollisionEnter2D():
├── 碰到 Player
│   ├── 踩头判定（玩家从上方落下 + 法线朝上）
│   │   └── 敌人死亡 + 玩家弹起 + 加分
│   └── 侧面碰撞
│       └── 玩家死亡
```

**踩头判定关键代码**：

```csharp
ContactPoint2D contact = collision.GetContact(0);
bool isStomped = collision.relativeVelocity.y < stompThreshold  // 玩家正在下落
                 && contact.normal.y > 0.5f;                     // 碰撞法线朝上
```

**物理原理**：
- `collision.relativeVelocity.y < 0`：玩家相对敌人有向下的速度（正在下落）
- `contact.normal.y > 0.5`：碰撞法线主要朝上（玩家踩在敌人顶部）

### 5.4 放置敌人

```
建议：2-3 个敌人
位置：
  - 平坦地形上（给玩家观察和反应的空间）
  - 金币路径附近（增加收集的风险）
  - 不要放在跳跃平台上方（不公平）
```

---

## Phase 6: 游戏管理

### 6.1 GameManager 单例

> 📄 完整代码见 [`examples/GameManager.cs`](examples/GameManager.cs)

**单例模式实现**：

```csharp
public static GameManager Instance { get; private set; }

private void Awake()
{
    if (Instance == null)
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);  // 跨场景持久化
    }
    else
    {
        Destroy(gameObject);  // 销毁重复实例
    }
}
```

**为什么用单例？**
- 金币、敌人、UI 都需要访问 GameManager
- 单例提供全局访问点，无需手动拖拽引用
- `DontDestroyOnLoad` 确保场景切换时不丢失状态

### 6.2 事件系统（解耦）

```csharp
// GameManager 中定义事件
public event System.Action<int> OnScoreChanged;
public event System.Action<int> OnLivesChanged;
public event System.Action<int, int> OnCoinChanged;
public event System.Action<GameState> OnStateChanged;

// UI 监听事件
GameManager.Instance.OnScoreChanged += UpdateScoreDisplay;
```

**为什么用事件而不是直接调用 UI？**
- GameManager 不需要知道 UI 的存在
- UI 可以自由订阅/取消订阅
- 多个系统可以独立响应同一事件

### 6.3 游戏状态机

```csharp
public enum GameState
{
    Playing,    // 游戏进行中
    Paused,     // 暂停
    GameOver,   // 失败
    Victory     // 胜利
}
```

状态转换：

```
Playing ──→ Paused（按 ESC）
Paused  ──→ Playing（按 ESC）
Playing ──→ GameOver（生命耗尽）
Playing ──→ Victory（到达终点）
GameOver ──→ Playing（重试）
Victory  ──→ Playing（下一关）
```

### 6.4 在场景中设置 GameManager

```
Hierarchy > Create Empty
Rename: GameManager
Add Component: GameManager.cs
```

> **注意**：不要放在 Player 或任何会被销毁的物体上！GameManager 需要跨场景存在。

---

## Phase 7: UI 完善

### 7.1 创建 HUD

```
Hierarchy > UI > Canvas
Rename: GameCanvas
```

**Canvas 设置**：
```
Canvas > Canvas Scaler:
  UI Scale Mode: Scale With Screen Size
  Reference Resolution: 1920 × 1080
  Match: 0.5
```

**HUD 布局**：

```
GameCanvas
├── TopLeft (HorizontalLayoutGroup)
│   ├── HeartIcon (Image)
│   ├── LivesText (TextMeshPro): "×3"
│   ├── CoinIcon (Image)
│   ├── CoinText (TextMeshPro): "0/8"
│   └── ScoreText (TextMeshPro): "Score: 0"
└── (后续添加 VictoryPanel / GameOverPanel)
```

### 7.2 UIManager 脚本

```csharp
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI coinText;

    [Header("面板")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // 订阅 GameManager 事件
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            GameManager.Instance.OnLivesChanged += UpdateLives;
            GameManager.Instance.OnCoinChanged  += UpdateCoins;
            GameManager.Instance.OnStateChanged += OnGameStateChanged;
        }

        // 初始化隐藏面板
        victoryPanel?.SetActive(false);
        gameOverPanel?.SetActive(false);
    }

    private void OnDestroy()
    {
        // 取消订阅（防止内存泄漏）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged -= UpdateScore;
            GameManager.Instance.OnLivesChanged -= UpdateLives;
            GameManager.Instance.OnCoinChanged  -= UpdateCoins;
            GameManager.Instance.OnStateChanged -= OnGameStateChanged;
        }
    }

    private void UpdateScore(int score) =>
        scoreText.text = $"Score: {score}";

    private void UpdateLives(int lives) =>
        livesText.text = $"×{lives}";

    private void UpdateCoins(int collected, int total) =>
        coinText.text = $"{collected}/{total}";

    private void OnGameStateChanged(GameManager.GameState state)
    {
        victoryPanel?.SetActive(state == GameManager.GameState.Victory);
        gameOverPanel?.SetActive(state == GameManager.GameState.GameOver);
    }

    // 按钮回调
    public void OnRetryButton()  => GameManager.Instance?.RestartCurrentLevel();
    public void OnNextButton()   => GameManager.Instance?.LoadNextLevel();
    public void OnMenuButton()   => GameManager.Instance?.LoadMainMenu();
}
```

### 7.3 胜利/失败面板

**VictoryPanel**：

```
GameCanvas > Panel
Rename: VictoryPanel
Anchor: Stretch-Stretch
Color: 半透明黑色 (0, 0, 0, 0.7)

VictoryPanel
├── Title (TMP): "🎉 关卡通关！"
├── ScoreText (TMP): "最终分数: XXXX"
├── NextButton (Button + TMP): "下一关"
└── MenuButton (Button + TMP): "主菜单"
```

**GameOverPanel**：

```
GameCanvas > Panel
Rename: GameOverPanel
Anchor: Stretch-Stretch
Color: 半透明黑色 (0, 0, 0, 0.7)

GameOverPanel
├── Title (TMP): "💀 游戏结束"
├── RetryButton (Button + TMP): "重试"
└── MenuButton (Button + TMP): "主菜单"
```

**按钮绑定**：

```
选中按钮 > Inspector > On Click () > + >
拖入 UIManager 对象 > 选择对应方法：
  - NextButton  → UIManager.OnNextButton
  - RetryButton → UIManager.OnRetryButton
  - MenuButton  → UIManager.OnMenuButton
```

### 7.4 主菜单场景

创建 `MainMenu.unity` 场景：

```
File > New Scene > Save as MainMenu.unity
```

**布局**：

```
Canvas
├── Title (TMP): "平台跳跃大冒险"
├── StartButton (Button + TMP): "开始游戏"
├── QuitButton (Button + TMP): "退出"
└── Background (Image): 背景图
```

**MainMenuUI 脚本**：

```csharp
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public void OnStartGame()
    {
        SceneManager.LoadScene(1);  // Level01
    }

    public void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
```

---

## Phase 8: 添加音频

### 8.1 BGM

```
Hierarchy > Create Empty
Rename: BGMManager
Add Component: AudioSource
```

**AudioSource 设置**：
```
Audio Clip: 拖入 BGM 音频文件
Loop: ✅
Play On Awake: ✅
Volume: 0.3-0.5（背景音乐不要太响）
Spatial Blend: 2D（UI 滑块拉到最左）
```

> **注意**：如果 BGMManager 需要跨场景存在，添加 `DontDestroyOnLoad`。
> 可以将 BGM AudioSource 放在 GameManager 上，或创建独立的 AudioManager。

### 8.2 音效

本项目使用的音效：

| 音效 | 触发位置 | 文件 |
|------|----------|------|
| 跳跃 | PlayerController2D.Jump() | jump.wav |
| 落地 | PlayerController2D.OnLand() | land.wav |
| 拾取金币 | Coin.OnTriggerEnter2D() | coin.wav |
| 死亡 | PlayerController2D.Die() | death.wav |
| 踩头 | PatrolEnemy.Die() | stomp.wav |
| 通关 | LevelGoal.OnTriggerEnter2D() | victory.wav |

**免费音效资源**：
- [Kenney.nl](https://kenney.nl/assets/category:Audio) — 免费音效包
- [freesound.org](https://freesound.org/) — 大量免费音效

**播放方式**：

```csharp
// 方式一：PlayClipAtPoint（简单，适合一次性音效）
AudioSource.PlayClipAtPoint(clip, position, volume);

// 方式二：AudioManager 单例（统一管理，可控制音量）
AudioManager.Instance.PlaySFX("Jump");
```

---

## Phase 9: 测试调优

### 9.1 测试清单

| # | 测试项 | 预期结果 | ✓ |
|---|--------|----------|---|
| 1 | 水平移动 | A/D 或 ←→ 控制角色左右移动 | |
| 2 | 跳跃 | 空格键跳跃，高度合理 | |
| 3 | 土狼时间 | 离开平台边缘后 0.1 秒内仍可跳跃 | |
| 4 | 缓冲跳跃 | 落地前按跳跃键，落地瞬间自动跳起 | |
| 5 | 可变跳跃 | 短按空格小跳，长按空格大跳 | |
| 6 | 翻转 | 向左走时角色朝左，向右走时朝右 | |
| 7 | 动画切换 | Idle ↔ Run ↔ Jump ↔ Fall 正确过渡 | |
| 8 | 碰撞地形 | 不会穿透地面，不会卡在墙里 | |
| 9 | 拾取金币 | 碰到金币后消失，分数增加 | |
| 10 | 金币计数 | HUD 显示 "X/8" 正确更新 | |
| 11 | 敌人巡逻 | 敌人在平台上来回巡逻，不掉落 | |
| 12 | 踩头消灭 | 从上方踩敌人，敌人死亡，玩家弹起 | |
| 13 | 碰撞死亡 | 从侧面碰到敌人，玩家死亡 | |
| 14 | 死亡重生 | 死亡后 2 秒重新加载关卡 | |
| 15 | 生命系统 | 每次死亡生命 -1，HUD 更新 | |
| 16 | 游戏结束 | 生命为 0 时显示 GameOver 面板 | |
| 17 | 到达终点 | 碰到终点旗帜，显示胜利面板 | |
| 18 | 重试按钮 | 点击重试，重新加载当前关卡 | |
| 19 | 主菜单 | 点击主菜单，回到 MainMenu 场景 | |
| 20 | BGM | 背景音乐循环播放 | |
| 21 | 掉落死亡 | 掉出地图底部，触发死亡 | |
| 22 | 摄像机 | 平滑跟随，不超出地图边界 | |

### 9.2 参数调优建议

**玩家手感**（在 Inspector 中实时调整）：

| 参数 | 默认值 | 手感偏轻 | 手感偏重 |
|------|--------|----------|----------|
| Move Speed | 7 | 5 | 10 |
| Jump Force | 14 | 10 | 18 |
| Gravity Scale | 3 | 2 | 5 |
| Coyote Time | 0.12 | 0.08 | 0.2 |
| Jump Buffer | 0.15 | 0.1 | 0.2 |

**调优原则**：
1. **先调重力**：重力越大，跳跃越"实在"，下落越快
2. **再调跳跃力**：配合重力，确保能跳到目标平台
3. **最后调土狼时间和缓冲**：这两个参数影响"手感"，根据玩家反馈微调

**敌人参数**：

| 参数 | 默认值 | 说明 |
|------|--------|------|
| Move Speed | 3 | 巡逻速度，太快玩家反应不过来 |
| Stomp Bounce Force | 12 | 踩头弹起力，应该高于普通跳跃力 |
| Stomp Threshold | -2 | 踩头判定阈值，太小会误判 |

---

## 完整代码列表

| 文件 | 说明 | 行数 |
|------|------|------|
| [`PlayerController2D.cs`](examples/PlayerController2D.cs) | 完整玩家控制器 | ~220 |
| [`Coin.cs`](examples/Coin.cs) | 金币收集物 | ~100 |
| [`PatrolEnemy.cs`](examples/PatrolEnemy.cs) | 巡逻敌人 | ~180 |
| [`GameManager.cs`](examples/GameManager.cs) | 游戏管理器单例 | ~220 |
| [`CameraFollow.cs`](examples/CameraFollow.cs) | 摄像机平滑跟随 | ~180 |
| [`LevelGoal.cs`](examples/LevelGoal.cs) | 关卡终点 | ~100 |

**本章新增脚本（教程中提及但未单独列出）**：
- `KillZone.cs` — 掉落死亡区域（~10 行）
- `UIManager.cs` — UI 管理器（~60 行）
- `MainMenuUI.cs` — 主菜单 UI（~20 行）
- `AudioManager.cs` — 音效管理器（可选，~40 行）

---

## 扩展方向

完成基础版本后，可以尝试以下扩展：

### 短期扩展（1-2 小时）

| 扩展 | 说明 | 涉及知识 |
|------|------|----------|
| 多关卡 | 创建 Level02、Level03 | SceneManager |
| 移动平台 | 左右/上下移动的平台 | Kinematic Rigidbody2D |
| 弹簧 | 踩上去弹飞的装置 | Velocity 赋值 |
| 存档点 | 关卡中的检查点 | PlayerPrefs / 事件 |
| 无敌星星 | 短暂无敌状态 | Coroutine + 状态管理 |

### 中期扩展（3-5 小时）

| 扩展 | 说明 | 涉及知识 |
|------|------|----------|
| Boss 战 | 关卡末尾的 Boss 敌人 | 状态机 + 攻击模式 |
| 技能系统 | 二段跳、冲刺、墙壁滑行 | 继承 + 多态 |
| 对话系统 | NPC 对话 | ScriptableObject + UI |
| 背包系统 | 收集道具、使用道具 | List + UI |
| 关卡编辑器 | 运行时编辑关卡 | Tilemap API |

### 长期扩展（项目级）

| 扩展 | 说明 |
|------|------|
| 多主题关卡 | 森林、沙漠、冰雪主题，不同视觉风格 |
| 成就系统 | 完成特定条件解锁成就 |
| 排行榜 | 本地或在线排行榜 |
| 移动端适配 | 触屏虚拟摇杆 + 按钮 |
| 关卡选择界面 | 解锁机制 + 星级评价 |

---

## 常见错误

### ❌ 玩家穿透地面

**原因**：Rigidbody2D 的 Collision Detection 模式不对

**解决**：
```
Player > Rigidbody2D > Collision Detection: Continuous
```

### ❌ 敌人不转向

**原因**：EdgeCheck / WallCheck 位置不对，或 Layer 设置错误

**排查**：
1. 检查 Gizmos 射线是否正确显示
2. 确认 groundLayer 设置为 Ground
3. 确认 EdgeCheck 在角色**前方脚下**

### ❌ 金币拾取不触发

**原因**：Collider 没有勾选 Is Trigger，或 Tag 不匹配

**排查**：
1. Coin 的 Collider2D：Is Trigger ✅
2. Player 的 Tag：必须是 "Player"
3. Coin 脚本中 CompareTag("Player") 大小写正确

### ❌ 踩头判定不灵敏

**原因**：stompThreshold 值太小，或碰撞法线判定太严格

**解决**：
```
Stomp Threshold: -1（增大绝对值，更容易触发）
```

### ❌ 摄像机抖动

**原因**：摄像机和 Player 在同一帧更新（Update vs LateUpdate）

**解决**：摄像机跟随必须放在 `LateUpdate` 中（代码已正确实现）。

### ❌ 游戏结束后仍可操作

**原因**：没有检查 `IsGameOver` 状态

**排查**：
- PlayerController2D.Update() 开头检查 `if (isDead) return;`
- GameManager 方法中检查 `if (IsGameOver) return;`

### ❌ 场景切换后 GameManager 消失

**原因**：没有使用 `DontDestroyOnLoad`

**排查**：GameManager.Awake() 中确保调用了 `DontDestroyOnLoad(gameObject)`

### ❌ 重复 GameManager

**原因**：场景切换后创建了新的 GameManager，但旧的还在

**排查**：Awake 中的单例检查，重复时 `Destroy(gameObject)`

---

## 知识检查清单

完成本章后，你应该能够回答以下问题：

### 概念理解

- [ ] 什么是土狼时间？为什么平台跳跃游戏需要它？
- [ ] 什么是缓冲跳跃？它解决了什么问题？
- [ ] 为什么摄像机跟随要放在 `LateUpdate` 中？
- [ ] 单例模式的优缺点是什么？
- [ ] 为什么用 C# 事件而不是直接方法调用来解耦系统？

### 代码能力

- [ ] 能否独立编写一个带有土狼时间和缓冲跳跃的角色控制器？
- [ ] 能否使用 `Physics2D.OverlapCircle` 和 `Physics2D.Raycast` 进行碰撞检测？
- [ ] 能否实现一个巡逻敌人，包含边沿检测和踩头消灭？
- [ ] 能否使用事件系统实现 GameManager ↔ UI 的解耦通信？
- [ ] 能否设置 Animator 状态机，使用 Parameters 驱动动画过渡？

### 工程能力

- [ ] 能否设计一个合理的游戏文件夹结构？
- [ ] 能否正确设置 Layer、Tag 和碰撞矩阵？
- [ ] 能否使用 Prefab 创建可复用的游戏对象？
- [ ] 能否使用 Tilemap 绘制关卡地形？
- [ ] 能否调试常见的物理碰撞问题？

### 整合能力

- [ ] 能否将前4章的知识组合成一个完整的游戏？
- [ ] 能否从零开始，独立完成一个简单的平台跳跃关卡？
- [ ] 能否在现有代码基础上添加新功能（如移动平台、新敌人类型）？

---

## 下一步

恭喜你完成了**贯穿项目的第一阶段**！

你已经掌握了：
- Unity 编辑器操作（第06章）
- C# 脚本编写（第07章）
- 2D 物理系统（第08章）
- 动画与音频（第09章）
- **完整游戏开发流程（第10章）** ← 你在这里

**接下来的方向**：

| 方向 | 推荐章节 | 说明 |
|------|----------|------|
| 3D 游戏开发 | 第11-15章 | 从 2D 过渡到 3D |
| 网络多人 | 第16-18章 | 多人游戏基础 |
| 性能优化 | 第19章 | Profiler、对象池、LOD |
| 发布上线 | 第20章 | 打包、发布到各平台 |

> **记住**：游戏开发的核心不是记住所有 API，而是**能够把想法变成可玩的作品**。你已经迈出了最重要的一步。
