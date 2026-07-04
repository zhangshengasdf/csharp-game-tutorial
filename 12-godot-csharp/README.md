# 第12章：Godot C# 开发

> **目标**：深入 Godot 4 的节点系统、信号、物理和输入，用 C# 实现一个可移动可跳跃的 2D 角色（对比第08章 Unity 版）。
>
> **实战项目**：制作一个 2D 可移动角色，包含移动、跳跃、重力、收集品。
>
> **前置知识**：
> - [第11章：Godot 入门](../11-godot-basics/) — 节点、场景、C# 脚本基础
> - [第08章：Unity 2D 开发](../08-unity-2d/) — Unity 2D 物理和输入（可选，用于对比）

---

## TL;DR

> - **节点树**：Godot 的核心架构，一切皆节点，场景是节点树的可复用单元
> - **信号系统**：观察者模式，用 `EmitSignal` 发射，用 `+=` 连接，比 Unity Event 更强大
> - **物理节点**：`CharacterBody2D`（角色）、`RigidBody2D`（刚体）、`Area2D`（触发区域）
> - **输入系统**：`Input.IsActionPressed` + Input Map，类似 Unity Input System
> - **[Export]**：暴露属性到编辑器，类似 Unity 的 `[SerializeField]`
> - **_Process vs _PhysicsProcess**：前者每帧调用，后者固定物理帧调用（类似 Unity Update/FixedUpdate）
> - **本章目标**：实现一个完整的 2D 平台跳跃角色，对比 Unity 第08章的实现

---

## 节点树深入

### Node 类型层次

Godot 的节点类型形成一个完整的继承树。理解这个树是掌握 Godot 的关键：

```
Node (所有节点的基类)
├── Node2D (2D 节点基类)
│   ├── Sprite2D          ← 2D 精灵渲染
│   ├── AnimatedSprite2D  ← 帧动画精灵
│   ├── Camera2D          ← 2D 摄像机
│   ├── TileMap           ← 瓦片地图
│   ├── Parallax2D        ← 视差滚动
│   ├── AudioStreamPlayer2D ← 2D 空间音频
│   ├── Light2D           ← 2D 光照
│   ├── CanvasModulate    ← 画布调制
│   ├── Node2D            ← 通用 2D 容器
│   │
│   ├── PhysicsBody2D (物理体基类)
│   │   ├── StaticBody2D      ← 静态碰撞体（地面、墙壁）
│   │   │   └── AnimatableBody2D ← 可动画的静态体（移动平台）
│   │   ├── CharacterBody2D   ← 角色物理体（玩家、NPC）
│   │   ├── RigidBody2D       ← 刚体（物理模拟物体）
│   │   │   └── VehicleBody2D ← 车辆物理
│   │   └── PhysicalBone2D    ← 物理骨骼
│   │
│   └── Area2D (区域检测)
│       └── AudioListener2D
│
├── Node3D (3D 节点基类)
│   ├── MeshInstance3D
│   ├── Camera3D
│   └── ...
│
├── Control (UI 节点基类)
│   ├── Button
│   ├── Label
│   ├── TextureRect
│   ├── ProgressBar
│   └── ...
│
└── Node (基础节点，无视觉表现)
    ├── Timer
    ├── Tween
    └── AnimationPlayer
```

### 场景树（Scene Tree）

场景树是运行时所有节点的层级结构。每个游戏都有一个根场景树：

```
SceneTree (场景树)
└── Root (根节点，自动创建)
    ├── Main (你的主场景)
    │   ├── Player (CharacterBody2D)
    │   │   ├── Sprite2D
    │   │   └── CollisionShape2D
    │   ├── Enemy (CharacterBody2D)
    │   └── Camera2D
    │
    └── Autoload (自动加载单例)
        ├── GameManager
        └── AudioManager
```

**访问场景树**：

```csharp
// 获取场景树
SceneTree tree = GetTree();

// 获取根节点
Node root = tree.Root;

// 获取当前场景
Node currentScene = tree.CurrentScene;

// 改变场景
tree.ChangeSceneToFile("res://Scenes/Level02.tscn");
```

### GetNode vs FindChild

**GetNode**：通过路径获取节点（最常用）

```csharp
// 相对路径（从当前节点开始）
Sprite2D sprite = GetNode<Sprite2D>("Sprite");
Sprite2D sprite = GetNode<Sprite2D>("Player/Sprite");

// 绝对路径（从根节点开始）
Sprite2D sprite = GetNode<Sprite2D>("/root/Main/Player/Sprite");

// 简写（使用 $ 语法，GDScript 常用，C# 不常用）
// var sprite = GetNode<Sprite2D>("Sprite");
```

**FindChild**：递归查找子节点（不推荐大量使用）

```csharp
// 查找第一个匹配的子节点
Node child = FindChild("Enemy");

// 递归查找所有匹配的子节点
Godot.Collections.Array<Node> enemies = FindChildren("Enemy", "", true, false);
```

**对比 Unity**：

| Unity | Godot | 说明 |
|-------|-------|------|
| `transform.Find("child")` | `GetNode("child")` | 获取直接子节点 |
| `GameObject.Find("name")` | `GetNode("/root/Main/name")` | 全局查找 |
| `GetComponent<T>()` | `GetNode<T>("path")` | 获取组件/节点 |
| `GetComponentInChildren<T>()` | `GetNode<T>("path")` 或 `FindChild` | 递归查找 |

### 分组（Group）

分组是 Godot 的标签系统，类似 Unity 的 Tag：

```csharp
// 将节点添加到分组
player.AddToGroup("enemies");
player.AddToGroup("damageable");

// 从分组中移除
player.RemoveFromGroup("enemies");

// 检查节点是否在分组中
if (player.IsInGroup("enemies"))
{
    // ...
}

// 获取分组中的所有节点
Godot.Collections.Array<Node> enemies = GetTree().GetNodesInGroup("enemies");

// 对分组中的所有节点调用方法
GetTree().CallGroup("enemies", "TakeDamage", 10);
```

**对比 Unity Tag**：

| Unity | Godot | 说明 |
|-------|-------|------|
| `gameObject.tag = "Enemy"` | `node.AddToGroup("enemies")` | 设置标签/分组 |
| `GameObject.FindWithTag("Enemy")` | `GetTree().GetNodesInGroup("enemies")` | 查找标签 |
| `CompareTag("Enemy")` | `IsInGroup("enemies")` | 检查标签 |

---

## 场景实例化

### PackedScene

`PackedScene` 是 Godot 的场景资源类，类似 Unity 的 Prefab：

```csharp
// 加载场景资源
PackedScene enemyScene = GD.Load<PackedScene>("res://Scenes/Enemy.tscn");

// 实例化场景
Node2D enemy = enemyScene.Instantiate<Node2D>();

// 添加到场景树
AddChild(enemy);

// 设置位置
enemy.Position = new Vector2(100, 200);
```

### Instantiate 对比 Unity Prefab

| Unity Prefab | Godot PackedScene | 说明 |
|--------------|-------------------|------|
| `Instantiate(prefab)` | `scene.Instantiate()` | 实例化 |
| `Instantiate(prefab, parent)` | `scene.Instantiate()` + `AddChild()` | 实例化并添加 |
| `Resources.Load<GameObject>("prefab")` | `GD.Load<PackedScene>("path")` | 加载资源 |
| Prefab Variant | 场景继承 | 继承场景 |
| Prefab 嵌套 | 场景嵌套 | 嵌套实例化 |

**完整示例：动态生成敌人**

```csharp
using Godot;

public partial class EnemySpawner : Node2D
{
    [Export]
    public PackedScene EnemyScene { get; set; }

    [Export]
    public int MaxEnemies { get; set; } = 5;

    private Timer _spawnTimer;

    public override void _Ready()
    {
        _spawnTimer = GetNode<Timer>("SpawnTimer");
        _spawnTimer.Timeout += OnSpawnTimerTimeout;
    }

    private void OnSpawnTimerTimeout()
    {
        if (GetChildCount() < MaxEnemies && EnemyScene != null)
        {
            var enemy = EnemyScene.Instantiate<Node2D>();
            enemy.Position = new Vector2(
                GD.RandRange(0, 800),
                GD.RandRange(0, 600)
            );
            AddChild(enemy);
        }
    }
}
```

---

## 信号系统

### 什么是信号？

信号是 Godot 的观察者模式实现。它是节点间通信的核心机制，比 Unity 的事件系统更强大、更安全。

### 内置信号

Godot 的每个节点都有内置信号：

| 节点 | 信号 | 触发时机 |
|------|------|----------|
| `Node` | `Ready` | 节点进入场景树并准备就绪 |
| `Node` | `TreeEntered` | 节点进入场景树 |
| `Node` | `TreeExiting` | 节点即将离开场景树 |
| `Area2D` | `BodyEntered` | 物理体进入区域 |
| `Area2D` | `BodyExited` | 物理体离开区域 |
| `Area2D` | `AreaEntered` | 其他区域进入 |
| `Button` | `Pressed` | 按钮被点击 |
| `Timer` | `Timeout` | 计时器到期 |
| `CharacterBody2D` | `OnFloor` | 在地面上（每帧） |

### 连接信号

**方式一：C# 事件语法（推荐）**

```csharp
// 连接信号
button.Pressed += OnButtonPressed;
area.BodyEntered += OnBodyEntered;
timer.Timeout += OnTimerTimeout;

// 断开信号
button.Pressed -= OnButtonPressed;

// 回调方法
private void OnButtonPressed()
{
    GD.Print("按钮被点击！");
}

private void OnBodyEntered(Node2D body)
{
    GD.Print($"物体进入：{body.Name}");
}
```

**方式二：Connect 方法（原始方式）**

```csharp
// 连接
button.Connect("pressed", new Callable(this, nameof(OnButtonPressed)));

// 断开
button.Disconnect("pressed", new Callable(this, nameof(OnButtonPressed)));
```

**方式三：编辑器可视化连接**

1. 选中节点
2. 在检查器中点击 "节点" 标签
3. 找到信号，双击
4. 选择要连接的方法

### 自定义信号

**定义信号**：

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    // 定义信号（使用 [Signal] 特性）
    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void PlayerDiedEventHandler();

    [Signal]
    public delegate void CoinCollectedEventHandler(int totalCoins);
}
```

**发射信号**：

```csharp
public partial class Player : CharacterBody2D
{
    private int _health = 100;
    private int _coins = 0;

    public void TakeDamage(int damage)
    {
        _health -= damage;

        // 发射信号
        EmitSignal(SignalName.HealthChanged, _health);

        if (_health <= 0)
        {
            EmitSignal(SignalName.PlayerDied);
        }
    }

    public void CollectCoin()
    {
        _coins++;
        EmitSignal(SignalName.CoinCollected, _coins);
    }
}
```

**连接自定义信号**：

```csharp
// 在另一个节点中连接
public partial class HUD : CanvasLayer
{
    private Player _player;
    private Label _healthLabel;

    public override void _Ready()
    {
        _player = GetNode<Player>("/root/Main/Player");
        _healthLabel = GetNode<Label>("HealthLabel");

        // 连接自定义信号
        _player.HealthChanged += OnHealthChanged;
        _player.PlayerDied += OnPlayerDied;
        _player.CoinCollected += OnCoinCollected;
    }

    private void OnHealthChanged(int newHealth)
    {
        _healthLabel.Text = $"Health: {newHealth}";
    }

    private void OnPlayerDied()
    {
        GD.Print("游戏结束！");
    }

    private void OnCoinCollected(int totalCoins)
    {
        GD.Print($"收集了 {totalCoins} 个金币");
    }
}
```

### 信号 vs C# event

| 对比项 | Godot Signal | C# event |
|--------|-------------|----------|
| 定义 | `[Signal]` + delegate | `public event Action<T>` |
| 连接 | `signal += handler` | `event += handler` |
| 发射 | `EmitSignal(SignalName.X, args)` | `event?.Invoke(args)` |
| 编辑器支持 | ✅ 可视化连接 | ❌ 需要代码 |
| 类型安全 | ✅ 带参数的委托 | ✅ 泛型委托 |
| 跨场景 | ✅ 自动断开 | ❌ 需要手动管理 |
| 性能 | 略慢（需要 Marshal） | 更快（直接调用） |

**建议**：
- 节点间通信用 **Signal**（Godot 方式）
- 类内部事件用 **C# event**（更高效）

> 📄 信号系统完整速查见 [`examples/signal-cheatsheet.md`](examples/signal-cheatsheet.md)

---

## [Export] 属性

### 基本用法

`[Export]` 特性让 C# 属性在 Godot 编辑器的检查器中可见和可编辑：

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    // 基本导出
    [Export]
    public float Speed { get; set; } = 200.0f;

    [Export]
    public int MaxHealth { get; set; } = 100;

    [Export]
    public bool CanJump { get; set; } = true;

    [Export]
    public string PlayerName { get; set; } = "Player";

    // 带范围限制
    [Export(PropertyHint.Range, "0,100,1")]
    public float JumpForce { get; set; } = 500.0f;

    // 枚举类型
    [Export]
    public PlayerType Type { get; set; } = PlayerType.Warrior;

    // 资源类型
    [Export]
    public Texture2D SpriteTexture { get; set; }

    [Export]
    public PackedScene BulletScene { get; set; }

    // 颜色
    [Export]
    public Color PlayerColor { get; set; } = Colors.White;

    // 向量
    [Export]
    public Vector2 SpawnPoint { get; set; } = Vector2.Zero;
}

public enum PlayerType
{
    Warrior,
    Mage,
    Archer
}
```

### Export 对比 Unity SerializeField

| Unity | Godot | 说明 |
|-------|-------|------|
| `[SerializeField]` | `[Export]` | 暴露私有字段 |
| `public int health;` | `[Export] public int Health { get; set; }` | 公开属性 |
| `[Range(0, 100)]` | `[Export(PropertyHint.Range, "0,100")]` | 范围限制 |
| `[Header("Stats")]` | `[Export]` + 分组 | 分组显示 |
| `[Tooltip("...")]` | `[Export]` + 注释 | 工具提示 |
| `GameObject` 类型引用 | `PackedScene` / `NodePath` | 资源引用 |

### PropertyHint 常用类型

```csharp
// 范围限制
[Export(PropertyHint.Range, "0,100,1")]  // 最小,最大,步长
public float Health { get; set; }

// 枚举下拉框
[Export(PropertyHint.Enum, "Warrior,Mage,Archer")]
public int ClassType { get; set; }

// 文件路径
[Export(PropertyHint.File, "*.tscn,*.tres")]
public string ScenePath { get; set; }

// 目录路径
[Export(PropertyHint.Dir)]
public string AssetDir { get; set; }

// 多行文本
[Export(PropertyHint.MultilineText)]
public string Description { get; set; }

// 密码字段（隐藏输入）
[Export(PropertyHint.Password)]
public string Password { get; set; }
```

---

## Godot 2D 物理

### CharacterBody2D（玩家角色）

`CharacterBody2D` 是专为玩家和 NPC 设计的物理体，类似 Unity 的 `CharacterController`：

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    [Export]
    public float Speed { get; set; } = 200.0f;

    [Export]
    public float JumpForce { get; set; } = 400.0f;

    [Export]
    public float Gravity { get; set; } = 800.0f;

    public override void _PhysicsProcess(double delta)
    {
        // 应用重力
        if (!IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + Gravity * (float)delta);
        }

        // 水平移动
        float direction = Input.GetAxis("move_left", "move_right");
        Velocity = new Vector2(direction * Speed, Velocity.Y);

        // 跳跃
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, -JumpForce);
        }

        // 移动（必须调用）
        MoveAndSlide();
    }
}
```

**CharacterBody2D 核心方法**：

| 方法 | 说明 | Unity 对应 |
|------|------|-----------|
| `MoveAndSlide()` | 移动并处理碰撞（滑动） | `CharacterController.Move()` |
| `MoveAndCollide()` | 移动并返回碰撞信息 | `CharacterController.Move()` + 碰撞检测 |
| `IsOnFloor()` | 是否在地面上 | `CharacterController.isGrounded` |
| `IsOnWall()` | 是否在墙上 | 无直接对应 |
| `IsOnCeiling()` | 是否在天花板 | 无直接对应 |
| `GetFloorNormal()` | 地面法线 | `CharacterController.normal` |
| `GetSlideCollisionCount()` | 碰撞数量 | 无直接对应 |
| `GetSlideCollision(index)` | 获取碰撞信息 | 无直接对应 |

### RigidBody2D（物理驱动）

`RigidBody2D` 是物理驱动的刚体，类似 Unity 的 `Rigidbody2D`：

```csharp
using Godot;

public partial class PhysicsBall : RigidBody2D
{
    [Export]
    public float BounceForce { get; set; } = 300.0f;

    public override void _Ready()
    {
        // 设置物理材质
        var physicsMaterial = new PhysicsMaterial();
        physicsMaterial.Bounce = 0.8f;
        physicsMaterial.Friction = 0.3f;
        PhysicsMaterialOverride = physicsMaterial;
    }

    public void ApplyBounce(Vector2 direction)
    {
        ApplyImpulse(direction * BounceForce);
    }
}
```

**RigidBody2D 核心属性**：

| 属性 | 说明 | Unity 对应 |
|------|------|-----------|
| `Mass` | 质量 | `Rigidbody2D.mass` |
| `GravityScale` | 重力缩放 | `Rigidbody2D.gravityScale` |
| `LinearDamping` | 线性阻尼 | `Rigidbody2D.drag` |
| `AngularDamping` | 角阻尼 | `Rigidbody2D.angularDrag` |
| `PhysicsMaterialOverride` | 物理材质 | `Rigidbody2D.sharedMaterial` |
| `Freeze` | 冻结（禁用物理） | `Rigidbody2D.isKinematic` |

**RigidBody2D 核心方法**：

| 方法 | 说明 | Unity 对应 |
|------|------|-----------|
| `ApplyCentralForce(force)` | 施加中心力 | `AddForce(force)` |
| `ApplyImpulse(impulse)` | 施加冲量 | `AddForce(force, ForceMode2D.Impulse)` |
| `ApplyTorque(torque)` | 施加扭矩 | `AddTorque(torque)` |
| `ApplyCentralImpulse(impulse)` | 施加中心冲量 | `AddForce(force, ForceMode2D.Impulse)` |

### Area2D（触发区域）

`Area2D` 用于检测物体进入/离开区域，类似 Unity 的 Trigger Collider：

```csharp
using Godot;

public partial class Coin : Area2D
{
    [Export]
    public int Value { get; set; } = 10;

    public override void _Ready()
    {
        // 连接信号
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            player.AddCoins(Value);
            QueueFree(); // 销毁金币
        }
    }

    private void OnBodyExited(Node2D body)
    {
        GD.Print($"物体离开：{body.Name}");
    }
}
```

**Area2D 核心信号**：

| 信号 | 参数 | 触发时机 |
|------|------|----------|
| `BodyEntered` | `Node2D body` | 物理体进入 |
| `BodyExited` | `Node2D body` | 物理体离开 |
| `AreaEntered` | `Area2D area` | 其他区域进入 |
| `AreaExited` | `Area2D area` | 其他区域离开 |

**Area2D 核心属性**：

| 属性 | 说明 | Unity 对应 |
|------|------|-----------|
| `Monitoring` | 是否检测其他物体 | `Collider.isTrigger` |
| `Monitorable` | 是否能被其他区域检测 | 无直接对应 |
| `CollisionLayer` | 碰撞层 | `Collider.gameObject.layer` |
| `CollisionMask` | 碰撞掩码 | `Physics2D.GetMask()` |

### CollisionShape2D

碰撞形状节点，必须作为物理体或 Area2D 的子节点：

```csharp
// 碰撞形状类型
// 1. RectangleShape2D - 矩形
// 2. CircleShape2D - 圆形
// 3. CapsuleShape2D - 胶囊
// 4. SegmentShape2D - 线段
// 5. ConvexPolygonShape2D - 凸多边形
// 6. ConcavePolygonShape2D - 凹多边形（性能较差）
```

**在编辑器中设置碰撞形状**：

1. 选中 `CollisionShape2D` 节点
2. 在检查器中设置 `Shape` 属性
3. 选择形状类型（Rectangle、Circle 等）
4. 在视口中调整大小和位置

---

## Godot 输入系统

### Input.IsActionPressed

Godot 的输入系统基于 **Input Action**（输入动作），类似 Unity 的 Input System：

```csharp
// 检测持续按住
if (Input.IsActionPressed("move_right"))
{
    // 持续向右移动
}

// 检测刚按下（只触发一次）
if (Input.IsActionJustPressed("jump"))
{
    // 跳跃
}

// 检测刚松开
if (Input.IsActionJustReleased("fire"))
{
    // 停止射击
}

// 获取轴值（-1 到 1）
float horizontal = Input.GetAxis("move_left", "move_right");
float vertical = Input.GetAxis("move_up", "move_down");

// 获取向量
Vector2 inputVector = Input.GetVector("move_left", "move_right", "move_up", "move_down");
```

### Input Map（输入映射）

在 Godot 编辑器中配置输入映射：

```
项目 > 项目设置 > 输入映射
```

**添加新动作**：

1. 在 "添加新动作" 输入框中输入动作名称（如 `jump`）
2. 点击 "添加"
3. 点击 `+` 按钮添加绑定
4. 选择输入类型（键盘、鼠标、手柄）

**常用动作配置**：

| 动作名称 | 键盘绑定 | 手柄绑定 |
|----------|----------|----------|
| `move_left` | A, Left | 左摇杆左 |
| `move_right` | D, Right | 左摇杆右 |
| `move_up` | W, Up | 左摇杆上 |
| `move_down` | S, Down | 左摇杆下 |
| `jump` | Space | A 按钮 |
| `fire` | 左 Ctrl, 鼠标左键 | 右扳机 |
| `dash` | Shift | B 按钮 |

### GetInputVector

`Input.GetVector` 是获取 2D 输入向量的便捷方法：

```csharp
// 获取输入向量（自动处理死区和归一化）
Vector2 input = Input.GetVector(
    "move_left",   // 负 X 轴
    "move_right",  // 正 X 轴
    "move_up",     // 负 Y 轴
    "move_down"    // 正 Y 轴
);

// input 的长度在 0 到 1 之间
// 对角线移动不会比水平/垂直移动快（已归一化）

Velocity = input * Speed;
```

**对比 Unity Input**：

| Unity | Godot | 说明 |
|-------|-------|------|
| `Input.GetKey(KeyCode.W)` | `Input.IsKeyPressed(Key.W)` | 检测按键 |
| `Input.GetAxis("Horizontal")` | `Input.GetAxis("move_left", "move_right")` | 获取轴 |
| `Input.GetButtonDown("Jump")` | `Input.IsActionJustPressed("jump")` | 检测按下 |
| `Input.GetButton("Fire1")` | `Input.IsActionPressed("fire")` | 检测按住 |
| `Input.mousePosition` | `GetGlobalMousePosition()` | 鼠标位置 |

---

## _Process vs _PhysicsProcess

### 区别

| 方法 | 调用频率 | 用途 | Unity 对应 |
|------|----------|------|-----------|
| `_Process(double delta)` | 每帧（不固定） | 视觉效果、UI 更新、非物理逻辑 | `Update()` |
| `_PhysicsProcess(double delta)` | 固定频率（默认 60fps） | 物理计算、移动、碰撞 | `FixedUpdate()` |

### 为什么需要两个更新循环？

**_Process**：跟随渲染帧率
- 帧率高时调用更频繁
- 帧率低时调用更少
- 适合视觉效果（动画、粒子）

**_PhysicsProcess**：固定频率
- 默认每秒 60 次（可配置）
- 不受帧率影响
- 适合物理计算（移动、碰撞、重力）

### 示例：正确使用

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    private AnimatedSprite2D _animatedSprite;

    public override void _Ready()
    {
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
    }

    // 物理处理：移动、跳跃、重力
    public override void _PhysicsProcess(double delta)
    {
        // 重力
        if (!IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + Gravity * (float)delta);
        }

        // 移动
        float direction = Input.GetAxis("move_left", "move_right");
        Velocity = new Vector2(direction * Speed, Velocity.Y);

        // 跳跃
        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, -JumpForce);
        }

        MoveAndSlide();
    }

    // 视觉处理：动画、特效
    public override void _Process(double delta)
    {
        // 更新动画
        if (Velocity.X != 0)
        {
            _animatedSprite.FlipH = Velocity.X < 0;
            _animatedSprite.Play("run");
        }
        else
        {
            _animatedSprite.Play("idle");
        }

        // 跳跃动画
        if (!IsOnFloor())
        {
            _animatedSprite.Play("jump");
        }
    }
}
```

---

## 实战：可移动可跳跃的 2D 角色

现在我们来实现一个完整的 2D 平台跳跃角色，对比第08章 Unity 版的实现。

### 场景结构

```
Main (Node2D)
├── Player (CharacterBody2D)
│   ├── AnimatedSprite2D (动画精灵)
│   ├── CollisionShape2D (碰撞形状)
│   └── Camera2D (摄像机)
├── TileMap (瓦片地图)
├── Collectibles (Node2D)
│   ├── Coin1 (Area2D)
│   ├── Coin2 (Area2D)
│   └── ...
└── UI (CanvasLayer)
    ├── ScoreLabel (Label)
    └── HealthBar (ProgressBar)
```

### Player.cs（玩家控制器）

```csharp
using Godot;

/// <summary>
/// 2D 平台跳跃玩家控制器
/// 对比 Unity 第08章 PlayerController2D 的实现
/// </summary>
public partial class Player : CharacterBody2D
{
    #region 导出属性（在编辑器中可调节）

    [Export]
    public float Speed { get; set; } = 200.0f;

    [Export]
    public float JumpForce { get; set; } = 400.0f;

    [Export]
    public float Gravity { get; set; } = 800.0f;

    [Export]
    public int MaxHealth { get; set; } = 100;

    [Export]
    public float CoyoteTime { get; set; } = 0.1f;

    [Export]
    public float JumpBufferTime { get; set; } = 0.1f;

    #endregion

    #region 信号

    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void CoinCollectedEventHandler(int totalCoins);

    [Signal]
    public delegate void PlayerDiedEventHandler();

    #endregion

    #region 私有变量

    private int _health;
    private int _coins;
    private float _coyoteTimer;
    private float _jumpBufferTimer;
    private bool _wasOnFloor;
    private AnimatedSprite2D _animatedSprite;
    private AudioStreamPlayer2D _jumpSound;
    private AudioStreamPlayer2D _coinSound;

    #endregion

    #region 属性

    public int Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, MaxHealth);
            EmitSignal(SignalName.HealthChanged, _health);

            if (_health <= 0)
            {
                Die();
            }
        }
    }

    public int Coins
    {
        get => _coins;
        set
        {
            _coins = value;
            EmitSignal(SignalName.CoinCollected, _coins);
        }
    }

    #endregion

    #region 生命周期方法

    public override void _Ready()
    {
        // 获取节点引用
        _animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        _jumpSound = GetNode<AudioStreamPlayer2D>("JumpSound");
        _coinSound = GetNode<AudioStreamPlayer2D>("CoinSound");

        // 初始化
        _health = MaxHealth;
        _coins = 0;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        // 应用重力
        ApplyGravity(dt);

        // 处理跳跃
        HandleJump(dt);

        // 处理水平移动
        HandleMovement(dt);

        // 移动并处理碰撞
        MoveAndSlide();

        // 更新土狼时间
        UpdateCoyoteTime(dt);

        // 更新跳跃缓冲
        UpdateJumpBuffer(dt);
    }

    public override void _Process(double delta)
    {
        // 更新动画
        UpdateAnimation();

        // 翻转精灵
        FlipSprite();
    }

    #endregion

    #region 物理处理

    private void ApplyGravity(float delta)
    {
        if (!IsOnFloor())
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y + Gravity * delta);
        }
        else
        {
            // 在地面上时重置 Y 速度
            Velocity = new Vector2(Velocity.X, 0);
        }
    }

    private void HandleJump(float delta)
    {
        // 更新跳跃缓冲计时器
        if (Input.IsActionJustPressed("jump"))
        {
            _jumpBufferTimer = JumpBufferTime;
        }
        else
        {
            _jumpBufferTimer -= delta;
        }

        // 跳跃条件：在地面上（或土狼时间内）且有跳跃缓冲
        bool canJump = IsOnFloor() || _coyoteTimer > 0;
        bool wantsJump = _jumpBufferTimer > 0;

        if (canJump && wantsJump)
        {
            Velocity = new Vector2(Velocity.X, -JumpForce);
            _coyoteTimer = 0;
            _jumpBufferTimer = 0;

            // 播放跳跃音效
            if (_jumpSound != null)
            {
                _jumpSound.Play();
            }
        }

        // 松开跳跃键时减少跳跃高度（短跳）
        if (Input.IsActionJustReleased("jump") && Velocity.Y < 0)
        {
            Velocity = new Vector2(Velocity.X, Velocity.Y * 0.5f);
        }
    }

    private void HandleMovement(float delta)
    {
        float direction = Input.GetAxis("move_left", "move_right");
        Velocity = new Vector2(direction * Speed, Velocity.Y);
    }

    private void UpdateCoyoteTime(float delta)
    {
        if (IsOnFloor())
        {
            _coyoteTimer = CoyoteTime;
            _wasOnFloor = true;
        }
        else
        {
            if (_wasOnFloor)
            {
                // 刚离开地面，开始计时
                _wasOnFloor = false;
            }
            else
            {
                _coyoteTimer -= delta;
            }
        }
    }

    private void UpdateJumpBuffer(float delta)
    {
        // 跳跃缓冲在 HandleJump 中处理
    }

    #endregion

    #region 动画处理

    private void UpdateAnimation()
    {
        if (!IsOnFloor())
        {
            if (Velocity.Y < 0)
            {
                _animatedSprite.Play("jump");
            }
            else
            {
                _animatedSprite.Play("fall");
            }
        }
        else if (Mathf.Abs(Velocity.X) > 0)
        {
            _animatedSprite.Play("run");
        }
        else
        {
            _animatedSprite.Play("idle");
        }
    }

    private void FlipSprite()
    {
        if (Velocity.X != 0)
        {
            _animatedSprite.FlipH = Velocity.X < 0;
        }
    }

    #endregion

    #region 公共方法

    public void TakeDamage(int damage)
    {
        Health -= damage;
    }

    public void Heal(int amount)
    {
        Health += amount;
    }

    public void AddCoins(int amount)
    {
        Coins += amount;

        // 播放收集音效
        if (_coinSound != null)
        {
            _coinSound.Play();
        }
    }

    private void Die()
    {
        EmitSignal(SignalName.PlayerDied);

        // 禁用输入
        SetPhysicsProcess(false);

        // 播放死亡动画
        _animatedSprite.Play("die");

        // 延迟后重新加载场景
        GetTree().CreateTimer(1.0f).Timeout += () =>
        {
            GetTree().ReloadCurrentScene();
        };
    }

    #endregion
}
```

### Collectible.cs（收集品）

```csharp
using Godot;

/// <summary>
/// 收集品（金币、宝石等）
/// 使用 Area2D 检测玩家碰撞
/// </summary>
public partial class Collectible : Area2D
{
    #region 导出属性

    [Export]
    public int Value { get; set; } = 10;

    [Export]
    public CollectibleType Type { get; set; } = CollectibleType.Coin;

    [Export]
    public float BobSpeed { get; set; } = 2.0f;

    [Export]
    public float BobHeight { get; set; } = 5.0f;

    #endregion

    #region 私有变量

    private Vector2 _startPosition;
    private float _time;
    private Sprite2D _sprite;
    private AudioStreamPlayer2D _collectSound;

    #endregion

    #region 枚举

    public enum CollectibleType
    {
        Coin,
        Gem,
        HealthPotion,
        PowerUp
    }

    #endregion

    #region 生命周期方法

    public override void _Ready()
    {
        // 获取节点引用
        _sprite = GetNode<Sprite2D>("Sprite2D");
        _collectSound = GetNode<AudioStreamPlayer2D>("CollectSound");

        // 记录初始位置
        _startPosition = Position;

        // 连接信号
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        // 上下浮动动画
        _time += (float)delta;
        Position = _startPosition + new Vector2(0, Mathf.Sin(_time * BobSpeed) * BobHeight);

        // 旋转动画（可选）
        if (_sprite != null)
        {
            _sprite.Rotation += (float)delta;
        }
    }

    #endregion

    #region 信号处理

    private void OnBodyEntered(Node2D body)
    {
        // 检查是否是玩家
        if (body is Player player)
        {
            // 根据类型执行不同逻辑
            switch (Type)
            {
                case CollectibleType.Coin:
                    player.AddCoins(Value);
                    break;

                case CollectibleType.Gem:
                    player.AddCoins(Value * 5); // 宝石价值更高
                    break;

                case CollectibleType.HealthPotion:
                    player.Heal(Value);
                    break;

                case CollectibleType.PowerUp:
                    // TODO: 实现能力提升逻辑
                    break;
            }

            // 播放收集音效
            if (_collectSound != null)
            {
                _collectSound.Play();
                // 等待音效播放完毕后再销毁
                _collectSound.Finished += QueueFree;
            }
            else
            {
                // 立即销毁
                QueueFree();
            }
        }
    }

    #endregion
}
```

### 对比 Unity PlayerController2D

让我们对比第08章 Unity 版的实现差异：

| 功能 | Unity (第08章) | Godot (本章) |
|------|---------------|--------------|
| **基类** | `MonoBehaviour` | `CharacterBody2D` |
| **移动** | `Rigidbody2D.velocity` | `Velocity` + `MoveAndSlide()` |
| **重力** | `Rigidbody2D.gravityScale` | 手动计算 `Gravity * delta` |
| **跳跃** | `Rigidbody2D.AddForce` | `Velocity.Y = -JumpForce` |
| **地面检测** | `Physics2D.OverlapCircle` | `IsOnFloor()` |
| **输入** | `Input.GetAxisRaw` | `Input.GetAxis` |
| **动画** | `Animator.SetTrigger` | `AnimatedSprite2D.Play` |
| **碰撞检测** | `OnCollisionEnter2D` | `BodyEntered` 信号 |
| **触发检测** | `OnTriggerEnter2D` | `BodyEntered` 信号 (Area2D) |
| **销毁对象** | `Destroy(gameObject)` | `QueueFree()` |
| **重新加载** | `SceneManager.LoadScene` | `GetTree().ReloadCurrentScene()` |

**关键差异总结**：

1. **物理处理**：Unity 使用 `Rigidbody2D` 组件，Godot 使用 `CharacterBody2D` 节点
2. **移动方式**：Unity 通过修改 `velocity`，Godot 通过 `MoveAndSlide()`
3. **地面检测**：Unity 需要自己实现（OverlapCircle），Godot 内置 `IsOnFloor()`
4. **事件系统**：Unity 使用 C# 事件，Godot 使用信号（Signal）
5. **销毁对象**：Unity 使用 `Destroy()`，Godot 使用 `QueueFree()`

---

## 常见错误

### ❌ CharacterBody2D 不移动

**症状**：设置了 `Velocity` 但角色不动

**原因**：忘记调用 `MoveAndSlide()`

**解决**：
```csharp
Velocity = new Vector2(direction * Speed, Velocity.Y);
MoveAndSlide(); // 必须调用！
```

### ❌ 重力不生效

**症状**：角色在空中漂浮

**原因**：没有在 `_PhysicsProcess` 中应用重力

**解决**：
```csharp
public override void _PhysicsProcess(double delta)
{
    if (!IsOnFloor())
    {
        Velocity = new Vector2(Velocity.X, Velocity.Y + Gravity * (float)delta);
    }
    MoveAndSlide();
}
```

### ❌ 信号不触发

**症状**：`BodyEntered` 信号不触发

**原因**：
1. 没有连接信号
2. 碰撞层/掩码配置错误
3. 碰撞形状未设置

**解决**：
```csharp
// 1. 在 _Ready 中连接信号
BodyEntered += OnBodyEntered;

// 2. 检查碰撞层设置（在编辑器中）
// Area2D 和 CharacterBody2D 的 Collision Layer/Mask 需要匹配

// 3. 确保有 CollisionShape2D 子节点
```

### ❌ 跳跃不生效

**症状**：按跳跃键没反应

**原因**：
1. 输入映射未配置
2. 地面检测失败

**解决**：
```
1. 项目 > 项目设置 > 输入映射 > 添加 "jump" 动作
2. 确保地面有 StaticBody2D + CollisionShape2D
3. 确保玩家有 CollisionShape2D
```

### ❌ 碰撞穿透

**症状**：角色穿过地面或墙壁

**原因**：
1. 碰撞形状未设置
2. 碰撞层/掩码配置错误
3. 移动速度过快

**解决**：
1. 确保所有物理体都有 `CollisionShape2D`
2. 检查碰撞层设置
3. 降低移动速度或增加碰撞检测精度

### ❌ QueueFree 后访问已销毁节点

**症状**：调用 `QueueFree()` 后访问节点报错

**原因**：节点在当前帧结束后才真正销毁

**解决**：
```csharp
// 销毁前处理完所有逻辑
QueueFree();

// 或者使用信号延迟处理
_collectSound.Finished += QueueFree;
```

### ❌ 动画不播放

**症状**：`AnimatedSprite2D` 不播放动画

**原因**：
1. 动画名称拼写错误
2. SpriteFrames 资源未配置

**解决**：
1. 检查动画名称是否与 SpriteFrames 中的一致
2. 在编辑器中配置 SpriteFrames 资源

---

## 练习题

### 练习 1：基础移动（入门）

创建一个 CharacterBody2D，实现：
- WASD 或方向键控制移动
- 移动速度 200 像素/秒
- 不能移出屏幕边界

**提示**：
```csharp
float direction = Input.GetAxis("move_left", "move_right");
Velocity = new Vector2(direction * Speed, Velocity.Y);
MoveAndSlide();

// 限制在屏幕内
Position = new Vector2(
    Mathf.Clamp(Position.X, 0, screenSize.X),
    Mathf.Clamp(Position.Y, 0, screenSize.Y)
);
```

### 练习 2：双段跳（基础）

改进跳跃逻辑，实现：
- 最多可以跳跃两次
- 第一次跳跃正常高度
- 第二次跳跃高度减半
- 落地后重置跳跃次数

**提示**：
```csharp
private int _jumpCount = 0;
private const int MaxJumps = 2;

if (Input.IsActionJustPressed("jump") && _jumpCount < MaxJumps)
{
    float force = _jumpCount == 0 ? JumpForce : JumpForce * 0.5f;
    Velocity = new Vector2(Velocity.X, -force);
    _jumpCount++;
}

if (IsOnFloor())
{
    _jumpCount = 0;
}
```

### 练习 3：冲刺（进阶）

添加冲刺功能：
- 按 Shift 键冲刺
- 冲刺时速度翻倍
- 冲刺持续 0.2 秒
- 冲刺后有 1 秒冷却时间

**提示**：
```csharp
private bool _isDashing = false;
private float _dashTimer = 0;
private float _dashCooldown = 0;

if (Input.IsActionJustPressed("dash") && _dashCooldown <= 0)
{
    _isDashing = true;
    _dashTimer = 0.2f;
    _dashCooldown = 1.0f;
}

if (_isDashing)
{
    _dashTimer -= delta;
    if (_dashTimer <= 0) _isDashing = false;
}

_dashCooldown -= delta;

float speed = _isDashing ? Speed * 2 : Speed;
```

### 练习 4：墙壁滑动和墙跳（综合）

实现墙壁交互：
- 碰到墙壁时减速下滑
- 在墙上按跳跃键可以墙跳
- 墙跳时向墙的反方向弹射

**提示**：
```csharp
if (IsOnWall() && !IsOnFloor())
{
    // 墙壁滑动
    Velocity = new Vector2(Velocity.X, Mathf.Min(Velocity.Y, WallSlideSpeed));

    // 墙跳
    if (Input.IsActionJustPressed("jump"))
    {
        float wallDirection = GetWallNormal().X;
        Velocity = new Vector2(wallDirection * WallJumpForce.X, -WallJumpForce.Y);
    }
}
```

---

## 知识检查清单

完成本章后，你应该能够回答以下问题：

### 节点树

- [ ] 什么是节点树？节点之间是什么关系？
- [ ] `GetNode` 和 `FindChild` 的区别是什么？
- [ ] 如何使用分组（Group）管理节点？
- [ ] 场景实例化（PackedScene）和 Unity Prefab 有什么区别？

### 信号系统

- [ ] 什么是信号？如何定义自定义信号？
- [ ] 如何连接和断开信号？
- [ ] `EmitSignal` 的作用是什么？
- [ ] 信号和 C# event 有什么区别？各适合什么场景？

### 物理系统

- [ ] `CharacterBody2D`、`RigidBody2D`、`Area2D` 的区别是什么？
- [ ] `MoveAndSlide()` 和 `MoveAndCollide()` 的区别是什么？
- [ ] `IsOnFloor()` 的原理是什么？
- [ ] 如何配置碰撞层和碰撞掩码？

### 输入系统

- [ ] 如何配置 Input Map（输入映射）？
- [ ] `IsActionPressed` 和 `IsActionJustPressed` 的区别是什么？
- [ ] `GetInputVector` 的作用是什么？

### 性能和最佳实践

- [ ] `_Process` 和 `_PhysicsProcess` 的区别是什么？
- [ ] 什么时候用 `_Process`，什么时候用 `_PhysicsProcess`？
- [ ] 如何正确销毁节点？

### Unity 对比

- [ ] `MonoBehaviour` 和 Godot 的 Node 派生类有什么对应关系？
- [ ] `Update()` 和 `_Process()` 有什么区别？
- [ ] `Rigidbody2D` 和 `CharacterBody2D` 的区别是什么？
- [ ] Unity 的 `OnTriggerEnter2D` 在 Godot 中怎么实现？
- [ ] `Destroy(gameObject)` 在 Godot 中对应什么？

---

## 下一步

你已经掌握了 Godot 的核心开发技能！

接下来：

| 章节 | 内容 | 你将学到 |
|------|------|----------|
| **第13章** | 双引擎对比 | Unity vs Godot 架构、性能、开发体验全面对比 |
| **第14章** | 毕业项目 | 选择一个引擎，完善游戏并发布 |

**建议**：
1. 完成本章的所有练习题
2. 尝试用 Godot 重做第08章 Unity 版的游戏
3. 对比两个引擎的开发体验，形成自己的偏好

> **记住**：Godot 和 Unity 没有"更好"，只有"更适合"。通过本教程的双引擎学习，你将能够根据项目需求选择最合适的工具。

---

## 参考资源

### 官方文档

- [Godot C# 文档](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/)
- [CharacterBody2D 文档](https://docs.godotengine.org/en/stable/classes/class_characterbody2d.html)
- [信号文档](https://docs.godotengine.org/en/stable/tutorials/scripting/signals.html)
- [输入文档](https://docs.godotengine.org/en/stable/tutorials/inputs/index.html)

### 示例项目

- [Godot 2D 平台跳跃示例](https://github.com/godotengine/godot-demo-projects/tree/master/2d/platformer)
- [Godot C# 示例](https://github.com/godotengine/godot-demo-projects/tree/master/misc)

### 社区资源

- [Godot Q&A](https://ask.godotengine.org/)
- [Reddit r/godot](https://www.reddit.com/r/godot/)
- [Discord Godot](https://discord.gg/godotengine)

---

**下一章**：[第13章：双引擎对比](../13-engine-comparison/) — Unity vs Godot 架构、性能、开发体验全面对比。