# Godot vs Unity 全面对比表

> 本文档详细对比 Godot 4 和 Unity 2022+ 的各个方面，帮助开发者根据项目需求选择合适的引擎。

---

## 1. 基本信息

| 对比项 | Godot 4 | Unity 2022+ |
|--------|---------|-------------|
| **开发商** | Godot 基金会（开源社区） | Unity Technologies |
| **首次发布** | 2014 年 | 2005 年 |
| **最新版本** | 4.x | 2022.3 LTS / 2023.x |
| **许可证** | MIT（完全免费） | 商业收费（按收入抽成） |
| **源码** | 完全开源 | 部分开源（核心闭源） |
| **编辑器大小** | ~40MB | ~3GB+ |
| **启动速度** | 秒开 | 较慢（需加载项目） |
| **平台支持** | Windows/Mac/Linux | Windows/Mac/Linux |

---

## 2. 架构设计

### 2.1 核心架构

| 对比项 | Godot | Unity |
|--------|-------|-------|
| **核心概念** | 节点树（Node Tree） | GameObject + Component |
| **基本单元** | Node（节点） | GameObject |
| **组合方式** | 层级父子关系 | 扁平组件挂载 |
| **复用单元** | Scene（场景可嵌套） | Prefab |
| **脚本绑定** | 脚本即节点 | 脚本是组件 |

### 2.2 架构图对比

```
Unity: GameObject + Component
┌─────────────────────────────────┐
│         GameObject              │
│  ┌───────────────────────────┐  │
│  │  Transform                │  │
│  │  SpriteRenderer           │  │
│  │  Rigidbody2D              │  │
│  │  BoxCollider2D            │  │
│  │  MyScript : MonoBehaviour │  │
│  └───────────────────────────┘  │
└─────────────────────────────────┘

Godot: Node Tree
┌─────────────────────────────────┐
│      CharacterBody2D (Root)     │
│  ┌───────────────────────────┐  │
│  │  Sprite2D (Child)         │  │
│  │  CollisionShape2D (Child) │  │
│  │  Camera2D (Child)         │  │
│  └───────────────────────────┘  │
└─────────────────────────────────┘
```

### 2.3 优劣分析

| 方面 | Godot 优势 | Unity 优势 |
|------|-----------|-----------|
| **组合** | 节点树更直观，层级关系清晰 | 组件扁平化，简单对象更简洁 |
| **复用** | 场景嵌套更强大 | Prefab 更成熟，变体支持好 |
| **学习** | 概念更统一（一切皆节点） | 概念更分离（GameObject ≠ Component） |
| **灵活性** | 节点可自由组合 | 组件可动态添加/移除 |

---

## 3. 脚本语言

### 3.1 语言支持

| 语言 | Godot | Unity |
|------|-------|-------|
| **C#** | ✅ 支持（.NET 版本） | ✅ 主要语言 |
| **GDScript** | ✅ 内置（类似 Python） | ❌ 不支持 |
| **C++** | ✅ GDExtension | ✅ 有限支持 |
| **Visual Script** | ❌ 已移除 | ✅ Bolt / Visual Scripting |
| **JavaScript** | ❌ 不支持 | ❌ 不支持 |

### 3.2 C# 对比

| 对比项 | Godot C# | Unity C# |
|--------|----------|----------|
| **运行时** | .NET 6+ | Mono / IL2CPP |
| **热重载** | ✅ 支持 | ✅ 支持 |
| **性能** | 接近原生 | Mono 较慢，IL2CPP 接近原生 |
| **API 风格** | 蛇形命名（get_node） | 驼峰命名（GetComponent） |
| **代码生成** | 需要构建 | 自动编译 |
| **调试** | VS Code / Rider | Visual Studio / Rider |

### 3.3 脚本结构对比

**Unity MonoBehaviour**:
```csharp
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(h * speed, rb.velocity.y);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Coin"))
        {
            // 收集金币
        }
    }
}
```

**Godot Node (C#)**:
```csharp
using Godot;

public partial class PlayerController : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 300.0f;

    public override void _Ready()
    {
        // 初始化
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        float h = Input.GetAxis("move_left", "move_right");
        velocity.X = h * Speed;

        Velocity = velocity;
        MoveAndSlide();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Coin"))
        {
            // 收集金币
        }
    }
}
```

---

## 4. 生命周期方法

### 4.1 完整对照表

| Unity | Godot | 调用时机 |
|-------|-------|----------|
| `Awake()` | `_Ready()` | 节点进入场景树 |
| `Start()` | `_Ready()` | Godot 只有一个初始化方法 |
| `Update()` | `_Process(double delta)` | 每帧调用 |
| `FixedUpdate()` | `_PhysicsProcess(double delta)` | 物理帧调用 |
| `LateUpdate()` | 无直接对应 | 用 `_Process` + 排序代替 |
| `OnEnable()` | `_EnterTree()` | 进入场景树 |
| `OnDisable()` | `_ExitTree()` | 离开场景树 |
| `OnDestroy()` | `_ExitTree()` 或 `_Notification` | 节点被销毁 |
| `OnApplicationPause()` | `_Notification(AppFocus)` | 应用暂停 |
| `OnApplicationQuit()` | `_Notification(WMCloseRequest)` | 应用退出 |

### 4.2 特殊方法

| Unity | Godot | 说明 |
|-------|-------|------|
| `OnValidate()` | 无直接对应 | 编辑器中属性改变时调用 |
| `Reset()` | 无直接对应 | 脚本首次附加时调用 |
| `OnDrawGizmos()` | `_Draw()` | 绘制调试信息 |
| `Coroutine` | `await ToSignal()` | 异步等待 |

---

## 5. 节点/组件类型对照

### 5.1 2D 对照表

| Unity | Godot | 说明 |
|-------|-------|------|
| `Transform` | `Node2D` | 2D 变换（位置、旋转、缩放） |
| `SpriteRenderer` | `Sprite2D` | 2D 精灵渲染 |
| `Rigidbody2D` | `RigidBody2D` | 2D 刚体 |
| `CharacterController` | `CharacterBody2D` | 角色控制器 |
| `BoxCollider2D` | `CollisionShape2D` + `RectangleShape2D` | 矩形碰撞体 |
| `CircleCollider2D` | `CollisionShape2D` + `CircleShape2D` | 圆形碰撞体 |
| `PolygonCollider2D` | `CollisionPolygon2D` | 多边形碰撞体 |
| `Tilemap` | `TileMap` | 瓦片地图 |
| `Camera` | `Camera2D` | 2D 摄像机 |
| `AudioSource` | `AudioStreamPlayer2D` | 2D 音频 |
| `Animator` | `AnimationPlayer` | 动画播放器 |
| `ParticleSystem` | `GPUParticles2D` | 粒子系统 |
| `Canvas` | `CanvasLayer` | UI 画布 |
| `Button` | `Button` | UI 按钮 |
| `TextMeshPro` | `Label` | 文本标签 |
| `Image` | `TextureRect` | 图片显示 |

### 5.2 3D 对照表

| Unity | Godot | 说明 |
|-------|-------|------|
| `Transform` | `Node3D` | 3D 变换 |
| `MeshRenderer` | `MeshInstance3D` | 3D 网格渲染 |
| `Rigidbody` | `RigidBody3D` | 3D 刚体 |
| `CharacterController` | `CharacterBody3D` | 3D 角色控制器 |
| `BoxCollider` | `CollisionShape3D` + `BoxShape3D` | 盒子碰撞体 |
| `SphereCollider` | `CollisionShape3D` + `SphereShape3D` | 球体碰撞体 |
| `Camera` | `Camera3D` | 3D 摄像机 |
| `Light` | `DirectionalLight3D` / `OmniLight3D` | 灯光 |
| `AudioSource` | `AudioStreamPlayer3D` | 3D 音频 |
| `Terrain` | `Terrain3D`（插件） | 地形 |

---

## 6. 物理系统

### 6.1 物理引擎

| 对比项 | Godot | Unity |
|--------|-------|-------|
| **2D 物理** | Godot Physics 2D | Box2D |
| **3D 物理** | Godot Physics 3D / Jolt | PhysX |
| **射线检测** | `RayCast2D` 节点 / `SpaceState` | `Physics.Raycast()` |
| **碰撞层** | Layer + Mask（20 层） | Layer + Mask（32 层） |
| **碰撞检测** | `Area2D` 信号 | `OnTriggerEnter` 回调 |

### 6.2 物理节点对比

| Unity | Godot | 说明 |
|-------|-------|------|
| `Rigidbody2D` | `RigidBody2D` | 受物理引擎控制 |
| `Kinematic` 模式 | `CharacterBody2D` | 代码控制运动 |
| `Static` 模式 | `StaticBody2D` | 静态碰撞体 |
| `Area2D` | `Area2D` | 区域检测（Trigger） |
| `BoxCollider2D` | `CollisionShape2D` | 碰撞形状 |

### 6.3 碰撞检测对比

**Unity**:
```csharp
void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        // 处理碰撞
    }
}
```

**Godot**:
```csharp
// 需要先在编辑器中连接信号，或在代码中连接
public override void _Ready()
{
    BodyEntered += OnBodyEntered;
}

private void OnBodyEntered(Node2D body)
{
    if (body.IsInGroup("Player"))
    {
        // 处理碰撞
    }
}
```

---

## 7. 输入系统

### 7.1 输入方式对比

| Unity | Godot | 说明 |
|-------|-------|------|
| `Input.GetKey(KeyCode.W)` | `Input.IsKeyPressed(Key.W)` | 键盘按键 |
| `Input.GetAxis("Horizontal")` | `Input.GetAxis("left", "right")` | 轴输入 |
| `Input.GetButtonDown("Jump")` | `Input.IsActionJustPressed("jump")` | 按钮按下 |
| `Input.GetButton("Fire1")` | `Input.IsActionPressed("fire")` | 按钮持续 |
| `Input.GetMouseButton(0)` | `Input.IsMouseButtonPressed(MouseButton.Left)` | 鼠标按钮 |
| `Input.mousePosition` | `GetGlobalMousePosition()` | 鼠标位置 |

### 7.2 输入映射

**Unity**:
```
Edit > Project Settings > Input Manager
- Horizontal (A/D, ←/→)
- Vertical (W/S, ↑/↓)
- Jump (Space)
- Fire1 (Ctrl, Mouse0)
```

**Godot**:
```
项目 > 项目设置 > 输入映射
- move_left (A, ←)
- move_right (D, →)
- move_up (W, ↑)
- move_down (S, ↓)
- jump (Space)
- fire (Ctrl, 鼠标左键)
```

### 7.3 代码对比

**Unity**:
```csharp
float h = Input.GetAxis("Horizontal");
if (Input.GetButtonDown("Jump"))
{
    // 跳跃
}
```

**Godot**:
```csharp
float h = Input.GetAxis("move_left", "move_right");
if (Input.IsActionJustPressed("jump"))
{
    // 跳跃
}
```

---

## 8. 场景管理

### 8.1 场景切换

| Unity | Godot |
|-------|-------|
| `SceneManager.LoadScene("Level01")` | `GetTree().ChangeSceneToFile("res://Scenes/Level01.tscn")` |
| `SceneManager.LoadScene(1)` | `GetTree().ChangeSceneToFile("res://Scenes/Level01.tscn")` |
| `SceneManager.GetActiveScene()` | `GetTree().CurrentScene` |
| `SceneManager.LoadSceneAsync()` | `ResourceLoader.LoadThreadedRequest()` |

### 8.2 场景持久化

**Unity**:
```csharp
DontDestroyOnLoad(gameObject);
```

**Godot**:
```csharp
// 方式一：Autoload（自动加载单例）
// 项目 > 项目设置 > Autoload > 添加脚本

// 方式二：手动管理
public override void _Ready()
{
    // 节点不会自动销毁，需要手动管理
}
```

---

## 9. 动画系统

### 9.1 动画对比

| 对比项 | Godot | Unity |
|--------|-------|-------|
| **动画编辑器** | AnimationPlayer | Animator + Animation |
| **状态机** | AnimationTree（StateMachine） | Animator Controller |
| **混合树** | AnimationTree（BlendTree） | Blend Tree |
| **骨骼动画** | Skeleton2D / Skeleton3D | Animator + Avatar |
| **Tween** | Tween 节点 | DOTween（第三方） |

### 9.2 代码对比

**Unity**:
```csharp
animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
animator.SetBool("IsGrounded", isGrounded);
animator.SetTrigger("Jump");
```

**Godot**:
```csharp
// AnimationTree 方式
var stateMachine = (AnimationNodeStateMachinePlayback)animTree.Get("parameters/playback");
stateMachine.Travel("Run");

// AnimationPlayer 方式
animationPlayer.Play("Run");
```

---

## 10. UI 系统

### 10.1 UI 对比

| Unity | Godot | 说明 |
|-------|-------|------|
| `Canvas` | `CanvasLayer` | UI 画布 |
| `Button` | `Button` | 按钮 |
| `TextMeshPro` | `Label` | 文本 |
| `Image` | `TextureRect` | 图片 |
| `Slider` | `HSlider` / `VSlider` | 滑块 |
| `Toggle` | `CheckBox` | 复选框 |
| `InputField` | `LineEdit` / `TextEdit` | 输入框 |
| `ScrollView` | `ScrollContainer` | 滚动视图 |
| `GridLayout` | `GridContainer` | 网格布局 |
| `HorizontalLayout` | `HBoxContainer` | 水平布局 |
| `VerticalLayout` | `VBoxContainer` | 垂直布局 |

### 10.2 布局系统

**Unity**:
- 使用 RectTransform + Anchor
- Layout Group 组件
- Canvas Scaler 适配

**Godot**:
- 使用 Control 节点 + Anchor
- Container 节点自动布局
- Stretch Mode 适配

---

## 11. 资源管理

### 11.1 资源类型

| Unity | Godot | 说明 |
|-------|-------|------|
| `Texture2D` | `Texture2D` | 纹理 |
| `Sprite` | `Sprite2D` | 精灵 |
| `AudioClip` | `AudioStream` | 音频 |
| `Material` | `Material` | 材质 |
| `Mesh` | `Mesh` | 网格 |
| `AnimationClip` | `Animation` | 动画 |
| `ScriptableObject` | `Resource` | 自定义资源 |
| `Prefab` | `Scene (.tscn)` | 预制件/场景 |

### 11.2 资源加载

**Unity**:
```csharp
// 同步加载
Texture2D tex = Resources.Load<Texture2D>("icon");

// 异步加载
ResourceRequest request = Resources.LoadAsync<Texture2D>("icon");

// Addressables
var handle = Addressables.LoadAssetAsync<Texture2D>("icon");
```

**Godot**:
```csharp
// 同步加载
var texture = GD.Load<Texture2D>("res://icon.png");

// 预加载
var texture = ResourceLoader.Load<Texture2D>("res://icon.png");

// 异步加载
ResourceLoader.LoadThreadedRequest("res://icon.png");
```

---

## 12. 信号/事件系统

### 12.1 对比

| 对比项 | Godot Signal | Unity Event |
|--------|-------------|-------------|
| **定义** | `[Signal]` + delegate | `public event Action` |
| **连接** | `node.Signal += handler` | `event += handler` |
| **编辑器可视化** | ✅ 信号面板 | UnityEvent 需要序列化 |
| **类型安全** | ✅ 带参数的委托 | 需要自定义类 |
| **跨场景** | ✅ 自动断开 | 需要手动管理 |
| **内置信号** | 丰富（碰撞、UI、物理） | 较少 |

### 12.2 代码对比

**Unity**:
```csharp
// 定义事件
public event Action<int> OnScoreChanged;

// 触发事件
OnScoreChanged?.Invoke(score);

// 监听事件
gameManager.OnScoreChanged += UpdateUI;
```

**Godot**:
```csharp
// 定义信号
[Signal]
public delegate void ScoreChangedEventHandler(int newScore);

// 发射信号
EmitSignal(SignalName.ScoreChanged, score);

// 连接信号
gameManager.ScoreChanged += UpdateUI;
```

---

## 13. 性能对比

### 13.1 编辑器性能

| 对比项 | Godot | Unity |
|--------|-------|-------|
| **启动速度** | 秒开 | 较慢（需加载项目） |
| **内存占用** | ~100MB | ~1GB+ |
| **编辑器大小** | ~40MB | ~3GB+ |
| **项目加载** | 快 | 较慢 |

### 13.2 运行时性能

| 对比项 | Godot | Unity |
|--------|-------|-------|
| **2D 性能** | 优秀（独立 2D 引擎） | 良好 |
| **3D 性能** | 良好（Vulkan） | 优秀（URP/HDRP） |
| **C# 性能** | .NET 6+，接近原生 | Mono 较慢，IL2CPP 接近原生 |
| **GDScript 性能** | 解释型，较慢 | N/A |
| **物理性能** | 良好 | 优秀（PhysX） |

### 13.3 优化建议

| 场景 | 推荐引擎 | 原因 |
|------|----------|------|
| 2D 小游戏 | Godot | 轻量、快速、2D 性能好 |
| 3D 大型游戏 | Unity | 3D 渲染更成熟、资源更多 |
| 移动端游戏 | 都可以 | 都有良好的移动端支持 |
| Web 游戏 | Godot | 导出包更小 |
| 独立游戏 | Godot | 免费、轻量、快速迭代 |
| 商业游戏 | Unity | 生态更成熟、工具链更完善 |

---

## 14. 生态和社区

### 14.1 资源对比

| 对比项 | Godot | Unity |
|--------|-------|-------|
| **官方示例** | GitHub 丰富 | Asset Store 示例 |
| **第三方资源** | 逐渐增长 | 最丰富 |
| **教程数量** | 快速增长 | 最多 |
| **Asset Store** | Godot Asset Library（免费） | Unity Asset Store（付费为主） |
| **插件系统** | GDExtension / 插件 | Package Manager |
| **社区活跃度** | 快速增长 | 最活跃 |

### 14.2 学习资源

**Godot**:
- [官方文档](https://docs.godotengine.org/)
- [官方示例](https://github.com/godotengine/godot-demo-projects)
- [Godot Q&A](https://ask.godotengine.org/)
- [Reddit r/godot](https://www.reddit.com/r/godot/)

**Unity**:
- [官方文档](https://docs.unity3d.com/)
- [Unity Learn](https://learn.unity.com/)
- [Unity Forum](https://forum.unity.com/)
- [Asset Store](https://assetstore.unity.com/)

---

## 15. 许可证和商业模式

### 15.1 许可证对比

| 对比项 | Godot | Unity |
|--------|-------|-------|
| **许可证** | MIT（完全免费） | 商业收费 |
| **源码** | 完全开源 | 部分开源 |
| **收费模式** | 无 | 按安装次数收费（2024 年后） |
| **收入限制** | 无 | 年收入 < $200K 免费 |
| **品牌要求** | 无 | 需要显示 Unity Logo |
| **修改权限** | 可自由修改引擎 | 不可修改核心引擎 |

### 15.2 成本对比

| 项目规模 | Godot 成本 | Unity 成本 |
|----------|-----------|-----------|
| 个人项目 | 免费 | 免费（Personal 版） |
| 小型商业 | 免费 | 按收入抽成 |
| 中型商业 | 免费 | 按收入抽成 + 订阅费 |
| 大型商业 | 免费 | 按收入抽成 + 订阅费 |

---

## 16. 适用场景推荐

### 16.1 选择 Godot 的理由

1. **完全免费**：无任何收费，适合独立开发者
2. **开源**：可以查看和修改引擎源码
3. **轻量**：编辑器小，启动快，适合快速迭代
4. **2D 优先**：2D 引擎独立，性能更好
5. **节点系统**：架构更直观，学习曲线低
6. **GDScript**：简单易学，适合初学者
7. **C# 支持**：.NET 版本支持 C#，性能好

### 16.2 选择 Unity 的理由

1. **生态成熟**：资源最多，教程最全
2. **3D 强大**：3D 渲染更成熟，适合大型项目
3. **行业标准**：就业机会更多
4. **工具链完善**：Profiler、Shader Graph、VFX Graph
5. **平台支持**：导出平台最全
6. **社区最大**：遇到问题更容易找到解决方案

### 16.3 场景推荐表

| 项目类型 | 推荐引擎 | 原因 |
|----------|----------|------|
| 2D 像素游戏 | Godot | 2D 性能好，轻量快速 |
| 2D 平台跳跃 | Godot | 节点系统直观，2D 工具完善 |
| 3D RPG | Unity | 3D 渲染成熟，资源丰富 |
| 3D FPS | Unity | PhysX 物理强大，3D 工具链完善 |
| 移动休闲游戏 | 都可以 | 都有良好支持 |
| Web 小游戏 | Godot | 导出包更小 |
| 独立游戏 | Godot | 免费，快速迭代 |
| 商业游戏 | Unity | 生态成熟，工具链完善 |
| 教育项目 | Godot | 免费，学习曲线低 |
| 原型验证 | Godot | 启动快，快速迭代 |

---

## 17. 迁移指南

### 17.1 Unity → Godot 迁移清单

1. **概念映射**
   - GameObject → Node
   - Component → Node（子节点）
   - Prefab → Scene
   - MonoBehaviour → Node 派生类

2. **脚本转换**
   - `Awake()`/`Start()` → `_Ready()`
   - `Update()` → `_Process(double delta)`
   - `FixedUpdate()` → `_PhysicsProcess(double delta)`
   - `GetComponent<T>()` → `GetNode<T>("path")`
   - `[SerializeField]` → `[Export]`

3. **输入系统**
   - 在项目设置中定义输入映射
   - `Input.GetAxis()` → `Input.GetAxis()`
   - `Input.GetButtonDown()` → `Input.IsActionJustPressed()`

4. **物理系统**
   - Rigidbody2D → RigidBody2D
   - Collider2D → CollisionShape2D
   - OnTriggerEnter → BodyEntered 信号

5. **UI 系统**
   - Canvas → CanvasLayer
   - RectTransform → Control 节点
   - Layout Group → Container 节点

### 17.2 代码转换示例

**Unity PlayerController**:
```csharp
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(h * speed, rb.velocity.y);
    }
}
```

**Godot PlayerController**:
```csharp
using Godot;

public partial class PlayerController : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 300.0f;

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        float h = Input.GetAxis("move_left", "move_right");
        velocity.X = h * Speed;

        Velocity = velocity;
        MoveAndSlide();
    }
}
```

---

## 18. 总结

### 18.1 核心差异

| 方面 | Godot | Unity |
|------|-------|-------|
| **架构** | 节点树 | GameObject + Component |
| **语言** | GDScript + C# | C# |
| **许可证** | MIT（免费） | 商业收费 |
| **2D** | 优秀 | 良好 |
| **3D** | 良好 | 优秀 |
| **生态** | 增长中 | 成熟 |
| **适合** | 2D、独立、开源 | 3D、商业、大型 |

### 18.2 选择建议

**选择 Godot 如果你**：
- 是独立开发者，预算有限
- 主要做 2D 游戏
- 喜欢开源软件
- 想要快速迭代
- 学习游戏开发

**选择 Unity 如果你**：
- 做商业项目，有预算
- 主要做 3D 游戏
- 需要成熟的生态和资源
- 想要就业机会
- 做大型项目

### 18.3 双引擎学习建议

1. **先学一个**：深入学习一个引擎，掌握核心概念
2. **再学另一个**：对比学习，理解差异
3. **根据项目选择**：不同项目可能适合不同引擎
4. **保持开放**：两个引擎都在不断发展

---

**参考资源**:
- [Godot 官方文档](https://docs.godotengine.org/)
- [Unity 官方文档](https://docs.unity3d.com/)
- [Godot vs Unity 对比](https://www.reddit.com/r/gamedev/comments/godot_vs_unity/)
