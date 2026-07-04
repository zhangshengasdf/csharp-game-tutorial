# Godot 信号系统速查表

> **信号（Signal）**是 Godot 的观察者模式实现，用于节点间通信。
> 类似 Unity 的 C# event，但更强大、更安全、更可视化。

---

## 目录

1. [核心概念](#核心概念)
2. [内置信号](#内置信号)
3. [自定义信号](#自定义信号)
4. [连接信号](#连接信号)
5. [发射信号](#发射信号)
6. [断开信号](#断开信号)
7. [信号参数](#信号参数)
8. [一次性信号](#一次性信号)
9. [信号与 Lambda](#信号与-lambda)
10. [编辑器可视化连接](#编辑器可视化连接)
11. [对比 Unity](#对比-unity)
12. [最佳实践](#最佳实践)
13. [常见错误](#常见错误)
14. [完整示例](#完整示例)

---

## 核心概念

### 什么是信号？

信号是 Godot 的**观察者模式**实现。当某个事件发生时（如按钮被点击、物体碰撞），节点会**发射**（emit）信号，所有**连接**（connect）到该信号的方法都会被调用。

```
发射者 (Emitter)          接收者 (Receiver)
    │                          │
    │  ┌──────────────────┐    │
    ├──►│     Signal       ├───►│  Handler()
    │  └──────────────────┘    │
    │                          │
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
| 调试 | ✅ 编辑器可查看连接 | ❌ 需要代码调试 |

---

## 内置信号

### Node 基础信号

| 信号 | 参数 | 触发时机 | Unity 对应 |
|------|------|----------|-----------|
| `Ready` | 无 | 节点进入场景树并准备就绪 | `Start()` |
| `TreeEntered` | 无 | 节点进入场景树 | `OnEnable()` |
| `TreeExiting` | 无 | 节点即将离开场景树 | `OnDisable()` |
| `TreeExited` | 无 | 节点已离开场景树 | `OnDestroy()` |
| `ChildEnteredTree` | `Node node` | 子节点进入场景树 | 无直接对应 |
| `ChildExitingTree` | `Node node` | 子节点即将离开场景树 | 无直接对应 |

### Area2D 信号

| 信号 | 参数 | 触发时机 | Unity 对应 |
|------|------|----------|-----------|
| `BodyEntered` | `Node2D body` | 物理体进入区域 | `OnTriggerEnter2D` |
| `BodyExited` | `Node2D body` | 物理体离开区域 | `OnTriggerExit2D` |
| `BodyShapeEntered` | `int bodyRid, Node2D body, int bodyShapeIndex, int localShapeIndex` | 物理形状进入 | 无直接对应 |
| `BodyShapeExited` | `int bodyRid, Node2D body, int bodyShapeIndex, int localShapeIndex` | 物理形状离开 | 无直接对应 |
| `AreaEntered` | `Area2D area` | 其他区域进入 | 无直接对应 |
| `AreaExited` | `Area2D area` | 其他区域离开 | 无直接对应 |

### CharacterBody2D 信号

| 信号 | 参数 | 触发时机 | Unity 对应 |
|------|------|----------|-----------|
| `OnFloor` | 无 | 在地面上（每帧） | `CharacterController.isGrounded` |
| `OnFloorOnly` | 无 | 仅在地面上（不在墙上） | 无直接对应 |
| `OnWall` | 无 | 在墙上（每帧） | 无直接对应 |
| `OnWallOnly` | 无 | 仅在墙上（不在地面） | 无直接对应 |
| `OnCeiling` | 无 | 在天花板（每帧） | 无直接对应 |

### RigidBody2D 信号

| 信号 | 参数 | 触发时机 | Unity 对应 |
|------|------|----------|-----------|
| `BodyEntered` | `Node body` | 碰撞开始 | `OnCollisionEnter2D` |
| `BodyExited` | `Node body` | 碰撞结束 | `OnCollisionExit2D` |
| `BodyShapeEntered` | `int bodyRid, Node body, int bodyShapeIndex, int localShapeIndex` | 碰撞形状开始 | 无直接对应 |
| `BodyShapeExited` | `int bodyRid, Node body, int bodyShapeIndex, int localShapeIndex` | 碰撞形状结束 | 无直接对应 |
| `SleepingStateChanged` | 无 | 睡眠状态改变 | `Rigidbody2D.IsSleeping` |

### Button 信号

| 信号 | 参数 | 触发时机 | Unity 对应 |
|------|------|----------|-----------|
| `Pressed` | 无 | 按钮被点击 | `Button.onClick` |
| `ButtonDown` | 无 | 按钮被按下 | 无直接对应 |
| `ButtonUp` | 无 | 按钮被释放 | 无直接对应 |
| `Toggled` | `bool toggledOn` | 切换按钮状态改变 | `Toggle.onValueChanged` |

### Timer 信号

| 信号 | 参数 | 触发时机 | Unity 对应 |
|------|------|----------|-----------|
| `Timeout` | 无 | 计时器到期 | `Invoke` 或协程 |

### AnimationPlayer 信号

| 信号 | 参数 | 触发时机 | Unity 对应 |
|------|------|----------|-----------|
| `AnimationStarted` | `StringName animName` | 动画开始 | `AnimationEvent` |
| `AnimationFinished` | `StringName animName` | 动画结束 | `AnimationEvent` |
| `AnimationChanged` | `StringName oldName, StringName newName` | 动画切换 | 无直接对应 |

### Tween 信号

| 信号 | 参数 | 触发时机 | Unity 对应 |
|------|------|----------|-----------|
| `Finished` | 无 | Tween 完成 | `DOTween.OnComplete` |

---

## 自定义信号

### 定义信号

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    // 基本信号定义
    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    // 带多个参数的信号
    [Signal]
    public delegate void DamageTakenEventHandler(int damage, Vector2 knockback);

    // 无参数信号
    [Signal]
    public delegate void PlayerDiedEventHandler();

    // 字符串参数信号
    [Signal]
    public delegate void MessageReceivedEventHandler(string message);

    // 节点参数信号
    [Signal]
    public delegate void EnemyDefeatedEventHandler(Node2D enemy);
}
```

### 信号命名约定

```csharp
// ✅ 正确：使用 PascalCase + EventHandler 后缀
[Signal]
public delegate void HealthChangedEventHandler(int newHealth);

// ❌ 错误：使用其他命名方式
[Signal]
public delegate void health_changed(int newHealth);

[Signal]
public delegate void HealthChanged(int newHealth);
```

---

## 连接信号

### 方式一：C# 事件语法（推荐）

```csharp
// 连接信号
button.Pressed += OnButtonPressed;
area.BodyEntered += OnBodyEntered;
timer.Timeout += OnTimerTimeout;

// 带参数的信号
player.HealthChanged += OnHealthChanged;
player.DamageTaken += OnDamageTaken;

// 回调方法
private void OnButtonPressed()
{
    GD.Print("按钮被点击！");
}

private void OnBodyEntered(Node2D body)
{
    GD.Print($"物体进入：{body.Name}");
}

private void OnHealthChanged(int newHealth)
{
    GD.Print($"生命值改变：{newHealth}");
}

private void OnDamageTaken(int damage, Vector2 knockback)
{
    GD.Print($"受到 {damage} 点伤害，击退：{knockback}");
}
```

### 方式二：Connect 方法（原始方式）

```csharp
// 连接
button.Connect("pressed", new Callable(this, nameof(OnButtonPressed)));
area.Connect("body_entered", new Callable(this, nameof(OnBodyEntered)));

// 带参数的信号
player.Connect("health_changed", new Callable(this, nameof(OnHealthChanged)));
```

### 方式三：编辑器可视化连接

1. 选中节点
2. 在检查器中点击 "节点" 标签
3. 找到信号，双击
4. 选择要连接的方法

---

## 发射信号

### 基本发射

```csharp
// 发射无参数信号
EmitSignal(SignalName.PlayerDied);

// 发射带参数信号
EmitSignal(SignalName.HealthChanged, _health);
EmitSignal(SignalName.DamageTaken, damage, knockback);
EmitSignal(SignalName.MessageReceived, "Hello, World!");
EmitSignal(SignalName.EnemyDefeated, enemy);
```

### 完整示例

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void PlayerDiedEventHandler();

    private int _health = 100;

    public int Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, 100);
            EmitSignal(SignalName.HealthChanged, _health);

            if (_health <= 0)
            {
                EmitSignal(SignalName.PlayerDied);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
    }
}
```

---

## 断开信号

### 基本断开

```csharp
// 断开信号
button.Pressed -= OnButtonPressed;
area.BodyEntered -= OnBodyEntered;

// 使用 Disconnect 方法
button.Disconnect("pressed", new Callable(this, nameof(OnButtonPressed)));
```

### 自动断开

信号会在以下情况自动断开：
1. 节点被销毁（`QueueFree()`）
2. 节点离开场景树
3. 接收者节点被销毁

---

## 信号参数

### 参数类型

```csharp
// 基本类型
[Signal]
public delegate void IntSignalEventHandler(int value);

[Signal]
public delegate void FloatSignalEventHandler(float value);

[Signal]
public delegate void StringSignalEventHandler(string value);

[Signal]
public delegate void BoolSignalEventHandler(bool value);

// Godot 类型
[Signal]
public delegate void Vector2SignalEventHandler(Vector2 value);

[Signal]
public delegate void ColorSignalEventHandler(Color value);

// 节点类型
[Signal]
public delegate void NodeSignalEventHandler(Node node);

[Signal]
public delegate void Node2DSignalEventHandler(Node2D node);

// 枚举类型
[Signal]
public delegate void EnumSignalEventHandler(MyEnum value);

public enum MyEnum
{
    Option1,
    Option2,
    Option3
}
```

### 多参数信号

```csharp
[Signal]
public delegate void MultiParamSignalEventHandler(int a, float b, string c);

// 发射
EmitSignal(SignalName.MultiParamSignal, 42, 3.14f, "hello");

// 连接
node.MultiParamSignal += OnMultiParamSignal;

private void OnMultiParamSignal(int a, float b, string c)
{
    GD.Print($"a={a}, b={b}, c={c}");
}
```

---

## 一次性信号

### 使用 Once

```csharp
// 只连接一次，触发后自动断开
button.Pressed += OnButtonPressedOnce;

// 或者使用 Connect 方法的 OneShot 标志
button.Connect("pressed", new Callable(this, nameof(OnButtonPressedOnce)), 
    (uint)ConnectFlags.OneShot);
```

### 手动实现

```csharp
private void OnHealthChangedOnce(int newHealth)
{
    GD.Print($"生命值改变（仅一次）：{newHealth}");
    
    // 手动断开
    player.HealthChanged -= OnHealthChangedOnce;
}
```

---

## 信号与 Lambda

### 基本 Lambda

```csharp
// 使用 Lambda 表达式
button.Pressed += () =>
{
    GD.Print("按钮被点击！");
};

// 带参数的 Lambda
player.HealthChanged += (newHealth) =>
{
    GD.Print($"生命值：{newHealth}");
};

// 多参数 Lambda
player.DamageTaken += (damage, knockback) =>
{
    GD.Print($"伤害：{damage}，击退：{knockback}");
};
```

### 注意事项

```csharp
// ❌ 错误：Lambda 无法断开
button.Pressed += () => { GD.Print("点击"); };
button.Pressed -= () => { GD.Print("点击"); }; // 这不会断开！

// ✅ 正确：保存引用
Action handler = () => { GD.Print("点击"); };
button.Pressed += handler;
button.Pressed -= handler; // 可以断开
```

---

## 编辑器可视化连接

### 步骤

1. **选中节点**：在场景树中选中要连接信号的节点
2. **打开信号面板**：在检查器中点击 "节点" 标签
3. **找到信号**：在信号列表中找到要连接的信号
4. **双击信号**：弹出连接对话框
5. **选择方法**：选择要连接的方法（或创建新方法）
6. **连接**：点击 "连接" 按钮

### 优势

- **可视化**：可以在编辑器中看到所有连接
- **自动创建方法**：可以自动创建回调方法
- **调试方便**：可以在编辑器中查看连接状态
- **类型安全**：编辑器会检查参数类型

---

## 对比 Unity

### 信号连接方式

| Unity | Godot | 说明 |
|-------|-------|------|
| `event += handler` | `signal += handler` | C# 语法 |
| `UnityEvent.AddListener` | `signal += handler` | Unity 事件系统 |
| `button.onClick.AddListener` | `button.Pressed += handler` | UI 事件 |
| `Collider.OnTriggerEnter2D` | `area.BodyEntered += handler` | 碰撞事件 |

### 信号定义方式

| Unity | Godot | 说明 |
|-------|-------|------|
| `public event Action<int>` | `[Signal] public delegate void XxxEventHandler(int)` | 自定义事件 |
| `UnityEvent<int>` | `[Signal] public delegate void XxxEventHandler(int)` | Unity 事件 |
| `[Serializable] public class MyEvent : UnityEvent<int> {}` | `[Signal] public delegate void XxxEventHandler(int)` | 序列化事件 |

### 信号发射方式

| Unity | Godot | 说明 |
|-------|-------|------|
| `event?.Invoke(args)` | `EmitSignal(SignalName.X, args)` | 发射事件 |
| `myEvent.Invoke(args)` | `EmitSignal(SignalName.X, args)` | Unity 事件 |

### 信号断开方式

| Unity | Godot | 说明 |
|-------|-------|------|
| `event -= handler` | `signal -= handler` | 手动断开 |
| 自动（对象销毁） | 自动（节点销毁） | 自动断开 |

---

## 最佳实践

### 1. 使用 C# 事件语法

```csharp
// ✅ 推荐：C# 事件语法
button.Pressed += OnButtonPressed;

// ❌ 不推荐：Connect 方法
button.Connect("pressed", new Callable(this, nameof(OnButtonPressed)));
```

### 2. 在 _Ready 中连接信号

```csharp
public override void _Ready()
{
    // 连接信号
    button.Pressed += OnButtonPressed;
    area.BodyEntered += OnBodyEntered;
    timer.Timeout += OnTimerTimeout;
}
```

### 3. 使用有意义的信号名称

```csharp
// ✅ 好的命名
[Signal]
public delegate void HealthChangedEventHandler(int newHealth);

[Signal]
public delegate void EnemyDefeatedEventHandler(Node2D enemy);

// ❌ 不好的命名
[Signal]
public delegate void Signal1EventHandler(int value);

[Signal]
public delegate void EventAEventHandler(Node node);
```

### 4. 使用属性封装信号发射

```csharp
public int Health
{
    get => _health;
    set
    {
        _health = Mathf.Clamp(value, 0, MaxHealth);
        EmitSignal(SignalName.HealthChanged, _health);

        if (_health <= 0)
        {
            EmitSignal(SignalName.PlayerDied);
        }
    }
}
```

### 5. 避免循环依赖

```csharp
// ❌ 错误：循环依赖
// Player 发射信号 → GameManager 处理 → GameManager 修改 Player
// 这会导致难以调试的循环

// ✅ 正确：单向依赖
// Player 发射信号 → GameManager 处理 → GameManager 发射新信号 → UI 更新
```

---

## 常见错误

### ❌ 信号名称拼写错误

```csharp
// ❌ 错误：拼写错误
EmitSignal("health_changed", _health); // 小写

// ✅ 正确：使用 SignalName
EmitSignal(SignalName.HealthChanged, _health); // PascalCase
```

### ❌ 忘记连接信号

```csharp
// ❌ 错误：定义了信号但没有连接
[Signal]
public delegate void HealthChangedEventHandler(int newHealth);

// 没有连接，信号永远不会触发

// ✅ 正确：在 _Ready 中连接
public override void _Ready()
{
    player.HealthChanged += OnHealthChanged;
}
```

### ❌ 参数类型不匹配

```csharp
// ❌ 错误：参数类型不匹配
[Signal]
public delegate void HealthChangedEventHandler(int newHealth);

// 连接时使用错误的参数类型
player.HealthChanged += (float newHealth) => { }; // 错误！

// ✅ 正确：使用正确的参数类型
player.HealthChanged += (int newHealth) => { }; // 正确
```

### ❌ 在错误的时机发射信号

```csharp
// ❌ 错误：在构造函数中发射信号
public Player()
{
    EmitSignal(SignalName.HealthChanged, _health); // 错误！节点还没进入场景树
}

// ✅ 正确：在 _Ready 或之后发射信号
public override void _Ready()
{
    EmitSignal(SignalName.HealthChanged, _health); // 正确
}
```

### ❌ 忘记断开信号导致内存泄漏

```csharp
// ❌ 错误：没有断开信号
public override void _Ready()
{
    player.HealthChanged += OnHealthChanged;
}

// 如果 player 比当前节点存活更久，会导致内存泄漏

// ✅ 正确：在 _ExitTree 中断开
public override void _ExitTree()
{
    if (player != null)
    {
        player.HealthChanged -= OnHealthChanged;
    }
}
```

---

## 完整示例

### 示例 1：玩家生命值系统

```csharp
using Godot;

public partial class Player : CharacterBody2D
{
    [Signal]
    public delegate void HealthChangedEventHandler(int newHealth);

    [Signal]
    public delegate void PlayerDiedEventHandler();

    private int _health = 100;

    public int Health
    {
        get => _health;
        set
        {
            _health = Mathf.Clamp(value, 0, 100);
            EmitSignal(SignalName.HealthChanged, _health);

            if (_health <= 0)
            {
                EmitSignal(SignalName.PlayerDied);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
    }

    public void Heal(int amount)
    {
        Health += amount;
    }
}

public partial class HUD : CanvasLayer
{
    private Player _player;
    private Label _healthLabel;

    public override void _Ready()
    {
        _player = GetNode<Player>("/root/Main/Player");
        _healthLabel = GetNode<Label>("HealthLabel");

        // 连接信号
        _player.HealthChanged += OnHealthChanged;
        _player.PlayerDied += OnPlayerDied;

        // 初始化显示
        OnHealthChanged(_player.Health);
    }

    public override void _ExitTree()
    {
        // 断开信号
        if (_player != null)
        {
            _player.HealthChanged -= OnHealthChanged;
            _player.PlayerDied -= OnPlayerDied;
        }
    }

    private void OnHealthChanged(int newHealth)
    {
        _healthLabel.Text = $"Health: {newHealth}";
    }

    private void OnPlayerDied()
    {
        GD.Print("游戏结束！");
        // 显示游戏结束 UI
    }
}
```

### 示例 2：敌人检测系统

```csharp
using Godot;

public partial class Enemy : CharacterBody2D
{
    [Signal]
    public delegate void PlayerDetectedEventHandler(Player player);

    [Signal]
    public delegate void PlayerLostEventHandler();

    [Signal]
    public delegate void TookDamageEventHandler(int damage);

    private Area2D _detectionArea;
    private Player _detectedPlayer;

    public override void _Ready()
    {
        _detectionArea = GetNode<Area2D>("DetectionArea");

        // 连接信号
        _detectionArea.BodyEntered += OnBodyEntered;
        _detectionArea.BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            _detectedPlayer = player;
            EmitSignal(SignalName.PlayerDetected, player);
        }
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is Player)
        {
            _detectedPlayer = null;
            EmitSignal(SignalName.PlayerLost);
        }
    }

    public void TakeDamage(int damage)
    {
        EmitSignal(SignalName.TookDamage, damage);
    }
}
```

### 示例 3：计时器系统

```csharp
using Godot;

public partial class GameManager : Node
{
    [Signal]
    public delegate void TimeUpdatedEventHandler(float timeRemaining);

    [Signal]
    public delegate void TimeUpEventHandler();

    private Timer _gameTimer;
    private float _timeRemaining;

    public override void _Ready()
    {
        _gameTimer = GetNode<Timer>("GameTimer");

        // 连接信号
        _gameTimer.Timeout += OnTimerTimeout;

        // 初始化
        _timeRemaining = 60.0f;
        _gameTimer.Start();
    }

    public override void _Process(double delta)
    {
        if (!_gameTimer.IsStopped())
        {
            _timeRemaining -= (float)delta;
            EmitSignal(SignalName.TimeUpdated, _timeRemaining);
        }
    }

    private void OnTimerTimeout()
    {
        EmitSignal(SignalName.TimeUp);
    }
}
```

---

## 速查卡片

### 定义信号

```csharp
[Signal]
public delegate void MySignalEventHandler(int param);
```

### 连接信号

```csharp
node.MySignal += OnMySignal;
```

### 发射信号

```csharp
EmitSignal(SignalName.MySignal, value);
```

### 断开信号

```csharp
node.MySignal -= OnMySignal;
```

### 回调方法

```csharp
private void OnMySignal(int param)
{
    // 处理信号
}
```

---

**记住**：信号是 Godot 的核心通信机制，掌握它对于构建复杂游戏至关重要！