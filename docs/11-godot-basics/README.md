# 第11章：Part 3 开始 — Godot 入门

> **目标**：安装 Godot 4，熟悉节点系统，创建第一个场景（会旋转的 Sprite），对比 Unity 的工作流。
>
> **实战项目**：用 C# 在 Godot 中创建一个旋转精灵 + 点击移动的交互场景。
>
> **前置知识**：
> - [第01-05章 C# 基础](../01-csharp-basics/) — 变量、类、继承、接口
> - 不需要 Unity 基础（但有 Unity 经验会更好理解对比）

---

## TL;DR

> - Godot 是**开源免费**的游戏引擎，使用**节点（Node）+ 场景（Scene）**架构
> - Godot 4 的 **.NET 版本**支持 C#，API 与 GDScript 完全对等
> - 核心概念：**一切皆节点**，场景是节点树的可复用单元（类似 Unity Prefab）
> - **信号（Signal）**是 Godot 的事件系统，类似 Unity Event 但更强大
> - C# 脚本继承 `Node` 派生类，用 `_Process()` 替代 `Update()`
> - 本章目标：安装 Godot → 创建项目 → 写第一个 C# 脚本 → 旋转精灵 + 点击移动

---

## Godot 是什么？

### 一句话介绍

**Godot** 是一个完全免费、开源的游戏引擎，支持 2D 和 3D 游戏开发。

### 核心特点

| 特点 | 说明 |
|------|------|
| **完全免费** | MIT 许可证，无收费、无抽成、无附加条件 |
| **开源** | 源码在 GitHub 上，可以自由修改 |
| **轻量** | 编辑器只有 ~40MB，无需安装，下载即用 |
| **节点系统** | 独特的架构，比 Unity 的 Component 更直观 |
| **GDScript** | 内置脚本语言，类似 Python，学习曲线低 |
| **C# 支持** | .NET 版本支持 C#，与 Unity 开发体验接近 |
| **2D 优先** | 2D 引擎独立于 3D，性能更好，坐标系更直观 |
| **跨平台** | 导出到 Windows/Mac/Linux/Android/iOS/Web |

### GDScript vs C#

Godot 支持两种主要脚本语言：

| 对比项 | GDScript | C# |
|--------|----------|-----|
| **语法** | 类似 Python | 标准 C# |
| **性能** | 解释型，较慢 | 编译型，更快 |
| **类型系统** | 动态类型（可选静态） | 静态类型 |
| **生态** | Godot 专用 | .NET 生态，大量库可用 |
| **学习曲线** | 非常低 | 需要 C# 基础 |
| **适合场景** | 快速原型、小型项目 | 中大型项目、性能敏感 |
| **社区示例** | 大部分教程和示例 | 逐渐增多 |

**本教程使用 C#**，因为：
1. 你已经学了 5 章 C#，不需要再学新语言
2. C# 性能更好，适合复杂游戏
3. 可以对比 Unity 的 C# 开发体验
4. .NET 生态的库都可以直接用

> **注意**：使用 C# 需要下载 **Godot .NET 版本**（不是标准版本）。标准版本只支持 GDScript。

---

## Godot vs Unity 对比

在深入学习之前，先了解两个引擎的核心差异：

### 架构对比

```
Unity 架构：
┌─────────────────────────────┐
│         Scene               │
│  ┌───────────────────────┐  │
│  │     GameObject        │  │
│  │  ┌─────────────────┐  │  │
│  │  │  Component A    │  │  │
│  │  │  Component B    │  │  │
│  │  │  Component C    │  │  │
│  │  └─────────────────┘  │  │
│  └───────────────────────┘  │
└─────────────────────────────┘

Godot 架构：
┌─────────────────────────────┐
│         Scene (场景)         │
│  ┌───────────────────────┐  │
│  │     Root Node          │  │
│  │     ├── Child Node A   │  │
│  │     ├── Child Node B   │  │
│  │     │   └── Grandchild │  │
│  │     └── Child Node C   │  │
│  └───────────────────────┘  │
└─────────────────────────────┘
```

### 核心差异表

| 对比项 | Unity | Godot |
|--------|-------|-------|
| **架构** | GameObject + Component | 节点树（Node Tree） |
| **核心单元** | GameObject | Node |
| **组合方式** | 扁平组件挂载 | 层级父子关系 |
| **复用单元** | Prefab | Scene（场景可嵌套） |
| **脚本** | MonoBehaviour | Node 派生类 |
| **事件系统** | UnityEvent / C# event | Signal（信号） |
| **场景切换** | SceneManager | SceneTree |
| **物理引擎** | PhysX（3D）/ Box2D（2D） | Godot Physics / Jolt |
| **渲染管线** | URP / HDRP / Built-in | Vulkan / OpenGL |
| **2D 坐标系** | Y 轴向上 | Y 轴向下（屏幕坐标） |
| **单位** | 1 单位 = 1 米（3D） | 像素（2D） |
| **许可证** | 商业收费（按收入抽成） | MIT（完全免费） |
| **编辑器** | 大型，启动慢 | 轻量，秒开 |
| **社区** | 最大，资源最多 | 快速增长，资源逐渐丰富 |
| **适合** | 3D 大型项目、商业游戏 | 2D 游戏、独立游戏、开源项目 |

> 📄 详细对比见 [`examples/godot-unity-comparison.md`](examples/godot-unity-comparison.md)

---

## 安装 Godot 4

### 下载 .NET 版本

> **重要**：必须下载 **.NET 版本**（不是标准版本）才能使用 C#。

1. 访问 [godotengine.org/download](https://godotengine.org/download)
2. 选择 **Godot 4.x .NET**（不是 "Standard"）
3. 下载对应平台的版本

### 平台安装

#### Windows

```
1. 下载 Godot_v4.x-stable_mono_win64.zip
2. 解压到任意目录（如 C:\Godot\）
3. 运行 Godot_v4.x-stable_mono_win64.exe
```

> Godot 是**便携式**的，不需要安装，解压即用。

#### macOS

```
1. 下载 Godot_v4.x-stable_mono_macos.universal.zip
2. 解压，拖入 Applications
3. 首次打开可能需要在 系统设置 > 隐私与安全 中允许
```

#### Linux

```bash
# 方式一：下载官方版本
# 下载 Godot_v4.x-stable_mono_linux.x86_64.zip
unzip Godot_v4.x-stable_mono_linux.x86_64.zip
chmod +x Godot_v4.x-stable_mono_linux.x86_64
./Godot_v4.x-stable_mono_linux.x86_64

# 方式二：Flatpak（如果有的话）
flatpak install flathub org.godotengine.Godot

# 方式三：Snap
sudo snap install godot-4
```

### 验证安装

1. 启动 Godot
2. 看到项目管理器界面
3. 确认标题栏显示 "Godot Engine - .NET"（不是 "Standard"）

### 前置依赖

使用 C# 需要确保已安装：

```bash
# .NET SDK 6.0 或更高
dotnet --version

# 如果没有安装：
# Windows: winget install Microsoft.DotNet.SDK.8
# macOS: brew install dotnet-sdk
# Linux: sudo apt install dotnet-sdk-8.0
```

### IDE 配置

推荐使用 **VS Code** 或 **JetBrains Rider** 编写 C# 代码：

#### VS Code

```bash
# 安装插件
code --install-extension ms-dotnettools.csharp
code --install-extension ms-dotnettools.csdevkit
code --install-extension godot-tools.godot-tools
```

#### JetBrains Rider

1. 安装 Rider
2. 安装 Godot 插件（Settings > Plugins > 搜索 "Godot"）
3. 配置 Godot 路径

---

## 创建第一个 C# 项目

### 步骤 1：新建项目

1. 打开 Godot 项目管理器
2. 点击 **"新建项目"**
3. 项目名称：`MyFirstGodotProject`
4. 项目路径：选择一个空文件夹
5. 渲染器：选择 **"兼容"**（适合 2D 和初学者）
6. 点击 **"创建并编辑"**

### 步骤 2：项目结构

Godot 项目的基本结构：

```
MyFirstGodotProject/
├── .godot/              ← Godot 内部缓存（不要手动修改）
├── project.godot        ← 项目配置文件（类似 Unity 的 ProjectSettings）
├── *.csproj             ← C# 项目文件（自动生成）
├── *.sln                ← 解决方案文件（自动生成）
├── Scenes/              ← 场景文件（.tscn）
├── Scripts/             ← C# 脚本（.cs）
├── Assets/              ← 素材（图片、音频等）
└── .mono/               ← Mono/.NET 缓存
```

> **提示**：Godot 的场景文件 `.tscn` 是纯文本格式，可以用文本编辑器查看和编辑。

### 步骤 3：生成 C# 解决方案

首次创建 C# 脚本时，Godot 会自动生成 `.csproj` 和 `.sln` 文件。

如果没有自动生成：
```
项目 > 工具 > C# > 创建 C# 解决方案
```

---

## Godot 编辑器界面

### 主要面板

```
┌─────────────────────────────────────────────────────────────┐
│  菜单栏: 项目 | 场景 | 2D | 3D | 脚本 | 其他                │
├──────────┬──────────────────────────────┬───────────────────┤
│          │                              │                   │
│  场景树   │       视口 (Viewport)        │    检查器          │
│  (Scene  │                              │  (Inspector)      │
│   Tree)  │    2D / 3D 场景视图          │                   │
│          │                              │  节点属性编辑      │
│          │                              │                   │
├──────────┼──────────────────────────────┼───────────────────┤
│          │                              │                   │
│  文件系统 │       输出 / 调试器          │    音频 / 动画     │
│ (FileSystem)│                            │                   │
└──────────┴──────────────────────────────┴───────────────────┘
```

### 各面板功能

| 面板 | 功能 | Unity 对应 |
|------|------|-----------|
| **场景树** | 显示当前场景的节点层级 | Hierarchy |
| **视口** | 可视化编辑场景 | Scene 视图 |
| **检查器** | 编辑选中节点的属性 | Inspector |
| **文件系统** | 项目文件浏览器 | Project 窗口 |
| **输出** | 打印输出和错误信息 | Console |
| **调试器** | 断点调试 | Debugger |
| **音频** | 音频总线编辑 | Audio Mixer |
| **动画** | 动画编辑器 | Animation 窗口 |

### 切换工作区

顶部标签可以切换不同的编辑模式：

- **2D**：编辑 2D 场景（精灵、UI）
- **3D**：编辑 3D 场景
- **脚本**：代码编辑器（内置，但推荐用外部 IDE）
- **游戏**：运行游戏预览

---

## 核心概念：节点 + 场景

### Node（节点）：一切皆节点

**节点**是 Godot 中最基本的构建单元。**一切皆节点**：
- 精灵图片 → `Sprite2D` 节点
- 碰撞体 → `CollisionShape2D` 节点
- 音频 → `AudioStreamPlayer` 节点
- 摄像机 → `Camera2D` 节点
- 空容器 → `Node2D` 节点
- UI 按钮 → `Button` 节点
- 物理体 → `CharacterBody2D` / `RigidBody2D` 节点

**节点的通用属性**：

| 属性 | 说明 | Unity 对应 |
|------|------|-----------|
| `Name` | 节点名称 | GameObject.name |
| `Position` | 位置 | Transform.position |
| `Rotation` | 旋转（弧度） | Transform.rotation |
| `Scale` | 缩放 | Transform.localScale |
| `Visible` | 是否可见 | Renderer.enabled |
| `ProcessMode` | 处理模式 | MonoBehaviour.enabled |

**节点类型继承树**（部分类）：

```
Node
├── Node2D
│   ├── Sprite2D          ← 2D 精灵
│   ├── Camera2D          ← 2D 摄像机
│   ├── AudioStreamPlayer2D
│   ├── StaticBody2D      ← 静态物理体
│   │   └── AnimatableBody2D
│   ├── CharacterBody2D   ← 角色物理体（类似 Unity CharacterController）
│   ├── RigidBody2D       ← 刚体
│   └── Area2D            ← 区域检测（类似 Unity Trigger）
├── Node3D
│   ├── MeshInstance3D
│   ├── Camera3D
│   └── ...
├── Control               ← UI 节点基类
│   ├── Button
│   ├── Label
│   ├── TextureRect
│   └── ...
└── Node                  ← 基础节点（无视觉表现）
    └── Timer
```

### Scene（场景）：节点树的可复用单元

**场景**是节点树的容器。在 Godot 中，场景有两个含义：

1. **游戏场景**：类似 Unity 的 Scene，是一个关卡/界面
2. **可复用场景**：类似 Unity 的 Prefab，是一组节点的模板

```
场景文件 (.tscn)
├── Root Node
│   ├── Child 1
│   ├── Child 2
│   │   └── Grandchild
│   └── Child 3
```

**场景嵌套**（Godot 独有优势）：

```
Player.tscn（玩家场景）
├── CharacterBody2D
│   ├── Sprite2D
│   ├── CollisionShape2D
│   └── Camera2D

Level01.tscn（关卡场景）
├── Node2D
│   ├── Player ← 实例化 Player.tscn
│   ├── Enemy
│   └── TileMap
```

> **对比 Unity**：Unity 的 Prefab 是"扁平"的组件集合，Godot 的场景是"层级"的节点树。Godot 的场景嵌套更自然、更强大。

### Signal（信号）：Godot 的事件系统

**信号**是 Godot 的观察者模式实现，类似 Unity Event 但更核心：

```csharp
// 连接信号（类似 Unity 的 += 订阅事件）
button.Pressed += OnButtonPressed;

// 自定义信号
[Signal]
public delegate void HealthChangedEventHandler(int newHealth);

// 发射信号
EmitSignal(SignalName.HealthChanged, currentHealth);
```

**内置信号示例**：

| 节点 | 信号 | 触发时机 |
|------|------|----------|
| `Button` | `Pressed` | 按钮被点击 |
| `Area2D` | `BodyEntered` | 物体进入区域 |
| `Area2D` | `BodyExited` | 物体离开区域 |
| `Timer` | `Timeout` | 计时器到期 |
| `CharacterBody2D` | `OnFloor` | 在地面上（每帧） |
| `Node` | `Ready` | 节点进入场景树 |

**信号 vs Unity Event**：

| 对比 | Godot Signal | Unity Event |
|------|-------------|-------------|
| 定义 | `[Signal]` 特性 + delegate | `public event Action` |
| 连接 | `node.Signal += handler` | `event += handler` |
| 编辑器可视化 | ✅ 信号面板 | UnityEvent 需要序列化 |
| 类型安全 | ✅ 带参数的委托 | 需要自定义类 |
| 跨场景 | ✅ 自动断开 | 需要手动管理 |

---

## 第一个 C# 脚本

### 创建节点和脚本

#### 步骤 1：创建 Node2D 根节点

```
场景面板 > + (添加节点) > Node2D
重命名为: Main
```

#### 步骤 2：添加 Sprite2D 子节点

```
选中 Main > + (添加节点) > Sprite2D
重命名为: MySprite
```

#### 步骤 3：给 Sprite2D 添加纹理

在检查器中，找到 `Texture` 属性，拖入一个图片。

> **没有图片？** 可以使用 Godot 内置的默认图标：
> `FileSystem > res://.godot/imported/icon.svg`

#### 步骤 4：创建 C# 脚本

```
选中 MySprite > 检查器 > 脚本 > 新建脚本
语言: C#
路径: res://Scripts/RotatingSprite.cs
```

### RotatingSprite.cs 完整代码

```csharp
using Godot;

/// <summary>
/// 旋转精灵示例 —— 展示 Godot C# 脚本的基本结构
/// </summary>
public partial class RotatingSprite : Sprite2D
{
    // 导出属性（在编辑器检查器中可调节）
    [Export]
    public float RotateSpeed { get; set; } = 2.0f;

    // _Ready: 节点进入场景树时调用（类似 Unity Awake + Start）
    public override void _Ready()
    {
        GD.Print("RotatingSprite 已准备就绪！");
    }

    // _Process: 每帧调用（类似 Unity Update）
    public override void _Process(double delta)
    {
        // 旋转（Rotation 是弧度，不是角度）
        Rotation += RotateSpeed * (float)delta;

        // 如果想用角度：
        // RotationDegrees += RotateSpeed * (float)delta;
    }
}
```

### 代码解析

| 部分 | 说明 | Unity 对应 |
|------|------|-----------|
| `using Godot;` | 引入 Godot 命名空间 | `using UnityEngine;` |
| `partial class` | Godot C# 必须是 partial（热重载用） | 不需要 |
| `: Sprite2D` | 继承 Sprite2D 节点类型 | `: MonoBehaviour` |
| `[Export]` | 在编辑器中暴露属性 | `[SerializeField]` |
| `_Ready()` | 节点准备就绪时调用 | `Start()` |
| `_Process(double delta)` | 每帧调用 | `Update()` |
| `Rotation` | 旋转弧度 | `transform.rotation`（需要 Quaternion） |

### 运行场景

```
按 F5 或点击右上角 ▶ 按钮
提示设置主场景时，选择当前场景
```

你会看到精灵在不断旋转！

---

## Godot C# vs Unity C# 详细对比

如果你有 Unity 经验，这个对照表能帮你快速上手：

### 生命周期方法

| Unity (MonoBehaviour) | Godot (Node 派生类) | 说明 |
|----------------------|---------------------|------|
| `Awake()` | `_Ready()` | 节点进入场景树时调用 |
| `Start()` | `_Ready()` | Godot 只有一个初始化方法 |
| `Update()` | `_Process(double delta)` | 每帧调用 |
| `FixedUpdate()` | `_PhysicsProcess(double delta)` | 物理帧调用 |
| `LateUpdate()` | 无直接对应 | 用 `_Process` + 排序代替 |
| `OnEnable()` | `_EnterTree()` | 进入场景树 |
| `OnDisable()` | `_ExitTree()` | 离开场景树 |
| `OnDestroy()` | `_ExitTree()` 或 `_Notification` | 节点被销毁 |

### 获取组件/节点

| Unity | Godot | 说明 |
|-------|-------|------|
| `GetComponent<T>()` | `GetNode<T>("path")` | 获取子节点 |
| `GetComponentInChildren<T>()` | `GetNode<T>("path")` | Godot 用路径 |
| `GameObject.Find("name")` | `GetNode("/root/Main/Node")` | 绝对路径 |
| `transform.parent` | `GetParent()` | 获取父节点 |
| `transform.Find("child")` | `GetNode("child")` | 获取子节点 |
| `Instantiate(prefab)` | `scene.Instantiate()` | 实例化场景 |

### 输入系统

| Unity | Godot |
|-------|-------|
| `Input.GetKey(KeyCode.W)` | `Input.IsKeyPressed(Key.W)` |
| `Input.GetAxis("Horizontal")` | `Input.GetAxis("move_left", "move_right")` |
| `Input.GetButtonDown("Jump")` | `Input.IsActionJustPressed("jump")` |
| `Input.GetButton("Fire1")` | `Input.IsActionPressed("fire")` |

> **注意**：Godot 的输入需要在**项目设置 > 输入映射**中定义 Action。

### 物理/碰撞

| Unity | Godot | 说明 |
|-------|-------|------|
| `Rigidbody2D` | `RigidBody2D` | 刚体（注意大小写） |
| `BoxCollider2D` | `CollisionShape2D` + `RectangleShape2D` | 碰撞体 |
| `OnCollisionEnter2D()` | `OnBodyEntered` 信号 | 碰撞事件 |
| `OnTriggerEnter2D()` | `OnBodyEntered` 信号（Area2D） | 触发事件 |
| `Physics2D.Raycast()` | `RayCast2D` 节点 或 `SpaceState` | 射线检测 |

### 场景管理

| Unity | Godot |
|-------|-------|
| `SceneManager.LoadScene("name")` | `GetTree().ChangeSceneToFile("res://Scenes/Name.tscn")` |
| `SceneManager.GetActiveScene()` | `GetTree().CurrentScene` |
| `DontDestroyOnLoad()` | 设置节点的 `ProcessMode` 或使用 Autoload |

---

## 实战：旋转精灵 + 点击位置移动

现在我们来做一个更完整的示例：点击鼠标，精灵移动到点击位置。

### 步骤 1：创建场景结构

```
Main (Node2D)
├── Sprite (Sprite2D) ← 绑定 ClickMover.cs
└── Camera2D
```

### 步骤 2：ClickMover.cs

```csharp
using Godot;

/// <summary>
/// 点击移动示例 —— 鼠标点击到哪里，精灵就移动到哪里
/// </summary>
public partial class ClickMover : Sprite2D
{
    // 移动速度
    [Export]
    public float MoveSpeed { get; set; } = 300.0f;

    // 目标位置
    private Vector2 _targetPosition;

    // 是否正在移动
    private bool _isMoving = false;

    public override void _Ready()
    {
        // 初始目标为当前位置
        _targetPosition = Position;
        GD.Print("ClickMover 已准备就绪！点击鼠标移动精灵。");
    }

    public override void _Process(double delta)
    {
        // 检测鼠标点击
        if (Input.IsActionJustPressed("click"))
        {
            // 获取鼠标位置（全局坐标）
            _targetPosition = GetGlobalMousePosition();
            _isMoving = true;
            GD.Print($"目标位置: {_targetPosition}");
        }

        // 向目标移动
        if (_isMoving)
        {
            // 计算方向
            Vector2 direction = (_targetPosition - Position).Normalized();
            float distance = Position.DistanceTo(_targetPosition);

            // 如果很接近目标，停止移动
            if (distance < 5.0f)
            {
                Position = _targetPosition;
                _isMoving = false;
            }
            else
            {
                // 移动
                Position += direction * MoveSpeed * (float)delta;
            }
        }
    }
}
```

### 步骤 3：配置输入映射

Godot 需要在项目设置中定义输入 Action：

```
项目 > 项目设置 > 输入映射
```

添加新 Action：
1. 在 "添加新动作" 输入框中输入 `click`
2. 点击 "添加"
3. 点击 `+` 按钮添加绑定
4. 选择 "鼠标按钮" > 左键

### 步骤 4：运行测试

1. 按 F5 运行
2. 点击场景中的任意位置
3. 精灵会平滑移动到点击位置

> 📄 完整代码见 [`examples/ClickMover.cs`](examples/ClickMover.cs)

---

## 常见错误

### ❌ 找不到 .NET 版本

**症状**：无法创建 C# 脚本，提示不支持 C#

**原因**：下载了标准版本而不是 .NET 版本

**解决**：重新下载 **Godot 4.x .NET** 版本

### ❌ C# 脚本编译失败

**症状**：运行时报错 "C# project not built"

**原因**：需要先编译 C# 代码

**解决**：
```
项目 > 工具 > C# > 生成 C# 解决方案
```
或在外部 IDE 中构建项目

### ❌ `partial class` 错误

**症状**：编译错误 "must be partial"

**原因**：Godot C# 脚本必须是 `partial class`

**解决**：确保类声明包含 `partial`：
```csharp
public partial class MyScript : Node2D  // ✅ 正确
public class MyScript : Node2D           // ❌ 错误
```

### ❌ `_Process` 参数类型错误

**症状**：编译错误 "cannot override"

**原因**：`_Process` 的参数是 `double` 不是 `float`

**解决**：
```csharp
public override void _Process(double delta)  // ✅ 正确
public override void _Process(float delta)    // ❌ 错误
```

### ❌ Rotation 单位混淆

**症状**：旋转速度不对

**原因**：Godot 的 `Rotation` 用**弧度**不是角度

**解决**：
```csharp
Rotation += 2.0f * (float)delta;  // 弧度/秒
RotationDegrees += 120.0f * (float)delta;  // 角度/秒（更直观）
```

### ❌ 信号连接失败

**症状**：信号回调不触发

**原因**：信号名称拼写错误或连接方式不对

**解决**：
```csharp
// 正确的连接方式
button.Pressed += OnButtonPressed;  // ✅ C# 事件语法
button.Connect("pressed", new Callable(this, "OnButtonPressed"));  // ✅ 原始方式
```

### ❌ GetNode 返回 null

**症状**：`GetNode<T>("path")` 返回 null

**原因**：路径错误或节点不存在

**解决**：
1. 检查路径是否正确（区分大小写）
2. 使用相对路径：`GetNode<Sprite2D>("MySprite")`
3. 使用绝对路径：`GetNode<Sprite2D>("/root/Main/MySprite")`

### ❌ Y 轴方向混淆

**症状**：向下移动变成向上

**原因**：2D 坐标系 Y 轴向下为正（屏幕坐标系）

**解决**：
```csharp
// Godot 2D: Y 轴向下为正
Position += new Vector2(0, 10);  // 向下移动

// Unity 2D: Y 轴向上为正
transform.position += new Vector3(0, 10, 0);  // 向上移动
```

---

## 练习题

### 练习 1：基础旋转（入门）

创建一个场景，让精灵：
- 以每秒 90 度的速度旋转
- 按 R 键重置旋转为 0
- 在控制台打印当前角度

**提示**：
```csharp
RotationDegrees += 90.0f * (float)delta;
if (Input.IsKeyPressed(Key.R))
    RotationDegrees = 0;
```

### 练习 2：键盘移动（基础）

创建一个场景，让精灵：
- 用 WASD 或方向键控制移动
- 移动速度为 200 像素/秒
- 不能移出屏幕边界

**提示**：
```csharp
Vector2 velocity = Vector2.Zero;
if (Input.IsKeyPressed(Key.W)) velocity.Y -= 1;
if (Input.IsKeyPressed(Key.S)) velocity.Y += 1;
if (Input.IsKeyPressed(Key.A)) velocity.X -= 1;
if (Input.IsKeyPressed(Key.D)) velocity.X += 1;
Position += velocity.Normalized() * speed * (float)delta;
```

### 练习 3：弹性移动（进阶）

改进 ClickMover：
- 使用 `Lerp` 实现平滑减速（到达目标时减速）
- 添加一个简单的缩放动画（移动时变大，停止时恢复）
- 显示一条从精灵到目标的线

**提示**：
```csharp
// Lerp 平滑移动
Position = Position.Lerp(_targetPosition, moveSpeed * (float)delta);

// 缩放动画
Scale = _isMoving ? Vector2.One * 1.2f : Vector2.One.Lerp(Vector2.One, 0.1f);
```

### 练习 4：多精灵场景（综合）

创建一个场景包含：
- 3 个不同的精灵
- 每个精灵有不同的旋转速度
- 点击某个精灵时，它停止旋转
- 按空格键让所有精灵恢复旋转

**提示**：
- 使用 `GetNode<Sprite2D>("Sprite1")` 获取不同精灵
- 用一个 `bool` 变量控制是否旋转
- 用 `Area2D` + 信号检测点击

---

## 知识检查清单

完成本章后，你应该能够回答以下问题：

### 概念理解

- [ ] Godot 的核心架构是什么？（节点 + 场景）
- [ ] 节点和场景的关系是什么？
- [ ] 信号（Signal）是什么？如何使用？
- [ ] Godot 2D 坐标系和 Unity 有什么不同？
- [ ] GDScript 和 C# 的主要区别是什么？

### 安装配置

- [ ] 如何下载和安装 Godot .NET 版本？
- [ ] 如何配置 C# 开发环境？
- [ ] 如何创建第一个 Godot C# 项目？

### 编辑器操作

- [ ] 如何在场景树中添加节点？
- [ ] 如何在检查器中修改节点属性？
- [ ] 如何创建和附加 C# 脚本？
- [ ] 如何配置输入映射（Input Map）？

### C# 编程

- [ ] Godot C# 脚本的基本结构是什么？
- [ ] `_Ready()` 和 `_Process()` 分别在什么时候调用？
- [ ] 如何用 `[Export]` 暴露属性到编辑器？
- [ ] 如何获取其他节点的引用？
- [ ] 如何处理鼠标/键盘输入？

### Unity 对比

- [ ] `MonoBehaviour` 和 Godot 的 Node 派生类有什么对应关系？
- [ ] `Update()` 和 `_Process()` 有什么区别？
- [ ] `GetComponent<T>()` 在 Godot 中怎么替代？
- [ ] Unity 的 Prefab 在 Godot 中对应什么？

---

## 下一步

你已经完成了 Godot 的入门学习！

接下来：

| 章节 | 内容 | 你将学到 |
|------|------|----------|
| **第12章** | Godot + C# 开发 | 重写平台跳跃游戏的核心逻辑 |
| **第13章** | 双引擎对比 | Unity vs Godot 架构、性能、开发体验全面对比 |

**建议**：
1. 完成本章的所有练习题
2. 尝试用 Godot 做一些小实验（改变颜色、添加多个精灵）
3. 对比 Unity 和 Godot 的开发体验，形成自己的偏好

> **记住**：Godot 和 Unity 没有"更好"，只有"更适合"。通过本教程的双引擎学习，你将能够根据项目需求选择最合适的工具。

---

## 参考资源

### 官方文档

- [Godot 官方文档](https://docs.godotengine.org/)
- [C# in Godot](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/)
- [Node 类参考](https://docs.godotengine.org/en/stable/classes/class_node.html)

### 社区资源

- [Godot 官方示例](https://github.com/godotengine/godot-demo-projects)
- [Godot C# 示例](https://github.com/godotengine/godot-demo-projects/tree/master/misc)
- [Godot Asset Library](https://godotengine.org/asset-library/asset)

### 视频教程

- [Godot 4 C# 入门](https://www.youtube.com/results?search_query=godot+4+csharp+beginner)
- [Unity to Godot 迁移指南](https://www.youtube.com/results?search_query=unity+to+godot+migration)

---

**下一章**：[第12章：Godot + C# 开发](../12-godot-development/) — 用 Godot 重写平台跳跃游戏的核心逻辑。
