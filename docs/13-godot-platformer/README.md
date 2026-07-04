# 第13章：Godot 实战 — 2D 平台跳跃（双引擎对比）

> **目标**：在 Godot 中重建第10章的 2D 平台跳跃游戏，实现**同一项目双引擎**，对比 Unity 与 Godot 的架构、代码和开发体验。
>
> **实战项目**：Godot 版 2D 平台跳跃——功能与第10章 Unity 版完全一致（玩家移动/跳跃、金币收集、巡逻敌人、UI、音效、场景切换）。
>
> **前置知识**：
> - [第10章 Unity 实战](../10-unity-platformer/) — Unity 版完整游戏（对比基准）
> - [第11章 Godot 入门](../11-godot-basics/) — 节点、场景、C# 脚本基础
> - [第12章 Godot C# 开发](../12-godot-csharp/) — 信号、物理、输入、[Export]

---

## TL;DR

> - 本章是 **Part 3 收官**——用 Godot 重建第10章 Unity 版的同一游戏，完成双引擎对比学习
> - **Player.cs**：CharacterBody2D + MoveAndSlide + IsOnFloor（对比 Unity Rigidbody2D + OverlapCircle）
> - **Coin.cs**：Area2D + BodyEntered 信号（对比 Unity OnTriggerEnter2D）
> - **PatrolEnemy.cs**：RayCast2D 节点做边沿/墙壁检测（对比 Unity Physics2D.Raycast）
> - **GameManager.cs**：Autoload 单例 + Godot Signal（对比 Unity DontDestroyOnLoad + C# event）
> - **MainScene.cs**：场景控制、胜负判定、场景切换
> - 核心差异：Godot 用**节点树 + 信号**，Unity 用**组件 + 事件**——殊途同归，各有优劣
> - 最终结论：没有"更好"，只有"更适合"——2D 独立游戏选 Godot，3D 商业项目选 Unity

---

## 你将构建什么

```
┌─────────────────────────────────────────────────────┐
│              Godot 版 — 最终效果示意                   │
│                                                     │
│   ┌─────────┐                                       │
│   │ HUD     │  ♥♥♥  Score: 1250  🪙 5/8            │
│   └─────────┘                                       │
│                                                     │
│          🪙    🪙                                    │
│                                                     │
│     🧑 ← 玩家 (CharacterBody2D)                     │
│    ═══╩═════════╩═══  ← TileMap 地形                 │
│                                                     │
│           👾 ← 巡逻敌人 (CharacterBody2D)            │
│                                                     │
│   ════════════════════════                          │
│                    🚩 ← 终点 (Area2D)                │
└─────────────────────────────────────────────────────┘
```

**功能对照表**（与第10章 Unity 版 1:1 对应）：

| 特性 | Unity 版（第10章） | Godot 版（本章） |
|------|-------------------|------------------|
| 玩家移动 | Rigidbody2D.velocity | CharacterBody2D.MoveAndSlide |
| 跳跃 | AddForce / velocity | Velocity.Y = -JumpForce |
| 土狼时间 | 手动 OverlapCircle | 手动 + IsOnFloor 辅助 |
| 地面检测 | Physics2D.OverlapCircle | IsOnFloor() 内置 |
| 翻转朝向 | SpriteRenderer.flipX | AnimatedSprite2D.FlipH |
| 金币拾取 | OnTriggerEnter2D | Area2D.BodyEntered 信号 |
| 敌人巡逻 | Physics2D.Raycast | RayCast2D 节点 |
| 踩头判定 | Collision2D.GetContact | 碰撞信号 + 速度判断 |
| 游戏管理 | MonoBehaviour 单例 | Autoload 单例 |
| UI 通信 | C# event | Godot Signal |
| 场景切换 | SceneManager | SceneTree.ChangeSceneToFile |
| 音频 | AudioSource | AudioStreamPlayer |

---

## 知识整合表

本章整合第11-12章所有 Godot 知识，应用到完整项目中：

| 章节 | 核心知识点 | 本项目中的应用 |
|------|-----------|---------------|
| **第11章** | 节点树 | Player / Enemy / Coin 的场景结构设计 |
| **第11章** | 场景实例化 | 金币预制场景、敌人预制场景 |
| **第11章** | C# 脚本基础 | 所有脚本继承 Node 派生类 |
| **第11章** | [Export] 属性 | 所有可调参数暴露到检查器 |
| **第12章** | CharacterBody2D | 玩家移动、跳跃、重力 |
| **第12章** | Area2D | 金币拾取、终点检测 |
| **第12章** | Signal 信号 | 碰撞事件、游戏状态通知 UI |
| **第12章** | 输入系统 | Input.IsActionPressed 驱动角色 |
| **第12章** | _PhysicsProcess | 物理帧中的移动和碰撞 |
| **第12章** | _Process | 动画更新、浮动效果 |
| **第12章** | PackedScene | 动态实例化金币/敌人 |
| **第12章** | 分组 Group | 金币分组统计、敌人分组管理 |
| **第12章** | TileMap | 关卡地形绘制 |

---

## Unity → Godot 概念映射表

从 Unity 迁移到 Godot 时，核心概念的对应关系：

| Unity 概念 | Godot 对应 | 说明 |
|-----------|-----------|------|
| GameObject | Node | 基本实体单元 |
| Component | Node（子节点） | Godot 用子节点代替组件 |
| Transform | Node2D.Position / Rotation | 位置和旋转 |
| Prefab | PackedScene (.tscn) | 可复用模板 |
| Scene | Scene (.tscn) | Godot 场景既是关卡也是预制件 |
| MonoBehaviour | Node 派生类 | 脚本基类 |
| Update() | _Process(double delta) | 每帧调用 |
| FixedUpdate() | _PhysicsProcess(double delta) | 物理帧调用 |
| [SerializeField] | [Export] | 暴露属性到编辑器 |
| Rigidbody2D | CharacterBody2D / RigidBody2D | 物理体 |
| Collider2D + IsTrigger | Area2D + CollisionShape2D | 触发区域 |
| Physics2D.OverlapCircle | IsOnFloor() / RayCast2D | 碰撞检测 |
| OnTriggerEnter2D | Area2D.BodyEntered 信号 | 触发事件 |
| OnCollisionEnter2D | Body 碰撞信号 | 碰撞事件 |
| Animator | AnimatedSprite2D / AnimationPlayer | 动画系统 |
| AudioSource | AudioStreamPlayer / AudioStreamPlayer2D | 音频播放 |
| Canvas (UI) | Control 节点树 | UI 系统 |
| TextMeshPro | Label | 文本显示 |
| Button (uGUI) | Button (Control) | 按钮 |
| DontDestroyOnLoad | Autoload（项目设置） | 跨场景持久化 |
| SceneManager | SceneTree.ChangeSceneToFile | 场景切换 |
| Instantiate() | PackedScene.Instantiate() | 实例化 |
| Destroy() | QueueFree() | 销毁对象 |
| Tag | Group（分组） | 标签系统 |
| Layer | Collision Layer / Mask | 碰撞过滤 |
| C# event | Godot Signal | 事件系统 |
| Awake() + Start() | _Ready() | 初始化 |
| OnEnable / OnDisable | _EnterTree / _ExitTree | 生命周期 |
| Coroutine | SceneTree.CreateTimer / Tween | 延时和动画 |
| ScriptableObject | Resource (.tres) | 数据资源 |
| FindObjectsOfType | GetTree().GetNodesInGroup() | 批量查找 |

---

## 目录

1. [Phase 1: 项目设置](#phase-1-项目设置)
2. [Phase 2: 玩家角色](#phase-2-玩家角色)
3. [Phase 3: 金币收集](#phase-3-金币收集)
4. [Phase 4: 巡逻敌人](#phase-4-巡逻敌人)
5. [Phase 5: 游戏管理](#phase-5-游戏管理)
6. [Phase 6: UI 系统](#phase-6-ui-系统)
7. [Phase 7: 场景切换](#phase-7-场景切换)
8. [Phase 8: 音频](#phase-8-音频)
9. [Unity vs Godot 完整对比](#unity-vs-godot-完整对比)
10. [何时选 Unity / 何时选 Godot](#何时选-unity--何时选-godot)
11. [扩展方向](#扩展方向)
12. [知识检查清单](#知识检查清单)

---

## Phase 1: 项目设置

### 1.1 创建 Godot 项目

```
Godot 项目管理器 > 新建项目
项目名称: PlatformerGodot
渲染器: 兼容（适合 2D）
```

> **必须使用 .NET 版本**的 Godot，否则无法使用 C#。

### 1.2 文件夹结构

```
PlatformerGodot/
├── project.godot          ← 项目配置
├── *.csproj / *.sln       ← C# 解决方案（自动生成）
│
├── Scenes/
│   ├── MainMenu.tscn      ← 主菜单场景
│   ├── Level01.tscn       ← 第一关
│   ├── Player.tscn        ← 玩家预制场景
│   ├── Coin.tscn          ← 金币预制场景
│   └── Enemy.tscn         ← 敌人预制场景
│
├── Scripts/
│   ├── Player.cs
│   ├── Coin.cs
│   ├── PatrolEnemy.cs
│   ├── GameManager.cs
│   ├── MainScene.cs
│   └── UIManager.cs
│
├── Assets/
│   ├── Sprites/
│   │   ├── Player/
│   │   ├── Enemy/
│   │   ├── Items/
│   │   └── Tiles/
│   └── Audio/
│       ├── BGM/
│       └── SFX/
│
└── Tilesets/
    └── terrain.tres        ← TileSet 资源
```

**对比 Unity**：

| 对比项 | Unity | Godot |
|--------|-------|-------|
| 项目文件 | `.unity` 项目目录 | `project.godot` 单文件 |
| 脚本项目 | 自动管理 | `.csproj` + `.sln`（自动生成） |
| 资源导入 | `.meta` 文件 | `.godot/imported/` 缓存目录 |
| 场景文件 | `.unity`（二进制） | `.tscn`（纯文本，可 Git diff） |

### 1.3 碰撞层设置

```
项目 > 项目设置 > 2D 物理 > 层
```

| Layer 编号 | 名称 | 用途 |
|-----------|------|------|
| 1 | Ground | 地形（TileMap） |
| 2 | Player | 玩家 |
| 3 | Enemy | 敌人 |
| 4 | Collectible | 金币等收集物 |
| 5 | KillZone | 掉落死亡区域 |

**设置碰撞矩阵**（在项目设置 > 2D 物理中）：

- Player (2) ↔ Ground (1) ✅
- Player (2) ↔ Enemy (3) ✅
- Player (2) ↔ Collectible (4) ✅（Area2D 检测）
- Enemy (3) ↔ Ground (1) ✅
- Enemy (3) ↔ Enemy (3) ❌
- Collectible (4) ↔ Ground (1) ❌

> **对比 Unity**：Unity 在 Edit > Project Settings > Physics 2D 中设置 Layer Collision Matrix。Godot 的碰撞层/掩码设置在每个节点的 CollisionLayer / CollisionMask 属性中，更灵活。

### 1.4 输入映射

```
项目 > 项目设置 > 输入映射
```

| 动作名称 | 键盘绑定 | 说明 |
|----------|----------|------|
| `move_left` | A, Left Arrow | 左移 |
| `move_right` | D, Right Arrow | 右移 |
| `jump` | Space | 跳跃 |
| `pause` | Escape | 暂停 |
| `interact` | E | 交互（扩展用） |

### 1.5 Autoload 注册（GameManager）

```
项目 > 项目设置 > Autoload
```

| 名称 | 路径 | 启用 |
|------|------|------|
| GameManager | `res://Scripts/GameManager.cs` | ✅ |

> **对比 Unity**：Unity 用 `DontDestroyOnLoad` 实现跨场景单例。Godot 用 **Autoload**——在项目设置中注册的节点会自动加载到场景树根部，天然跨场景，比 Unity 的方案更优雅。

### 1.6 TileMap 地形设置

**步骤 1：创建 TileSet 资源**

```
文件系统 > 右键 > 新建 > TileSet
命名: terrain.tres
```

**步骤 2：添加 TileSet 纹理**

```
选中 terrain.tres > 检查器 > 添加纹理
拖入地形精灵图
```

**步骤 3：创建 TileMap 节点**

```
场景树 > 添加节点 > TileMap
TileSet: 拖入 terrain.tres
Layer > Collision Layer: 1 (Ground)
```

**步骤 4：绘制地形**

切换到 2D 视图，选中 TileMap 节点，在底部 TileMap 面板中选择图块绘制。

**对比 Unity**：

| 对比项 | Unity Tilemap | Godot TileMap |
|--------|--------------|---------------|
| 创建方式 | Hierarchy > 2D > Tilemap | 添加 TileMap 节点 |
| 调色板 | Tile Palette 窗口 | 底部 TileMap 面板 |
| 碰撞 | TilemapCollider2D | TileSet 中配置物理层 |
| 合并碰撞 | CompositeCollider2D | TileSet 碰撞自动合并 |
| 坐标系 | Y 轴向上 | Y 轴向下 |

---

## Phase 2: 玩家角色

### 2.1 创建 Player 场景

```
场景面板 > 新建场景 > CharacterBody2D（根节点）
重命名: Player
```

节点结构：

```
Player (CharacterBody2D)
├── AnimatedSprite2D      ← 动画精灵
├── CollisionShape2D      ← 碰撞形状（Rectangle）
└── Camera2D              ← 摄像机（跟随玩家）
```

**节点配置**：

| 节点 | 关键属性 | 说明 |
|------|----------|------|
| Player | Collision Layer: 2 (Player) | 玩家层 |
| Player | Collision Mask: 1,3 (Ground, Enemy) | 检测地面和敌人 |
| CollisionShape2D | Shape: RectangleShape2D | 调整大小匹配精灵 |
| Camera2D | Enabled: ✅ | 作为玩家子节点自动跟随 |
| Camera2D | Zoom: (2, 2) | 适当缩放 |

### 2.2 Player.cs 完整实现

> 📄 完整代码见 [`examples/Player.cs`](examples/Player.cs)

**与 Unity 版的核心差异**：

```csharp
// ═══════════════════════════════════════════
//  Unity 版 (第10章 PlayerController2D.cs)
// ═══════════════════════════════════════════
// 基类: MonoBehaviour
// 地面检测: Physics2D.OverlapCircle(groundCheck.position, radius, layer)
// 移动: rb.velocity = new Vector2(input * speed, rb.velocity.y)
// 跳跃: rb.velocity = new Vector2(rb.velocity.x, jumpForce)
// 动画: animator.SetFloat("Speed", value)
// 翻转: spriteRenderer.flipX = true
// 销毁: Destroy(gameObject)

// ═══════════════════════════════════════════
//  Godot 版 (本章 Player.cs)
// ═══════════════════════════════════════════
// 基类: CharacterBody2D
// 地面检测: IsOnFloor()（内置！无需射线）
// 移动: Velocity = new Vector2(input * speed, Velocity.Y); MoveAndSlide();
// 跳跃: Velocity = new Vector2(Velocity.X, -JumpForce);
// 动画: _animatedSprite.Play("run")
// 翻转: _animatedSprite.FlipH = true
// 销毁: QueueFree()
```

**关键差异详解**：

#### 地面检测

```csharp
// ── Unity（需要手动射线检测）──
isGrounded = Physics2D.OverlapCircle(
    groundCheck.position, groundCheckRadius, groundLayer
);

// ── Godot（内置方法，一行搞定）──
bool grounded = IsOnFloor();
```

> **Godot 优势**：`CharacterBody2D.IsOnFloor()` 是引擎内置的，基于上一帧的 `MoveAndSlide()` 结果判断，无需额外的射线检测。但注意：它只在调用 `MoveAndSlide()` 后才有效。

#### 移动方式

```csharp
// ── Unity（修改 Rigidbody2D 速度）──
rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);

// ── Godot（修改 Velocity 属性 + 调用 MoveAndSlide）──
Velocity = new Vector2(direction * Speed, Velocity.Y);
MoveAndSlide();  // 必须调用！
```

> **关键区别**：Unity 的 `Rigidbody2D` 是独立组件，修改 `velocity` 后物理引擎自动处理移动。Godot 的 `CharacterBody2D` 需要手动调用 `MoveAndSlide()` 才会移动。

#### 动画系统

```csharp
// ── Unity（Animator 状态机 + 参数）──
animator.SetFloat(AnimSpeed, Mathf.Abs(horizontalInput));
animator.SetBool(AnimIsGrounded, isGrounded);
animator.SetFloat(AnimYVelocity, rb.velocity.y);
// Animator Controller 在编辑器中配置状态和过渡

// ── Godot（直接播放动画名）──
_animatedSprite.Play("idle");   // 或 "run", "jump", "fall"
_animatedSprite.FlipH = velocity.X < 0;
// SpriteFrames 在编辑器中配置帧序列
```

> **对比**：Unity 的 Animator 是一个完整的状态机，支持 Blend Tree、过渡条件、参数驱动。Godot 的 AnimatedSprite2D 更简单直接——直接播放动画名，适合简单场景。复杂动画可用 AnimationPlayer。

### 2.3 土狼时间实现

Godot 版的土狼时间实现与 Unity 版逻辑完全一致，只是 API 不同：

```csharp
// 每帧更新土狼时间
if (IsOnFloor())
{
    _coyoteTimer = CoyoteTime;
}
else
{
    _coyoteTimer -= (float)delta;
}

// 跳跃条件：在地面 或 土狼时间内
bool canJump = IsOnFloor() || _coyoteTimer > 0;
```

### 2.4 可变跳跃高度

```csharp
// 松开跳跃键时截断上升速度
if (Input.IsActionJustReleased("jump") && Velocity.Y < 0)
{
    Velocity = new Vector2(Velocity.X, Velocity.Y * JumpCutMultiplier);
}
```

与 Unity 版完全相同的逻辑，只是输入 API 不同：`Input.GetButtonUp("Jump")` → `Input.IsActionJustReleased("jump")`。

### 2.5 保存为预制场景

```
选中 Player 根节点 > 场景 > 保存场景为
路径: res://Scenes/Player.tscn
```

> **对比 Unity Prefab**：Godot 的 `.tscn` 文件既是场景也是预制件。拖入其他场景即可实例化，修改 Player.tscn 会自动更新所有实例——与 Unity Prefab 行为一致。

---

## Phase 3: 金币收集

### 3.1 创建 Coin 场景

```
Coin (Area2D)
├── AnimatedSprite2D      ← 金币精灵（可选旋转动画）
├── CollisionShape2D      ← 碰撞形状（Circle）
└── AudioStreamPlayer     ← 拾取音效
```

**节点配置**：

| 节点 | 关键属性 | 说明 |
|------|----------|------|
| Coin (Area2D) | Collision Layer: 4 (Collectible) | 金币层 |
| Coin (Area2D) | Collision Mask: 2 (Player) | 只检测玩家 |
| CollisionShape2D | Shape: CircleShape2D | 圆形碰撞 |

### 3.2 Coin.cs 完整实现

> 📄 完整代码见 [`examples/Coin.cs`](examples/Coin.cs)

**核心对比**：

```csharp
// ═══ Unity 版 ═══
// 检测: OnTriggerEnter2D(Collider2D other)
// 判断: other.CompareTag("Player")
// 加分: GameManager.Instance.AddScore(value)
// 销毁: Destroy(gameObject)

// ═══ Godot 版 ═══
// 检测: BodyEntered += OnBodyEntered  (信号连接)
// 判断: body.IsInGroup("player") 或 body is Player
// 加分: GameManager.Instance.AddScore(value)
// 销毁: QueueFree()
```

**信号连接方式**：

```csharp
public override void _Ready()
{
    // 方式一：C# 事件语法（推荐）
    BodyEntered += OnBodyEntered;

    // 方式二：Connect 方法（原始方式）
    // Connect("body_entered", new Callable(this, nameof(OnBodyEntered)));
}

private void OnBodyEntered(Node2D body)
{
    if (body.IsInGroup("player"))
    {
        GameManager.Instance?.AddScore(_scoreValue);
        QueueFree();
    }
}
```

> **对比 Unity**：Unity 用 `OnTriggerEnter2D(Collider2D other)` 回调方法，需要 Collider 设置为 IsTrigger。Godot 用 `Area2D.BodyEntered` 信号，更显式——你在 `_Ready` 中明确连接信号，代码可读性更好。

### 3.3 浮动和旋转动画

```csharp
public override void _Process(double delta)
{
    // 上下浮动（与 Unity 版相同逻辑）
    _time += (float)delta;
    float newY = _startPosition.Y + Mathf.Sin(_time * BobFrequency) * BobAmplitude;
    Position = new Vector2(Position.X, newY);
}
```

> **注意**：Godot 的 `Position` 是相对于父节点的局部坐标。如果 Coin 没有父节点偏移，与 Unity 的 `transform.position` 行为一致。

### 3.4 分组管理

将所有金币添加到 `"coins"` 分组：

```csharp
public override void _Ready()
{
    AddToGroup("coins");
    // ...
}
```

统计金币总数：

```csharp
// Godot 方式
int totalCoins = GetTree().GetNodesInGroup("coins").Count;

// Unity 对比：FindObjectsOfType<Coin>().Length
```

---

## Phase 4: 巡逻敌人

### 4.1 创建 Enemy 场景

```
Enemy (CharacterBody2D)
├── AnimatedSprite2D
├── CollisionShape2D
├── EdgeCheck (RayCast2D)      ← 边沿检测
└── WallCheck (RayCast2D)      ← 墙壁检测
```

**RayCast2D 配置**：

| 节点 | Target Position | Collision Mask | 说明 |
|------|----------------|----------------|------|
| EdgeCheck | (24, 32) | Ground (1) | 向前下方检测地面 |
| WallCheck | (16, 0) | Ground (1) | 向前方检测墙壁 |

> **关键差异**：Unity 版用 `Physics2D.Raycast()` 代码射线。Godot 版用 **RayCast2D 节点**——在编辑器中可视化配置射线方向和长度，代码更简洁，调试更直观。

### 4.2 PatrolEnemy.cs 完整实现

> 📄 完整代码见 [`examples/PatrolEnemy.cs`](examples/PatrolEnemy.cs)

**核心对比**：

```csharp
// ═══ Unity 版（代码射线）═══
RaycastHit2D edgeHit = Physics2D.Raycast(
    edgeCheck.position, Vector2.down, edgeCheckDistance, groundLayer
);
if (edgeHit.collider == null) Flip();

// ═══ Godot 版（RayCast2D 节点）═══
// EdgeCheck 是 RayCast2D 节点，在编辑器中配置方向和长度
if (!_edgeCheck.IsColliding()) Flip();
```

> **Godot 优势**：RayCast2D 节点在编辑器中可视化显示射线，可以实时看到检测范围。代码只需 `IsColliding()` 一行。Unity 需要在 `OnDrawGizmosSelected` 中手动绘制射线。

### 4.3 踩头判定

```csharp
// ═══ Unity 版 ═══
ContactPoint2D contact = collision.GetContact(0);
bool isStomped = collision.relativeVelocity.y < stompThreshold
                 && contact.normal.y > 0.5f;

// ═══ Godot 版 ═══
// 简化判定：检查玩家 Y 速度（正在下落）+ 玩家在敌人上方
bool isStomped = playerVelocity.Y > 0  // Godot Y 轴向下，正值 = 下落
                 && player.GlobalPosition.Y < GlobalPosition.Y - 8;
```

> **注意 Y 轴方向**：Godot 2D 的 Y 轴**向下为正**，所以"下落"时 `Velocity.Y > 0`。Unity 2D 的 Y 轴向上为正，"下落"时 `velocity.y < 0`。这是迁移时最容易出错的地方！

### 4.4 转向逻辑

```csharp
private void Flip()
{
    _moveDirection *= -1;
    _animatedSprite.FlipH = _moveDirection < 0;

    // 翻转 RayCast2D 方向
    var edgePos = _edgeCheck.Position;
    edgePos.X = Mathf.Abs(edgePos.X) * _moveDirection;
    _edgeCheck.Position = edgePos;

    var wallPos = _wallCheck.Position;
    wallPos.X = Mathf.Abs(wallPos.X) * _moveDirection;
    _wallCheck.Position = wallPos;
}
```

---

## Phase 5: 游戏管理

### 5.1 Autoload 单例

> 📄 完整代码见 [`examples/GameManager.cs`](examples/GameManager.cs)

**Godot 的 Autoload 机制**：

```
项目 > 项目设置 > Autoload
名称: GameManager
路径: res://Scripts/GameManager.cs
启用: ✅
```

注册后，GameManager 会自动出现在场景树根部：

```
SceneTree
└── Root
    ├── GameManager (Autoload)  ← 自动加载，跨场景存在
    ├── Level01 (当前场景)
    │   ├── Player
    │   ├── Enemy
    │   └── TileMap
    └── ...
```

**对比 Unity**：

```csharp
// ═══ Unity 版 ═══
// 需要手动实现单例 + DontDestroyOnLoad
public static GameManager Instance { get; private set; }
private void Awake()
{
    if (Instance == null)
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    else Destroy(gameObject);
}

// ═══ Godot 版 ═══
// Autoload 自动处理！只需在项目设置中注册
// 脚本中直接用静态引用
public static GameManager Instance { get; private set; }
public override void _Ready()
{
    Instance = this;
    // 不需要 DontDestroyOnLoad，Autoload 天然跨场景
}
```

> **Godot 优势**：Autoload 比 Unity 的 DontDestroyOnLoad 方案更简洁、更不容易出错。不需要手动处理"重复实例销毁"的逻辑。

### 5.2 游戏状态机

```csharp
public enum GameState
{
    Playing,
    Paused,
    GameOver,
    Victory
}
```

状态转换与 Unity 版完全一致：

```
Playing ──→ Paused（按 ESC）
Paused  ──→ Playing（按 ESC）
Playing ──→ GameOver（生命耗尽）
Playing ──→ Victory（到达终点）
GameOver ──→ Playing（重试）
```

### 5.3 事件系统（Signal）

```csharp
// ═══ Unity 版（C# event）═══
public event System.Action<int> OnScoreChanged;
public event System.Action<int> OnLivesChanged;
OnScoreChanged?.Invoke(Score);

// ═══ Godot 版（Signal）═══
[Signal]
public delegate void ScoreChangedEventHandler(int newScore);
EmitSignal(SignalName.ScoreChanged, _score);
```

**UI 连接方式**：

```csharp
// Unity: GameManager.Instance.OnScoreChanged += UpdateScore;
// Godot: GameManager.Instance.ScoreChanged += OnScoreChanged;
```

> **对比**：两者都是观察者模式，语法几乎相同。Godot Signal 需要 `[Signal]` 特性和 `EmitSignal`，C# event 更简洁。但 Godot Signal 可以在编辑器中可视化连接，这是优势。

### 5.4 暂停功能

```csharp
// ═══ Unity ═══
Time.timeScale = 0f;  // 暂停
Time.timeScale = 1f;  // 恢复

// ═══ Godot ═══
GetTree().Paused = true;   // 暂停
GetTree().Paused = false;  // 恢复
// 需要设置节点的 ProcessMode 为 Always 才能在暂停时响应输入
```

---

## Phase 6: UI 系统

### 6.1 创建 HUD

```
场景中添加 CanvasLayer 节点
└── HUD (VBoxContainer)
    ├── LivesLabel (Label)
    ├── ScoreLabel (Label)
    └── CoinLabel (Label)
```

**对比 Unity UI**：

| 对比项 | Unity uGUI | Godot Control |
|--------|-----------|---------------|
| 根节点 | Canvas | CanvasLayer |
| 布局 | RectTransform + Anchor | Control + Anchors |
| 文本 | TextMeshProUGUI | Label |
| 按钮 | Button (uGUI) | Button (Control) |
| 面板 | Panel | PanelContainer |
| 自适应 | Canvas Scaler | Anchors + Size Flags |

### 6.2 UIManager 脚本

```csharp
using Godot;

public partial class UIManager : CanvasLayer
{
    private Label _livesLabel;
    private Label _scoreLabel;
    private Label _coinLabel;
    private PanelContainer _victoryPanel;
    private PanelContainer _gameOverPanel;

    public override void _Ready()
    {
        _livesLabel = GetNode<Label>("HUD/LivesLabel");
        _scoreLabel = GetNode<Label>("HUD/ScoreLabel");
        _coinLabel = GetNode<Label>("HUD/CoinLabel");
        _victoryPanel = GetNode<PanelContainer>("VictoryPanel");
        _gameOverPanel = GetNode<PanelContainer>("GameOverPanel");

        // 隐藏面板
        _victoryPanel.Visible = false;
        _gameOverPanel.Visible = false;

        // 连接 GameManager 信号
        var gm = GameManager.Instance;
        if (gm != null)
        {
            gm.ScoreChanged += OnScoreChanged;
            gm.LivesChanged += OnLivesChanged;
            gm.CoinChanged += OnCoinChanged;
            gm.StateChanged += OnStateChanged;
        }
    }

    private void OnScoreChanged(int score) =>
        _scoreLabel.Text = $"Score: {score}";

    private void OnLivesChanged(int lives) =>
        _livesLabel.Text = $"Lives: {new string('♥', lives)}";

    private void OnCoinChanged(int collected, int total) =>
        _coinLabel.Text = $"Coins: {collected}/{total}";

    private void OnStateChanged(GameManager.GameState state)
    {
        _victoryPanel.Visible = state == GameManager.GameState.Victory;
        _gameOverPanel.Visible = state == GameManager.GameState.GameOver;
    }
}
```

### 6.3 胜利/失败面板

**VictoryPanel 布局**：

```
VictoryPanel (PanelContainer)
└── VBox
    ├── Title (Label): "🎉 关卡通关！"
    ├── ScoreLabel (Label): "最终分数: XXXX"
    ├── HBox
    │   ├── NextButton (Button): "下一关"
    │   └── MenuButton (Button): "主菜单"
```

**按钮连接**（在代码中）：

```csharp
public override void _Ready()
{
    var nextBtn = GetNode<Button>("VictoryPanel/VBox/HBox/NextButton");
    nextBtn.Pressed += OnNextButton;
}

private void OnNextButton()
{
    GetTree().ChangeSceneToFile("res://Scenes/Level02.tscn");
}
```

> **对比 Unity**：Unity 的按钮用 `onClick.AddListener()` 或 Inspector 拖拽。Godot 用 `Pressed += handler` 信号连接，代码更清晰。

---

## Phase 7: 场景切换

### 7.1 场景切换方式

```csharp
// ═══ Unity ═══
SceneManager.LoadScene("Level01");
SceneManager.LoadScene(0);  // 按 Build Index

// ═══ Godot ═══
GetTree().ChangeSceneToFile("res://Scenes/Level01.tscn");
// Godot 没有 Build Index，直接用文件路径
```

### 7.2 主菜单场景

> 📄 完整代码见 [`examples/MainScene.cs`](examples/MainScene.cs)

```
MainMenu (Control)
├── Title (Label): "平台跳跃大冒险"
├── StartButton (Button): "开始游戏"
├── QuitButton (Button): "退出"
└── Background (TextureRect)
```

### 7.3 关卡场景结构

```
Level01 (Node2D)
├── TileMap              ← 地形
├── Player               ← 实例化 Player.tscn
├── Enemies (Node2D)     ← 容器
│   ├── Enemy1           ← 实例化 Enemy.tscn
│   └── Enemy2
├── Coins (Node2D)       ← 容器
│   ├── Coin1 ~ Coin8    ← 实例化 Coin.tscn
├── KillZone (Area2D)    ← 掉落死亡区域
├── LevelGoal (Area2D)   ← 终点
├── CanvasLayer          ← UI 层
│   └── UIManager
└── BGM (AudioStreamPlayer) ← 背景音乐
```

### 7.4 MainScene.cs 场景控制器

> 📄 完整代码见 [`examples/MainScene.cs`](examples/MainScene.cs)

负责关卡场景的初始化、胜负监听、重启等逻辑。

---

## Phase 8: 音频

### 8.1 BGM（背景音乐）

```
场景中添加 AudioStreamPlayer 节点
├── Stream: 拖入 BGM 音频文件
├── Autoplay: ✅
├── Volume: -10 dB（不要太响）
└── Bus: Music（可选，需要在 Audio Bus 中创建）
```

**跨场景持续播放**：

在 Autoload 中创建 AudioManager，或在 GameManager 中管理：

```csharp
// GameManager 中
private AudioStreamPlayer _bgm;

public override void _Ready()
{
    _bgm = GetNode<AudioStreamPlayer>("BGM");
    _bgm.Finished += () => _bgm.Play();  // 循环播放
}
```

### 8.2 音效

| 音效 | 触发位置 | Godot 实现 |
|------|----------|-----------|
| 跳跃 | Player.Jump() | AudioStreamPlayer.Play() |
| 金币拾取 | Coin.OnBodyEntered | AudioStreamPlayer.Play() |
| 死亡 | Player.Die() | AudioStreamPlayer.Play() |
| 踩头 | PatrolEnemy.Die() | AudioStreamPlayer.Play() |
| 通关 | LevelGoal 检测 | AudioStreamPlayer.Play() |

```csharp
// 播放音效
_jumpSound.Play();

// 或者全局播放（不在场景树中的音频）
var player = new AudioStreamPlayer();
player.Stream = GD.Load<AudioStream>("res://Assets/Audio/SFX/jump.wav");
GetTree().Root.AddChild(player);
player.Play();
player.Finished += player.QueueFree;
```

> **对比 Unity**：Unity 用 `AudioSource.PlayClipAtPoint()` 在世界坐标播放一次性音效。Godot 没有完全对等的方法，需要创建 AudioStreamPlayer 节点。但可以封装一个工具方法。

---

## Unity vs Godot 完整对比

### 实现差异逐项对比

#### Player（玩家控制器）

| 功能 | Unity 实现 | Godot 实现 | 差异说明 |
|------|-----------|-----------|---------|
| 基类 | `MonoBehaviour` | `CharacterBody2D` | Godot 节点自带物理能力 |
| 移动 | `rb.velocity = x` | `Velocity = x; MoveAndSlide()` | Godot 需要显式调用移动 |
| 地面检测 | `Physics2D.OverlapCircle` | `IsOnFloor()` | Godot 内置，更简洁 |
| 重力 | `Rigidbody2D.gravityScale` | 手动 `Gravity * delta` | Godot 需要自己计算 |
| 跳跃 | `rb.velocity.y = force` | `Velocity.Y = -force` | Y 轴方向相反 |
| 动画 | `Animator.SetTrigger` | `AnimatedSprite2D.Play` | Godot 更直接 |
| 翻转 | `SpriteRenderer.flipX` | `AnimatedSprite2D.FlipH` | 几乎相同 |
| 销毁 | `Destroy(gameObject)` | `QueueFree()` | Godot 延迟到帧末 |

#### Coin（金币）

| 功能 | Unity 实现 | Godot 实现 | 差异说明 |
|------|-----------|-----------|---------|
| 触发检测 | `OnTriggerEnter2D` | `BodyEntered` 信号 | Godot 需要显式连接信号 |
| 判断玩家 | `CompareTag("Player")` | `IsInGroup("player")` | Tag vs Group |
| 浮动 | `Mathf.Sin(Time.time)` | `Mathf.Sin(_time)` | 相同数学逻辑 |
| 销毁 | `Destroy(gameObject)` | `QueueFree()` | 延迟销毁 |

#### PatrolEnemy（巡逻敌人）

| 功能 | Unity 实现 | Godot 实现 | 差异说明 |
|------|-----------|-----------|---------|
| 巡逻 | `rb.velocity` | `Velocity + MoveAndSlide` | 与玩家移动方式一致 |
| 边沿检测 | `Physics2D.Raycast` | `RayCast2D.IsColliding()` | Godot 用节点，更可视化 |
| 踩头判定 | `GetContact(0).normal` | 位置 + 速度判断 | Unity 更精确 |
| 转向 | `spriteRenderer.flipX` | `_animatedSprite.FlipH` | 相同逻辑 |

#### GameManager（游戏管理）

| 功能 | Unity 实现 | Godot 实现 | 差异说明 |
|------|-----------|-----------|---------|
| 单例 | `DontDestroyOnLoad` | Autoload | Godot 更优雅 |
| 事件 | `C# event Action<T>` | `[Signal] delegate` | 语法相似 |
| 暂停 | `Time.timeScale = 0` | `GetTree().Paused = true` | Godot 需要配置 ProcessMode |
| 场景切换 | `SceneManager.LoadScene` | `ChangeSceneToFile` | Godot 用路径，Unity 用名称/索引 |

### 开发体验差异

| 维度 | Unity | Godot | 评语 |
|------|-------|-------|------|
| **编辑器启动** | 慢（10-30 秒） | 快（2-5 秒） | Godot 明显更快 |
| **项目大小** | 大（数百 MB 起步） | 小（几 MB） | Godot 极其轻量 |
| **2D 坐标** | Y 轴向上 | Y 轴向下 | 需要适应 |
| **文档质量** | 优秀，示例多 | 良好，持续改善 | Unity 生态更成熟 |
| **社区资源** | 极其丰富 | 快速增长 | Unity 资产商店无可匹敌 |
| **C# 支持** | 原生，深度集成 | .NET 版本，良好 | 两者都很好 |
| **调试** | VS/Rider 集成好 | 需要配置 | Unity 稍方便 |
| **场景文件** | 二进制，Git 不友好 | 纯文本，Git 友好 | Godot 优势明显 |
| **物理精度** | PhysX（精确） | Godot Physics（够用） | Unity 更适合物理密集型 |
| **2D 性能** | 良好 | 优秀 | Godot 2D 引擎独立优化 |
| **3D 性能** | 优秀 | 良好 | Unity 3D 更成熟 |
| **跨平台导出** | 优秀 | 良好 | Unity 平台覆盖更广 |

### 代码量对比

| 脚本 | Unity 行数 | Godot 行数 | 差异 |
|------|-----------|-----------|------|
| Player | ~290 | ~280 | 基本持平 |
| Coin | ~125 | ~110 | Godot 稍少（信号更简洁） |
| PatrolEnemy | ~250 | ~230 | Godot 稍少（RayCast2D 节点） |
| GameManager | ~330 | ~300 | Godot 少（Autoload 省代码） |
| **总计** | ~995 | ~920 | Godot 约少 7% |

---

## 何时选 Unity / 何时选 Godot

### 选 Unity 的场景

| 场景 | 原因 |
|------|------|
| **3D 游戏** | Unity 的 3D 渲染管线（URP/HDRP）更成熟 |
| **大型商业项目** | Unity 的资产商店、插件生态更丰富 |
| **主机/移动发行** | Unity 的平台导出更稳定，支持更广 |
| **团队协作** | Unity 的团队工具和版本控制集成更好 |
| **AR/VR** | Unity 的 XR 支持更完善 |
| **已有 Unity 经验** | 沉没成本，切换成本高 |

### 选 Godot 的场景

| 场景 | 原因 |
|------|------|
| **2D 游戏** | Godot 的 2D 引擎独立优化，性能更好 |
| **独立游戏** | 轻量、免费、无抽成 |
| **开源项目** | MIT 许可证，完全自由 |
| **快速原型** | 编辑器秒开，迭代极快 |
| **学习游戏开发** | 免费、轻量、社区友好 |
| **预算有限** | 完全免费，无隐藏成本 |
| **Git 工作流** | 场景文件纯文本，diff 友好 |

### 一句话建议

> **做 2D 独立游戏？选 Godot。做 3D 商业游戏？选 Unity。都不确定？两个都试试——本教程的双引擎学习已经让你具备了这个能力。**

---

## 扩展方向

### 短期扩展（1-2 小时）

| 扩展 | 说明 | 涉及知识 |
|------|------|----------|
| 多关卡 | 创建 Level02、Level03 | SceneTree.ChangeSceneToFile |
| 移动平台 | AnimatableBody2D | 路径跟随 |
| 弹簧 | Area2D + 速度覆盖 | 信号 + 物理 |
| 存档点 | Checkpoint 系统 | 分组 + 文件 I/O |
| 无敌状态 | Timer + 碰撞过滤 | Timer 节点 |

### 中期扩展（3-5 小时）

| 扩展 | 说明 | 涉及知识 |
|------|------|----------|
| Boss 战 | 多阶段 Boss | 状态机 + 信号 |
| 技能系统 | 二段跳、冲刺 | 继承 + 多态 |
| 粒子特效 | 跳跃尘土、金币闪光 | GPUParticles2D |
| 视差背景 | 多层滚动背景 | Parallax2D |
| 关卡过渡 | 淡入淡出 | Tween + CanvasModulate |

### Godot 独有扩展

| 扩展 | 说明 | Godot 优势 |
|------|------|-----------|
| GDExtension | C++ 性能关键代码 | Godot 独有的原生扩展机制 |
| 自定义编辑器插件 | Inspector 面板、工具 | GDScript 编写，热重载 |
| 导出模板 | 自定义导出配置 | 比 Unity 的 Build Settings 更灵活 |

---

## 知识检查清单

完成本章后，你应该能够回答以下问题：

### 双引擎对比

- [ ] Unity 的 Rigidbody2D 和 Godot 的 CharacterBody2D 有什么区别？
- [ ] Unity 的 Prefab 和 Godot 的 PackedScene 有什么对应关系？
- [ ] Unity 的 DontDestroyOnLoad 和 Godot 的 Autoload 哪个更好用？为什么？
- [ ] Unity 的 C# event 和 Godot 的 Signal 各有什么优缺点？
- [ ] Godot 的 2D 坐标系和 Unity 有什么不同？这会影响什么？

### Godot 实战能力

- [ ] 能否在 Godot 中从零搭建一个完整的 2D 平台跳跃关卡？
- [ ] 能否使用 CharacterBody2D 实现带土狼时间和缓冲跳跃的角色控制器？
- [ ] 能否使用 Area2D + Signal 实现金币收集系统？
- [ ] 能否使用 RayCast2D 实现敌人巡逻的边沿/墙壁检测？
- [ ] 能否使用 Autoload 创建跨场景的游戏管理单例？
- [ ] 能否使用 Control 节点树搭建 HUD 和菜单 UI？

### 架构理解

- [ ] 为什么 Godot 的节点树比 Unity 的组件系统更"层级化"？
- [ ] 什么时候应该用 CharacterBody2D，什么时候用 RigidBody2D？
- [ ] Autoload 节点在场景树中的位置是哪里？
- [ ] Godot 的 CollisionLayer 和 CollisionMask 如何配合工作？

### 工程能力

- [ ] 能否设计一个合理的 Godot 项目文件夹结构？
- [ ] 能否正确配置输入映射（Input Map）？
- [ ] 能否在两个引擎之间迁移同一个游戏的逻辑？
- [ ] 能否根据项目需求选择合适的引擎？

---

## 完整代码列表

| 文件 | 说明 | 对应 Unity 文件 |
|------|------|----------------|
| [`Player.cs`](examples/Player.cs) | 玩家控制器 | PlayerController2D.cs |
| [`Coin.cs`](examples/Coin.cs) | 金币收集物 | Coin.cs |
| [`PatrolEnemy.cs`](examples/PatrolEnemy.cs) | 巡逻敌人 | PatrolEnemy.cs |
| [`GameManager.cs`](examples/GameManager.cs) | 游戏管理器单例 | GameManager.cs |
| [`MainScene.cs`](examples/MainScene.cs) | 主场景控制器 | — |
| [`unity-vs-godot.md`](examples/unity-vs-godot.md) | 两引擎逐项对比 | — |

---

## 下一步

恭喜你完成了 **Part 3: Godot 开发** 和 **双引擎对比学习**！

你已经掌握了：
- Godot 编辑器操作（第11章）
- Godot + C# 开发（第12章）
- **同一项目双引擎实现（第13章）** ← 你在这里

**接下来的方向**：

| 方向 | 推荐 | 说明 |
|------|------|------|
| 毕业项目 | 第14章 | 选一个引擎，完善游戏并发布到 itch.io |
| 深入 Unity | 官方教程 | 3D、Shader Graph、多人网络 |
| 深入 Godot | 官方文档 | GDExtension、自定义模块、导出 |
| 双引擎协作 | 自学 | 用 Godot 做 2D 原型，Unity 做 3D 正式版 |

> **最终建议**：不要纠结"选哪个"。**先做一个完整的游戏**，过程中你自然会发现自己的偏好。工具是手段，作品才是目的。

---

## 参考资源

### 官方文档

- [Godot C# 文档](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/)
- [CharacterBody2D](https://docs.godotengine.org/en/stable/classes/class_characterbody2d.html)
- [Area2D](https://docs.godotengine.org/en/stable/classes/class_area2d.html)
- [TileMap](https://docs.godotengine.org/en/stable/classes/class_tilemap.html)
- [信号文档](https://docs.godotengine.org/en/stable/tutorials/scripting/signals.html)

### 迁移指南

- [Unity to Godot 迁移](https://docs.godotengine.org/en/stable/tutorials/migrating/index.html)
- [Godot for Unity Users](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/c_sharp_differences.html)

### 社区资源

- [Godot Asset Library](https://godotengine.org/asset-library/asset)
- [Godot Demo Projects](https://github.com/godotengine/godot-demo-projects)

---

**上一章**：[第12章：Godot C# 开发](../12-godot-csharp/) — 信号、物理、输入系统。
