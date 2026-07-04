# 第06章：Unity 入门 — 从零开始的游戏开发之旅

> **系列**: C# 游戏开发教程 · Part 2 Unity 开始
> **前置**: 第01-05章 C# 基础（变量、控制流、面向对象、集合、异常处理）
> **实战项目**: 安装 Unity，熟悉界面，创建第一个场景 — 一个会旋转的立方体

---

## TL;DR

> Unity 是全球最流行的游戏引擎之一，使用 C# 作为脚本语言。本章带你安装 Unity Hub
> 和 Editor，认识 Unity 编辑器界面，理解 GameObject 和 Component 的核心概念，
> 最终创建一个会旋转的立方体 — 你的第一个 Unity 游戏对象。

---

## 目录

1. [Unity 是什么](#1-unity-是什么)
2. [安装 Unity Hub + Editor](#2-安装-unity-hub--editor)
3. [创建第一个项目](#3-创建第一个项目)
4. [界面介绍](#4-界面介绍)
5. [基本操作](#5-基本操作)
6. [GameObject 与 Component 概念](#6-gameobject-与-component-概念)
7. [第一个脚本](#7-第一个脚本)
8. [Transform 详解](#8-transform-详解)
9. [实战：旋转立方体](#9-实战旋转立方体)
10. [输入系统简介](#10-输入系统简介)
11. [常见错误](#11-常见错误)
12. [练习题](#12-练习题)
13. [知识检查清单](#13-知识检查清单)

---

## 1. Unity 是什么

### 1.1 游戏引擎简介

**游戏引擎**是一个集成开发环境，提供游戏开发所需的核心功能：

```
┌─────────────────────────────────────────────────────────┐
│                     游戏引擎提供                         │
├──────────────┬──────────────┬──────────────┬────────────┤
│   渲染引擎   │   物理引擎   │   音频系统   │  输入系统  │
│  (画面显示)  │  (碰撞/重力) │  (音效/BGM)  │ (键鼠/手柄)│
├──────────────┼──────────────┼──────────────┼────────────┤
│   脚本系统   │  UI 系统     │  动画系统    │  网络系统  │
│  (游戏逻辑)  │  (菜单/HUD)  │  (角色动作)  │ (多人联机) │
└──────────────┴──────────────┴──────────────┴────────────┘
```

### 1.2 Unity 的特点

- **跨平台发布**: 一次开发，发布到 PC、手机、主机、Web 等 20+ 平台
- **C# 脚本**: 使用 C# 编写游戏逻辑（你在前5章学的语言！）
- **可视化编辑器**: 所见即所得的场景编辑
- **Asset Store**: 海量资源商店（模型、音效、插件）
- **免费使用**: 个人版免费（年收入 < $200K）

### 1.3 Unity vs 其他引擎

| 特性 | Unity | Unreal | Godot |
|------|-------|--------|-------|
| 脚本语言 | C# | C++ / Blueprints | GDScript / C# |
| 学习曲线 | 中等 | 较陡 | 较平缓 |
| 2D 支持 | 优秀 | 一般 | 优秀 |
| 3D 支持 | 优秀 | 顶级 | 良好 |
| 资源商店 | 最大 | 大 | 较小 |
| 发布平台 | 最多 | 多 | 中等 |

---

## 2. 安装 Unity Hub + Editor

### 2.1 系统要求

```
最低配置:
├── OS:    Windows 10+ / macOS 12+ / Ubuntu 20.04+
├── CPU:   支持 SSE2 的 x64 处理器
├── RAM:   8 GB（推荐 16 GB+）
├── GPU:   支持 DX11 / DX12 / Metal / Vulkan
├── 磁盘:  20+ GB 可用空间
└── IDE:   Visual Studio 2022 / JetBrains Rider / VS Code
```

### 2.2 安装步骤

```
1. 访问 https://unity.com/download，下载 Unity Hub
2. 运行安装程序，启动 Unity Hub
3. 登录/创建 Unity 账号（免费）
4. Unity Hub → Installs → Install Editor

推荐版本: Unity 2022 LTS (Long Term Support)
├── LTS 版本最稳定，官方长期支持（2年+）
├── 避免使用 TECH 版本（测试版，不稳定）
└── 版本号格式: 2022.3.x LTS
```

安装时勾选模块：
```
必选:
├── ✅ Microsoft Visual Studio Community（或 VS Code 支持）
├── ✅ Windows Build Support（如果在 Windows 上）
└── ☐ Android Build Support（如果要开发手机游戏）
```

### 2.3 配置外部编辑器

```
Unity Hub → Preferences → External Tools → External Script Editor

推荐:
├── Visual Studio 2022（Windows，功能最全）
├── JetBrains Rider（跨平台，体验最佳）
└── VS Code（轻量，需安装 C# + Unity 扩展）
```

---

## 3. 创建第一个项目

### 3.1 模板选择与创建

```
Unity Hub → New Project → 选择模板

模板:
├── 3D Core   — 适合 3D 游戏，包含基础 3D 渲染设置
├── 2D Core   — 适合 2D 游戏，包含 2D 渲染和精灵支持
├── 3D (URP)  — 3D 通用渲染管线，性能更好，推荐
└── 2D (URP)  — 2D 通用渲染管线

本教程选择: 3D Core（最基础，适合学习）
```

创建步骤：
```
1. 点击 "New Project" → 选择 "3D Core" 模板
2. 项目名称: "MyFirstUnityProject"
3. 选择保存位置
4. 点击 "Create project"，等待完成
```

### 3.2 项目结构

```
MyFirstUnityProject/
├── Assets/           ← 你的游戏资源（脚本、模型、材质等）
│   ├── Scenes/       ← 场景文件
│   └── Scripts/      ← C# 脚本（稍后创建）
├── Library/          ← Unity 自动生成（不要修改）
├── Logs/             ← 日志文件
├── Packages/         ← 包管理器
├── ProjectSettings/  ← 项目设置
└── UserSettings/     ← 用户设置（不要提交到版本控制）
```

---

## 4. 界面介绍

### 4.1 主界面布局

```
┌──────────────────────────────────────────────────────────────┐
│  Menu Bar (File / Edit / GameObject / Window / Help)         │
├────────┬─────────────────────────────────┬───────────────────┤
│        │                                 │                   │
│Hierarchy│        Scene View              │    Inspector      │
│        │      (场景编辑视图)              │   (属性检查器)    │
│ 场景中 │                                 │  选中物体的       │
│ 的物体 ├─────────────────────────────────┤  所有组件和属性   │
│ 列表   │        Game View                │                   │
│        │      (游戏预览视图)              │                   │
├────────┴─────────────────────────────────┴───────────────────┤
│                    Project / Console                          │
│              (项目文件 / 控制台日志)                          │
└──────────────────────────────────────────────────────────────┘
```

### 4.2 各面板功能

| 面板 | 功能 | 常用操作 |
|------|------|----------|
| **Scene** | 可视化编辑游戏场景 | 放置物体、调整位置、预览 |
| **Game** | 预览游戏运行时画面 | 点击 Play 测试游戏 |
| **Hierarchy** | 场景中所有物体的树形列表 | 选择、组织、管理对象 |
| **Inspector** | 选中物体的所有组件和属性 | 修改参数和设置 |
| **Project** | 项目中所有文件和资源 | 管理脚本、模型、材质 |
| **Console** | 日志、警告和错误信息 | 调试脚本，查看输出 |

```
Console 日志类型:
├── 白色: 普通日志 (Debug.Log)
├── 黄色: 警告 (Debug.LogWarning)
└── 红色: 错误 (Debug.LogError)
```

---

## 5. 基本操作

### 5.1 视角导航

```
鼠标操作:
├── 左键拖拽: Orbit（围绕焦点旋转）
├── 右键拖拽: Look Around（自由观察）
├── 鼠标滚轮: Zoom In/Out（缩放）
├── 中键拖拽: Pan（平移视角）
└── 双击物体: 聚焦到物体

WASDQE 导航（按住右键时）:
├── W/S: 前进/后退
├── A/D: 左移/右移
├── Q/E: 下移/上移
└── Shift: 加速移动
```

### 5.2 工具栏

```
工具栏（Scene 视图上方）:
┌─────┬─────┬─────┬─────┬─────┬─────────┐
│  Q  │  W  │  E  │  R  │  T  │   Y    │
│平移 │移动 │旋转 │缩放 │矩形 │综合变换│
└─────┴─────┴─────┴─────┴─────┴─────────┘
```

### 5.3 创建物体

```
创建基本 3D 物体:
├── 菜单: GameObject → 3D Object → ...
├── 右键 Hierarchy → 3D Object → ...
└── 基本物体: Cube, Sphere, Capsule, Cylinder, Plane, Quad
```

---

## 6. GameObject 与 Component 概念

### 6.1 GameObject（游戏对象）

**GameObject** 是 Unity 中最基本的单位 — 场景中的每一个"东西"都是一个 GameObject。

```
GameObject 是什么:
├── 一个"容器"，本身没有功能
├── 通过添加 Component 来获得功能
├── 有名字、标签、层级
├── 可以有父子关系（形成层级树）
└── 可以激活/禁用

类比:
├── GameObject = 一个空箱子
├── Component = 箱子里的工具
└── 放入工具后才能做事情
```

### 6.2 Component（组件）

**Component** 是附加到 GameObject 上的功能模块：

```
常见 Component:
├── Transform      — 位置、旋转、缩放（每个物体必有）
├── Mesh Filter    — 存储 3D 模型数据
├── Mesh Renderer  — 渲染 3D 模型（显示出来）
├── Box Collider   — 碰撞检测（物理边界）
├── Rigidbody      — 物理模拟（重力、碰撞响应）
├── Light          — 灯光效果
├── Camera         — 摄像机（玩家看到的画面）
└── AudioSource    — 音频播放
```

### 6.3 Component 组合示例

```
一个立方体 GameObject:

Cube (GameObject)
├── Transform          ← 位置: (0,0,0) 旋转: (0,0,0) 缩放: (1,1,1)
├── Mesh Filter        ← 存储立方体网格数据
├── Mesh Renderer      ← 显示立方体（使用默认材质）
├── Box Collider       ← 碰撞检测边界
└── RotateCube (Script) ← 你的 C# 脚本组件
```

### 6.4 C# 脚本也是 Component

你在 Unity 中写的 C# 脚本，本质上就是一个 Component：

```csharp
using UnityEngine;

public class RotateCube : MonoBehaviour  // MonoBehaviour = 组件基类
{
    public float speed = 50f;  // 组件属性（在 Inspector 中显示）

    void Update()  // 组件行为（每帧执行）
    {
        transform.Rotate(Vector3.up, speed * Time.deltaTime);
    }
}
```

---

## 7. 第一个脚本

### 7.1 创建 C# 脚本

```
1. 在 Project 面板中右键 → Create → C# Script
2. 命名为 "RotateCube"（不要有空格！）
3. 双击脚本打开编辑器

注意:
├── 脚本文件名必须和类名完全一致
├── 不要使用中文或特殊字符
└── 使用 PascalCase 命名（如 RotateCube）
```

### 7.2 脚本基本结构

```csharp
using UnityEngine;

public class RotateCube : MonoBehaviour
{
    void Start()
    {
        // 游戏开始时执行一次
        Debug.Log("游戏开始了！");
    }

    void Update()
    {
        // 每帧执行（约 60 次/秒）
        // 这里写游戏逻辑
    }
}
```

### 7.3 MonoBehaviour 生命周期

```
Unity 脚本生命周期:

游戏开始 → Awake() → Start() → [Update() 循环] → OnDestroy() → 游戏结束

关键方法:
├── Awake()       — 对象创建时立即执行（最早）
├── Start()       — 第一帧之前执行一次
├── Update()      — 每帧执行（最常用）
├── FixedUpdate() — 固定时间间隔执行（用于物理）
├── LateUpdate()  — Update 之后执行（用于摄像机跟随）
└── OnDestroy()   — 对象销毁时执行
```

### 7.4 挂载脚本到 GameObject

```
方法 1: 从 Project 面板拖拽脚本到 Hierarchy/Scene 中的物体
方法 2: 选中物体 → Inspector → Add Component → 搜索脚本名称
方法 3: 选中物体 → Component → Scripts → 你的脚本名
```

---

## 8. Transform 详解

### 8.1 Transform 组件

**Transform** 是每个 GameObject 必有的组件，定义物体的位置、旋转和缩放。

```
Transform 属性:
├── Position  — 位置 (X, Y, Z) — 世界坐标系中的位置
├── Rotation  — 旋转 (X, Y, Z) — 欧拉角（度数）
└── Scale     — 缩放 (X, Y, Z) — 相对原始大小的倍数
```

### 8.2 坐标系

```
Unity 坐标系:

        Y (上)
        │
        │
        └─────────── X (右)
       /
      /
     Z (前)

├── X 轴: 右 (Right)
├── Y 轴: 上 (Up)
├── Z 轴: 前 (Forward)
└── 原点: (0, 0, 0)
```

### 8.3 代码中操作 Transform

```csharp
using UnityEngine;

public class TransformDemo : MonoBehaviour
{
    void Update()
    {
        // 移动
        transform.position = new Vector3(1, 2, 3);  // 绝对位置
        transform.Translate(Vector3.forward * Time.deltaTime);  // 相对移动

        // 旋转
        transform.rotation = Quaternion.Euler(0, 45, 0);  // 绝对旋转
        transform.Rotate(Vector3.up, 90 * Time.deltaTime);  // 相对旋转

        // 缩放
        transform.localScale = new Vector3(2, 2, 2);  // 放大 2 倍
    }
}
```

### 8.4 Vector3 基础

```csharp
Vector3 position = new Vector3(1, 2, 3);  // x=1, y=2, z=3

// 常用静态属性
Vector3.zero     // (0, 0, 0)    Vector3.one      // (1, 1, 1)
Vector3.up       // (0, 1, 0)    Vector3.forward  // (0, 0, 1)
Vector3.right    // (1, 0, 0)    Vector3.back     // (0, 0, -1)

// 向量运算
Vector3 c = a + b;                      // 加法
Vector3 d = a * 2;                      // 标量乘法
float dist = Vector3.Distance(a, b);    // 两点距离
```

---

## 9. 实战：旋转立方体

### Step 1: 创建立方体

```
1. 在 Hierarchy 面板右键 → 3D Object → Cube
2. 立方体出现在场景中央
3. Inspector 中确认: Position(0,0,0), Rotation(0,0,0), Scale(1,1,1)
```

### Step 2: 创建 RotateCube.cs 脚本

在 Project 面板创建 `Scripts` 文件夹，然后创建脚本：

```csharp
// RotateCube.cs
using UnityEngine;

/// <summary>
/// 使立方体持续旋转的脚本
/// 挂载到任意 GameObject 上即可生效
/// </summary>
public class RotateCube : MonoBehaviour
{
    [Header("旋转设置")]
    [Tooltip("每秒旋转的度数")]
    public float speed = 50f;

    [Tooltip("是否绕 X 轴旋转")]
    public bool rotateX = false;

    [Tooltip("是否绕 Y 轴旋转")]
    public bool rotateY = true;

    [Tooltip("是否绕 Z 轴旋转")]
    public bool rotateZ = false;

    void Update()
    {
        // 计算旋转轴
        Vector3 rotationAxis = new Vector3(
            rotateX ? 1f : 0f,
            rotateY ? 1f : 0f,
            rotateZ ? 1f : 0f
        );

        // 绕指定轴旋转（帧率无关的恒定速度）
        transform.Rotate(rotationAxis, speed * Time.deltaTime);
    }
}
```

**代码解析**:

```
关键概念:
├── [Header("...")]   — 在 Inspector 中显示分组标题
├── [Tooltip("...")]  — 鼠标悬停时显示提示
├── public 变量       — 在 Inspector 中可编辑
├── Update()          — 每帧调用
├── transform.Rotate()— 旋转物体
└── Time.deltaTime    — 上一帧到当前帧的时间（秒）
```

**为什么需要 Time.deltaTime?**

```
没有 deltaTime: 帧率不同，旋转速度不同！
├── 60 FPS: 每帧旋转 50° → 每秒 3000°
└── 30 FPS: 每帧旋转 50° → 每秒 1500°

有 deltaTime: 无论帧率如何，每秒都旋转 50°
├── 60 FPS: 50° × 0.0167s = 0.833°/帧 → 50°/秒
└── 30 FPS: 50° × 0.0333s = 1.667°/帧 → 50°/秒
```

### Step 3: 挂载脚本

```
1. 从 Project 面板拖拽 RotateCube.cs 到 Hierarchy 中的 Cube
2. Inspector 中调整参数:
   ├── Speed: 50（默认值）
   ├── Rotate Y: ✅（勾选，绕 Y 轴旋转）
   └── Rotate X / Z: ☐（不勾选）
```

### Step 4: 运行查看

```
1. 点击 Play 按钮（或按 Ctrl+P）
2. 观察立方体开始旋转
3. 调整 Speed 值，观察速度变化
4. 勾选不同轴向，观察旋转方向变化
5. 再次点击 Play 停止

提示: Play 模式下修改参数是临时的，停止后恢复原值
```

---

## 10. 输入系统简介

### 10.1 常用输入方法

```csharp
// 轴输入（平滑值，-1 到 1）
float h = Input.GetAxis("Horizontal");        // A/D, 左右箭头
float v = Input.GetAxis("Vertical");          // W/S, 上下箭头
float mouseX = Input.GetAxis("Mouse X");      // 鼠标水平移动
float mouseY = Input.GetAxis("Mouse Y");      // 鼠标垂直移动

// 按键检测（每帧）
bool spaceHeld = Input.GetKey(KeyCode.Space);          // 按住空格
bool shiftHeld = Input.GetKey(KeyCode.LeftShift);      // 按住 Shift

// 按键按下（只触发一次）
bool jump = Input.GetKeyDown(KeyCode.Space);           // 按下空格瞬间
bool fire = Input.GetMouseButtonDown(0);               // 鼠标左键按下

// 按键释放
bool released = Input.GetKeyUp(KeyCode.Space);         // 释放空格瞬间
```

### 10.2 简单的 WASD 移动示例

```csharp
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // WASD 移动
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;
        transform.Translate(move * moveSpeed * Time.deltaTime, Space.World);

        // 空格跳跃
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
```

---

## 11. 常见错误

### 11.1 脚本编译错误

```
错误: "All compiler errors have to be fixed before entering play mode"

原因: 语法错误、类名和文件名不一致、缺少 using 语句
解决: 查看 Console 面板红色错误 → 双击跳转 → 修复后等待自动编译
```

### 11.2 空引用异常

```
错误: "NullReferenceException: Object reference not set to an instance of an object"

原因: 尝试使用一个为 null 的对象

// 错误示例
GameObject.Find("Player").transform.position = Vector3.zero;
// 如果找不到 "Player"，Find 返回 null，访问 .transform 就报错

// 正确做法
GameObject player = GameObject.Find("Player");
if (player != null)
{
    player.transform.position = Vector3.zero;
}
```

### 11.3 脚本不执行

```
检查清单:
├── 脚本是否继承 MonoBehaviour？
│     public class MyScript : MonoBehaviour  ← 必须
├── 脚本是否启用？（Inspector 中勾选框）
├── GameObject 是否激活？
├── 方法名是否拼写正确？
│     void Update()  ← 不是 update() 或 OnUpdate()
└── 是否有编译错误？
```

### 11.4 物体不显示 / 物理不生效

```
物体不显示:
├── 物体是否在摄像机视野内？
├── 物体是否有 Mesh Renderer 组件？
├── 材质是否正确？缩放是否为 0？

物理不生效:
├── 是否添加了 Rigidbody 组件？
├── Rigidbody 的 "Use Gravity" 是否勾选？
└── 是否有 Collider 组件？（碰撞需要）
```

---

## 12. 练习题

### 练习 1: 多彩旋转立方体

创建 3 个立方体，分别绕不同轴旋转：
```
├── Cube1: 绕 Y 轴旋转，速度 30
├── Cube2: 绕 X 轴旋转，速度 60
├── Cube3: 绕 Z 轴旋转，速度 90
└── 使用同一个 RotateCube 脚本，通过 Inspector 调整参数
```

### 练习 2: 变色立方体

修改 RotateCube 脚本，让立方体在旋转时改变颜色：

```csharp
void Update()
{
    transform.Rotate(Vector3.up, speed * Time.deltaTime);

    // 变色（基于时间）
    float hue = Mathf.PingPong(Time.time * 0.5f, 1f);
    Color color = Color.HSVToRGB(hue, 1f, 1f);
    GetComponent<Renderer>().material.color = color;
}
```

### 练习 3: 键盘控制旋转

```
要求:
├── 按 A/D: 左右旋转
├── 按 W/S: 上下旋转
└── 使用 Input.GetKey() 检测按键
```

### 练习 4: 场景搭建

```
要求:
├── 一个地面 (Plane)
├── 一个旋转的立方体
├── 一个静止的球体 + 一个圆柱体
└── 调整颜色和位置，搭建简单场景
```

---

## 13. 知识检查清单

```
Unity 基础:
├── ✅ 解释 Unity 是什么，以及为什么使用 C#
├── ✅ 安装 Unity Hub 和 Unity Editor
├── ✅ 创建一个新的 Unity 项目
└── ✅ 识别 Unity 编辑器的主要面板

界面操作:
├── ✅ 在 Scene 视图中导航（旋转、缩放、平移）
├── ✅ 使用 WASDQE 在场景中移动
├── ✅ 创建基本 3D 物体（Cube、Sphere、Plane 等）
└── ✅ 使用 Move、Rotate、Scale 工具操作物体

核心概念:
├── ✅ 解释 GameObject 和 Component 的关系
├── ✅ 解释 Transform 组件的作用
├── ✅ 理解 Vector3 的基本用法
└── ✅ 理解 MonoBehaviour 的生命周期

脚本开发:
├── ✅ 创建 C# 脚本并挂载到 GameObject
├── ✅ 使用 Update() 方法实现每帧逻辑
├── ✅ 使用 Time.deltaTime 实现帧率无关的运动
├── ✅ 使用 public 变量暴露参数到 Inspector
└── ✅ 使用 Input.GetAxis 获取玩家输入

调试:
├── ✅ 使用 Console 查看日志输出
├── ✅ 使用 Debug.Log() 输出调试信息
├── ✅ 识别和修复常见编译错误
└── ✅ 理解 Play 模式下修改参数的临时性
```

---

## 下一步

在下一章中，我们将学习：

- Prefab（预制体）系统
- 更复杂的物理交互
- UI 系统基础
- 音效添加
- 构建和发布游戏

**继续学习**: [第07章 — Unity 核心系统](../07-unity-core-systems/)

---

## 参考资源

```
官方文档:
├── Unity Manual: https://docs.unity3d.com/Manual/
├── Scripting API: https://docs.unity3d.com/ScriptReference/
└── Learn Unity: https://learn.unity.com/

推荐教程:
├── Unity 官方教程: Junior Programmer Pathway
├── Brackeys YouTube 频道（经典教程）
└── Code Monkey YouTube 频道（进阶教程）
```

---

*本章完成时间: 约 2-3 小时*
*难度: ⭐⭐☆☆☆（入门级）*