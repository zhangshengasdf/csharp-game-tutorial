# Unity vs Godot — 2D 平台跳跃实现逐项对比

> 本文档对比第10章 Unity 版和第13章 Godot 版的**每一个实现细节**。
> 目的：通过同一游戏的双引擎实现，深入理解两个引擎的架构差异。

---

## 1. 架构对比

### 1.1 核心架构

```
Unity:  GameObject + Component（扁平组合）
┌─────────────────────────┐
│      GameObject          │
│  ┌───────────────────┐  │
│  │  Transform         │  │
│  │  SpriteRenderer    │  │
│  │  Rigidbody2D       │  │
│  │  BoxCollider2D     │  │
│  │  PlayerController  │  │  ← 脚本也是 Component
│  └───────────────────┘  │
└─────────────────────────┘

Godot:  Node Tree（层级树）
┌─────────────────────────┐
│  CharacterBody2D (Root)  │  ← 根节点本身就是物理体
│  ├── AnimatedSprite2D    │  ← 子节点 = Unity 的 Component
│  ├── CollisionShape2D    │
│  └── Camera2D            │
└─────────────────────────┘
```

**关键区别**：
- Unity 的 Component 是**扁平挂载**在 GameObject 上的
- Godot 的子节点是**层级关系**，形成树状结构
- Unity 需要 `GetComponent<T>()` 获取引用；Godot 用 `GetNode<T>("path")`

### 1.2 脚本继承

```csharp
// Unity: 所有脚本继承 MonoBehaviour
public class PlayerController2D : MonoBehaviour { }

// Godot: 脚本继承对应的节点类型
public partial class Player : CharacterBody2D { }
public partial class Coin : Area2D { }
public partial class GameManager : Node { }
```

**影响**：
- Godot 的脚本**自带节点能力**——Player 继承 CharacterBody2D，天然拥有 `MoveAndSlide()`、`IsOnFloor()` 等方法
- Unity 的脚本需要通过 `GetComponent<Rigidbody2D>()` 获取物理组件

---

## 2. 玩家控制器对比

### 2.1 地面检测

```csharp
// ═══ Unity ═══
// 需要手动创建 GroundCheck 空物体 + OverlapCircle
[SerializeField] private Transform groundCheck;
[SerializeField] private float groundCheckRadius = 0.15f;
[SerializeField] private LayerMask groundLayer;

isGrounded = Physics2D.OverlapCircle(
    groundCheck.position, groundCheckRadius, groundLayer
);

// ═══ Godot ═══
// 内置方法，一行搞定
bool grounded = IsOnFloor();
```

| 对比 | Unity | Godot |
|------|-------|-------|
| 代码量 | 3 行 + 配置 | 1 行 |
| 精度 | 可调半径 | 基于上一帧碰撞 |
| 灵活性 | 可自定义检测形状 | 固定逻辑 |
| 额外节点 | 需要 GroundCheck 空物体 | 不需要 |

### 2.2 移动

```csharp
// ═══ Unity（FixedUpdate）═══
rb.velocity = new Vector2(
    horizontalInput * moveSpeed,
    rb.velocity.y
);

// ═══ Godot（_PhysicsProcess）═══
float direction = Input.GetAxis("move_left", "move_right");
Velocity = new Vector2(direction * Speed, Velocity.Y);
MoveAndSlide();  // 必须显式调用
```

| 对比 | Unity | Godot |
|------|-------|-------|
| 物理引擎 | Rigidbody2D 自动处理 | 需要调用 MoveAndSlide() |
| 速度属性 | `rb.velocity` | `Velocity`（继承自 CharacterBody2D） |
| 碰撞处理 | 自动 | MoveAndSlide 自动滑动 |

### 2.3 跳跃

```csharp
// ═══ Unity ═══
rb.velocity = new Vector2(rb.velocity.x, jumpForce);
// Y 轴向上为正，所以 jumpForce 是正值

// ═══ Godot ═══
Velocity = new Vector2(Velocity.X, -JumpForce);
// Y 轴向下为正，所以需要取负值
```

**这是最容易出错的地方！**

| 引擎 | Y 轴正方向 | 跳跃赋值 | 重力方向 |
|------|-----------|---------|---------|
| Unity 2D | 向上 | `velocity.y = +force` | `gravityScale > 0` |
| Godot 2D | 向下 | `Velocity.Y = -force` | `Gravity > 0`（手动加） |

### 2.4 动画

```csharp
// ═══ Unity（Animator 状态机）═══
animator.SetFloat(AnimSpeed, Mathf.Abs(horizontalInput));
animator.SetBool(AnimIsGrounded, isGrounded);
animator.SetFloat(AnimYVelocity, rb.velocity.y);
// 需要在编辑器中配置 Animator Controller、状态、过渡条件

// ═══ Godot（AnimatedSprite2D）═══
if (!IsOnFloor())
    _animatedSprite.Play(Velocity.Y < 0 ? "jump" : "fall");
else if (Mathf.Abs(Velocity.X) > 10)
    _animatedSprite.Play("run");
else
    _animatedSprite.Play("idle");
// 需要在编辑器中配置 SpriteFrames
```

| 对比 | Unity Animator | Godot AnimatedSprite2D |
|------|---------------|----------------------|
| 复杂度 | 高（状态机 + 参数 + 过渡） | 低（直接播放动画名） |
| 灵活性 | 非常强（Blend Tree、子状态机） | 基础（适合简单动画） |
| 适用场景 | 复杂动画逻辑 | 简单帧动画 |
| 替代方案 | — | AnimationPlayer（更强大） |

---

## 3. 金币收集对比

### 3.1 触发检测

```csharp
// ═══ Unity ═══
// 回调方法，Unity 自动调用
private void OnTriggerEnter2D(Collider2D other)
{
    if (!other.CompareTag("Player")) return;
    // ...
}

// ═══ Godot ═══
// 信号连接，需要在 _Ready 中显式连接
public override void _Ready()
{
    BodyEntered += OnBodyEntered;
}

private void OnBodyEntered(Node2D body)
{
    if (!body.IsInGroup("player")) return;
    // ...
}
```

| 对比 | Unity | Godot |
|------|-------|-------|
| 连接方式 | 隐式（方法名约定） | 显式（信号连接） |
| 可读性 | 方法名即说明 | 需要找连接代码 |
| 类型安全 | Collider2D | Node2D（需要类型检查） |
| 编辑器可视化 | ❌ | ✅ 信号面板可连接 |

### 3.2 判断玩家

```csharp
// ═══ Unity ═══
other.CompareTag("Player")
// 需要在 Inspector 中设置 Tag

// ═══ Godot ═══
body.IsInGroup("player")
// 需要在 _Ready 中 AddToGroup("player")
```

---

## 4. 巡逻敌人对比

### 4.1 边沿检测

```csharp
// ═══ Unity（代码射线）═══
RaycastHit2D edgeHit = Physics2D.Raycast(
    edgeCheck.position, Vector2.down, edgeCheckDistance, groundLayer
);
if (edgeHit.collider == null) Flip();

// ═══ Godot（RayCast2D 节点）═══
if (!_edgeCheck.IsColliding()) Flip();
```

| 对比 | Unity Physics2D.Raycast | Godot RayCast2D |
|------|------------------------|-----------------|
| 实现方式 | 代码调用 | 节点（编辑器可视化） |
| 配置 | 代码参数 | 编辑器属性 |
| 调试 | OnDrawGizmos 手动绘制 | 编辑器自动显示射线 |
| 性能 | 每帧调用一次 | 引擎内部持续检测 |
| 灵活性 | 非常灵活 | 配置后固定 |

### 4.2 踩头判定

```csharp
// ═══ Unity（精确碰撞法线）═══
ContactPoint2D contact = collision.GetContact(0);
bool isStomped = collision.relativeVelocity.y < stompThreshold
                 && contact.normal.y > 0.5f;

// ═══ Godot（位置 + 速度判断）═══
bool isStomped = player.Velocity.Y > 0  // 玩家正在下落
                 && playerPos.Y < enemyPos.Y - 8;  // 玩家在上方
```

| 对比 | Unity | Godot |
|------|-------|-------|
| 精度 | 高（碰撞法线） | 中（位置比较） |
| API | GetContact(0).normal | 无直接等效 |
| 可靠性 | 非常可靠 | 需要调阈值 |

> **注意**：Godot 的 `GetSlideCollision()` 返回的 `KinematicCollision2D` 也有 `GetNormal()` 方法，但在 `MoveAndSlide` 上下文中，敌人和玩家的碰撞信息不如 Unity 的 `Collision2D.GetContact()` 精确。

---

## 5. 游戏管理器对比

### 5.1 单例模式

```csharp
// ═══ Unity（手动单例 + DontDestroyOnLoad）═══
public static GameManager Instance { get; private set; }

private void Awake()
{
    if (Instance == null)
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    else
    {
        Destroy(gameObject);  // 销毁重复实例
    }
}

// ═══ Godot（Autoload）═══
// 在 项目设置 > Autoload 中注册即可
// 脚本中只需：
public static GameManager Instance { get; private set; }

public override void _Ready()
{
    Instance = this;
    // Autoload 自动跨场景，无需 DontDestroyOnLoad
}
```

| 对比 | Unity | Godot |
|------|-------|-------|
| 配置方式 | 代码中实现 | 项目设置中注册 |
| 跨场景 | DontDestroyOnLoad | 自动（Autoload 特性） |
| 重复实例 | 需要手动检查和销毁 | 自动处理 |
| 代码量 | ~15 行 | ~5 行 |
| 出错概率 | 较高（容易忘记销毁） | 极低 |

### 5.2 事件系统

```csharp
// ═══ Unity（C# event）═══
public event System.Action<int> OnScoreChanged;
OnScoreChanged?.Invoke(Score);

// UI 订阅
GameManager.Instance.OnScoreChanged += UpdateScoreDisplay;

// ═══ Godot（Signal）═══
[Signal]
public delegate void ScoreChangedEventHandler(int newScore);
EmitSignal(SignalName.ScoreChanged, _score);

// UI 连接
GameManager.Instance.ScoreChanged += OnScoreChanged;
```

| 对比 | Unity C# event | Godot Signal |
|------|----------------|-------------|
| 定义语法 | `event Action<T>` | `[Signal] delegate` |
| 发射语法 | `event?.Invoke(args)` | `EmitSignal(SignalName.X, args)` |
| 类型安全 | ✅ 泛型 | ✅ 带参数委托 |
| 编辑器支持 | ❌ 纯代码 | ✅ 信号面板可视化 |
| 性能 | 更快（直接调用） | 略慢（需要 Marshal） |

### 5.3 场景切换

```csharp
// ═══ Unity ═══
SceneManager.LoadScene("Level01");           // 按名称
SceneManager.LoadScene(1);                   // 按 Build Index
SceneManager.LoadScene(                      // 当前场景
    SceneManager.GetActiveScene().buildIndex
);

// ═══ Godot ═══
GetTree().ChangeSceneToFile("res://Scenes/Level01.tscn");  // 按路径
GetTree().ReloadCurrentScene();                              // 重新加载
```

| 对比 | Unity | Godot |
|------|-------|-------|
| 标识方式 | 名称或 Build Index | 文件路径 |
| Build Settings | 需要手动添加场景 | 不需要 |
| 灵活性 | 需要维护 Build List | 直接用路径 |

### 5.4 暂停

```csharp
// ═══ Unity ═══
Time.timeScale = 0f;   // 暂停
Time.timeScale = 1f;   // 恢复

// ═══ Godot ═══
GetTree().Paused = true;   // 暂停
GetTree().Paused = false;  // 恢复
// 注意：需要设置 UI 节点的 ProcessMode = Always
// 否则暂停时 UI 也无法响应
```

---

## 6. UI 系统对比

### 6.1 文本显示

```csharp
// ═══ Unity ═══
using TMPro;
[SerializeField] private TextMeshProUGUI scoreText;
scoreText.text = $"Score: {score}";

// ═══ Godot ═══
private Label _scoreLabel;
_scoreLabel = GetNode<Label>("HUD/ScoreLabel");
_scoreLabel.Text = $"Score: {score}";
```

### 6.2 按钮

```csharp
// ═══ Unity ═══
button.onClick.AddListener(OnButtonClicked);
// 或在 Inspector 中拖拽绑定

// ═══ Godot ═══
button.Pressed += OnButtonClicked;
```

### 6.3 布局系统

| 对比 | Unity uGUI | Godot Control |
|------|-----------|---------------|
| 根节点 | Canvas | CanvasLayer |
| 定位 | RectTransform + Anchor | Anchors + Offset |
| 自适应 | Canvas Scaler | AnchorsPresets |
| 布局组件 | HorizontalLayoutGroup | HBoxContainer |
| | VerticalLayoutGroup | VBoxContainer |
| | GridLayoutGroup | GridContainer |

---

## 7. 输入系统对比

```csharp
// ═══ Unity ═══
Input.GetAxisRaw("Horizontal")           // -1, 0, 1
Input.GetButtonDown("Jump")               // 刚按下
Input.GetButtonUp("Jump")                 // 刚松开
Input.GetButton("Jump")                   // 持续按住

// ═══ Godot ═══
Input.GetAxis("move_left", "move_right")  // -1 到 1 的浮点
Input.IsActionJustPressed("jump")         // 刚按下
Input.IsActionJustReleased("jump")        // 刚松开
Input.IsActionPressed("jump")             // 持续按住
```

| 对比 | Unity | Godot |
|------|-------|-------|
| 配置方式 | Input Manager（旧）/ Input System（新） | 项目设置 > 输入映射 |
| 轴定义 | 预定义 Horizontal/Vertical | 自定义动作名 |
| 按键绑定 | Inspector 中配置 | 项目设置中配置 |
| 手柄支持 | 内置 | 内置 |

---

## 8. 对象销毁对比

```csharp
// ═══ Unity ═══
Destroy(gameObject);           // 立即标记销毁（帧末执行）
Destroy(gameObject, 2f);       // 延迟 2 秒销毁

// ═══ Godot ═══
QueueFree();                   // 帧末销毁（等效 Destroy）
GetTree().CreateTimer(2.0).Timeout += QueueFree;  // 延迟销毁
```

| 对比 | Unity | Godot |
|------|-------|-------|
| 即时销毁 | `Destroy()` | `QueueFree()` |
| 延迟销毁 | `Destroy(obj, delay)` | `CreateTimer + QueueFree` |
| 销毁时机 | 帧末 | 帧末 |
| 禁用碰撞 | `collider.enabled = false` | `SetDeferred("disabled", true)` |

---

## 9. 查找对象对比

```csharp
// ═══ Unity ═══
FindObjectsOfType<Coin>().Length           // 查找所有金币
GameObject.FindWithTag("Player")           // 按 Tag 查找
transform.Find("ChildName")                // 查找子物体

// ═══ Godot ═══
GetTree().GetNodesInGroup("coins").Count   // 按分组查找
GetNode<Player>("/root/Level/Player")      // 按路径查找
GetNode<Node2D>("ChildName")               // 查找子节点
```

---

## 10. 协程 vs 定时器

```csharp
// ═══ Unity（Coroutine）═══
IEnumerator DelayedAction(float delay)
{
    yield return new WaitForSeconds(delay);
    // 执行操作
}
StartCoroutine(DelayedAction(2f));

// ═══ Godot（SceneTree.CreateTimer）═══
GetTree().CreateTimer(2.0).Timeout += () =>
{
    // 执行操作
};
```

| 对比 | Unity Coroutine | Godot Timer |
|------|----------------|-------------|
| 语法 | IEnumerator + yield | Lambda + 信号 |
| 暂停行为 | 受 Time.timeScale 影响 | 受 SceneTree.Paused 影响 |
| 灵活性 | 非常强（多步 yield） | 基础（单次超时） |
| 替代方案 | UniTask（第三方） | Tween（动画） |

---

## 11. 性能对比

| 维度 | Unity | Godot | 说明 |
|------|-------|-------|------|
| 2D 渲染 | 良好 | 优秀 | Godot 2D 引擎独立优化 |
| 3D 渲染 | 优秀 | 良好 | Unity 3D 管线更成熟 |
| 物理 | PhysX（精确） | Godot Physics（够用） | 复杂物理选 Unity |
| 脚本性能 | IL2CPP（快） | .NET（良好） | 两者都够用 |
| 内存占用 | 较高 | 较低 | Godot 更轻量 |
| 启动速度 | 慢 | 快 | Godot 编辑器秒开 |
| 构建大小 | 较大 | 较小 | Godot 导出包更小 |

---

## 12. 总结：核心差异一句话

| 维度 | 一句话总结 |
|------|-----------|
| 架构 | Unity = 扁平组件；Godot = 层级节点树 |
| 物理 | Unity Rigidbody2D 自动驱动；Godot CharacterBody2D 手动 MoveAndSlide |
| 地面检测 | Unity 需要 OverlapCircle；Godot 内置 IsOnFloor() |
| 事件 | Unity 用 C# event；Godot 用 Signal（可编辑器可视化） |
| 单例 | Unity 用 DontDestroyOnLoad；Godot 用 Autoload（更优雅） |
| 场景 | Unity 二进制 .unity；Godot 纯文本 .tscn（Git 友好） |
| Y 轴 | Unity 向上为正；Godot 向下为正 |
| 销毁 | Unity Destroy()；Godot QueueFree() |
| 动画 | Unity Animator 状态机；Godot AnimatedSprite2D 直接播放 |
| 输入 | Unity Input.GetAxis；Godot Input.IsActionPressed |

---

## 最终建议

> **两个引擎都能做出好游戏。** 选择取决于项目需求，不是"哪个更好"。
>
> 如果你是独立开发者，做 2D 游戏，预算有限 → **Godot**
> 如果你做 3D 游戏，需要成熟生态，商业项目 → **Unity**
>
> 通过本教程的双引擎学习，你已经具备了在两个引擎之间自由切换的能力。
> **这才是最有价值的技能。**
