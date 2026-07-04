# 第08章：Unity 2D 开发

> **目标**：掌握 Unity 2D 游戏开发的核心技术——精灵导入、2D 物理系统、碰撞检测与输入处理。
>
> **实战项目**：制作一个可移动、可跳跃的 2D 角色，能够站立在地面上、跳跃、并收集物品。
>
> **前置知识**：[第07章 Unity 基础](../07-unity-basics/)——了解 Unity 编辑器、GameObject、Component、Transform、脚本挂载。

---

## TL;DR

> - Unity 的 2D/3D 模式可通过 `Edit > Project Settings > Editor > Default Behavior Mode` 切换
> - **Sprite Renderer** 替代 Mesh Renderer 显示 2D 图像；**Sprite** 是 2D 精灵资源类型
> - **Rigidbody2D** 给 GameObject 添加 2D 物理行为（重力、速度、碰撞响应）
> - **Collider2D**（Box/Circle/Capsule）定义碰撞体积；勾选 `Is Trigger` 改为触发器
> - 2D 物理回调：`OnCollisionEnter2D`（碰撞）、`OnTriggerEnter2D`（触发）
> - `Input.GetAxisRaw("Horizontal")` 获取水平输入；`Rigidbody2D.velocity` 控制移动
> - 用 **Raycast** 或 `Physics2D.OverlapCircle` 检测地面
> - **Animator + Animator Controller** 实现精灵动画状态机

---

## 目录

1. [2D vs 3D 模式](#1-2d-vs-3d-模式)
2. [Sprite 导入与设置](#2-sprite-导入与设置)
3. [Rigidbody2D 物理组件](#3-rigidbody2d-物理组件)
4. [Collider2D 碰撞体](#4-collider2d-碰撞体)
5. [2D 物理系统](#5-2d-物理系统)
6. [2D 输入系统](#6-2d-输入系统)
7. [精灵动画](#7-精灵动画)
8. [实战：可移动可跳跃的 2D 角色](#8-实战可移动可跳跃的-2d-角色)
9. [常见错误](#9-常见错误)
10. [练习题](#10-练习题)
11. [知识检查清单](#11-知识检查清单)

---

## 1. 2D vs 3D 模式

Unity 同时支持 2D 和 3D 开发。两种模式的核心差异：

| 方面 | 3D 模式 | 2D 模式 |
|------|---------|---------|
| **默认投影** | Perspective（透视） | Orthographic（正交） |
| **渲染组件** | Mesh Renderer | Sprite Renderer |
| **物理系统** | Rigidbody + Collider | Rigidbody2D + Collider2D |
| **坐标系** | X/Y/Z 三维 | X/Y 二维（Z 用于排序） |
| **资源类型** | 模型/Mesh | Sprite/Tilemap |
| **默认光照** | 实时光照 | 无（需自定义 2D Light） |

### 切换 2D/3D 模式

```
Edit > Project Settings > Editor > Default Behavior Mode
```

- **2D**：新建场景时默认使用正交相机、Sprite Renderer
- **3D**：新建场景时默认使用透视相机、Mesh Renderer

> **注意**：模式切换只影响新建对象的默认设置，不改变已有对象。你可以在同一个项目中混用 2D 和 3D 元素。

### Camera 设置

2D 模式下相机的关键设置：

| 属性 | 推荐值 | 说明 |
|------|--------|------|
| **Projection** | Orthographic | 正交投影，无透视变形 |
| **Size** | 5~10 | 可视范围的一半高度（单位） |
| **Background** | 纯色/天空色 | 相机背景颜色 |
| **Clipping Planes** | Near: -10, Far: 10 | 2D 中通常不需要远裁剪面 |

```
// 通过脚本设置相机大小（适配不同分辨率）
Camera.main.orthographicSize = targetHeight / 2f;
```

### Sprite Renderer

**Sprite Renderer** 是 2D 游戏的核心渲染组件，替代 3D 中的 Mesh Renderer：

| 属性 | 说明 |
|------|------|
| **Sprite** | 显示的精灵图片 |
| **Color** | 颜色叠加（白色=原色） |
| **Flip X/Y** | 水平/垂直翻转 |
| **Material** | 渲染材质（默认 Sprite-Lit-Default） |
| **Sorting Layer** | 渲染层级（UI、Background 等） |
| **Order In Layer** | 同层级内的排序值（越大越前） |

```
// 通过脚本翻转角色朝向
SpriteRenderer sr = GetComponent<SpriteRenderer>();
sr.flipX = true;  // 面朝左
```

---

## 2. Sprite 导入与设置

### 导入流程

1. 将 `.png` / `.jpg` 图片文件拖入 `Assets/Sprites/` 文件夹
2. 选中图片，在 Inspector 窗口中设置导入属性
3. 点击 **Apply** 应用设置

### 关键导入设置

选中精灵图片后，Inspector 中的重要属性：

| 属性 | 推荐值 | 说明 |
|------|--------|------|
| **Texture Type** | Sprite (2D and UI) | 精灵类型 |
| **Sprite Mode** | Single / Multiple | 单张图 / 精灵图集 |
| **Pixels Per Unit (PPU)** | 16 / 32 / 100 | 每单位像素数，影响精灵在场景中的大小 |
| **Filter Mode** | Point (no filter) | 像素风格用 Point，平滑风格用 Bilinear |
| **Compression** | None（小图） | 像素艺术不压缩，大图可用 Default |
| **Max Size** | 2048 / 4096 | 最大纹理尺寸 |
| **Pivot** | Center | 精灵的锚点位置 |

### Pixels Per Unit (PPU)

PPU 决定精灵在世界坐标中的大小：

```
世界大小 = 像素尺寸 / PPU
```

**示例**：一个 32×32 像素的角色精灵，PPU = 32：
- 世界大小 = 32/32 = 1×1 单位
- 在场景中看起来大小合适

**示例**：同一个精灵，PPU = 100：
- 世界大小 = 32/100 = 0.32×0.32 单位
- 在场景中看起来很小

> **经验法则**：像素艺术风格通常用 16 或 32；高清风格用 100。

### Multiple 精灵切割

当一张图片包含多个精灵（精灵图集/Sprite Sheet）时：

1. 设置 **Sprite Mode** = `Multiple`
2. 点击 **Sprite Editor** 按钮
3. 在 Sprite Editor 中：
   - **Automatic**：自动切割（推荐先试）
   - **Grid By Cell Size**：按固定大小切割（如 32×32）
   - **Grid By Cell Count**：按行列数切割
   - **Custom**：手动拖拽矩形
4. 点击 **Slice** 切割，调整每个子精灵的边界
5. 点击 **Apply** 保存

```
// 访问切割后的子精灵
Sprite[] sprites = Resources.LoadAll<Sprite>("Sprites/Character");
// sprites[0] = 第一帧, sprites[1] = 第二帧, ...
```

### Sprite Atlas（精灵图集）

将多个精灵打包成一张大图，减少 Draw Call：

```
1. 右键 > Create > 2D > Sprite Atlas
2. 将精灵拖入 Sprite Atlas 的 Objects for Packing 列表
3. 勾选 Allow Rotation / Tight Packing 优化空间
```

---

## 3. Rigidbody2D 物理组件

**Rigidbody2D** 让 GameObject 受 2D 物理引擎控制，响应重力、碰撞、力等。

### 添加方式

```
选中 GameObject > Add Component > Physics 2D > Rigidbody 2D
```

### 核心属性

| 属性 | 说明 | 常用值 |
|------|------|--------|
| **Body Type** | 物理体类型 | Dynamic / Kinematic / Static |
| **Mass** | 质量（影响碰撞响应） | 1 |
| **Linear Drag** | 线性阻力（空气中减速） | 0~1 |
| **Angular Drag** | 角度阻力（旋转减速） | 0.05 |
| **Gravity Scale** | 重力倍率 | 1 = 正常重力, 0 = 无重力 |
| **Collision Detection** | 碰撞检测模式 | Discrete / Continuous |
| **Sleeping Mode** | 休眠策略 | Start Awake |
| **Freeze Rotation Z** | 锁定 Z 轴旋转 | ✅（2D 角色通常勾选） |

### Body Type 详解

**Dynamic（动态）**：
- 完全受物理引擎控制
- 响应重力、碰撞、力
- 用于：玩家角色、敌人、可动物体

**Kinematic（运动学）**：
- 不受重力影响
- 可以通过 `MovePosition` / `MoveRotation` 移动
- 可以与 Dynamic 物体碰撞并影响它们
- 用于：平台、电梯、移动的障碍物

**Static（静态）**：
- 不会移动，不受物理影响
- 与其他所有类型碰撞
- 用于：地面、墙壁、固定障碍物

```
// 通过代码移动 Rigidbody2D
Rigidbody2D rb = GetComponent<Rigidbody2D>();

// Dynamic: 施加力
rb.AddForce(Vector2.right * 10f);

// Dynamic: 直接设置速度
rb.velocity = new Vector2(5f, rb.velocity.y);

// Kinematic: 移动到目标位置
rb.MovePosition(targetPosition);
```

### 重力设置

```
// 项目级重力设置
Edit > Project Settings > Physics 2D > Gravity
// 默认 (0, -9.81)

// 单个物体的重力倍率
rb.gravityScale = 2f;  // 两倍重力
rb.gravityScale = 0f;  // 无重力（太空游戏）

// 自定义重力方向（项目级）
Physics2D.gravity = new Vector2(0, -20f);  // 更强的重力
```

---

## 4. Collider2D 碰撞体

**Collider2D** 定义 GameObject 的碰撞形状，与 Rigidbody2D 配合实现物理碰撞。

### 常用 Collider2D 类型

| 类型 | 形状 | 适用场景 |
|------|------|----------|
| **BoxCollider2D** | 矩形 | 平台、墙壁、箱子 |
| **CircleCollider2D** | 圆形 | 球、圆形角色 |
| **CapsuleCollider2D** | 胶囊形 | 角色（上下圆角矩形） |
| **PolygonCollider2D** | 多边形 | 不规则形状（自动生成轮廓） |
| **EdgeCollider2D** | 线段 | 地形轮廓、单面墙 |

### 核心属性

| 属性 | 说明 |
|------|------|
| **Is Trigger** | 勾选后变为触发器（不产生物理碰撞，只检测进入/退出） |
| **Material** | 物理材质（控制摩擦力、弹性） |
| **Offset** | 碰撞体相对 Pivot 的偏移 |
| **Size**（Box） | 矩形的宽高 |
| **Radius**（Circle） | 圆的半径 |

### Is Trigger 碰撞 vs 触发

**碰撞（Is Trigger = false）**：
- 物体会互相阻挡、弹开
- 调用 `OnCollisionEnter2D` / `OnCollisionExit2D` / `OnCollisionStay2D`
- 用于：地面、墙壁、物理障碍物

**触发（Is Trigger = true）**：
- 物体会穿透彼此
- 调用 `OnTriggerEnter2D` / `OnTriggerExit2D` / `OnTriggerStay2D`
- 用于：收集品、检查点、伤害区域、传送门

```
// 触发器示例：收集品
// Collectible 的 Collider2D 勾选 Is Trigger
// 玩家进入触发区域时调用：
private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        Destroy(gameObject);  // 收集品消失
    }
}
```

### 物理材质（Physics Material 2D）

创建物理材质控制碰撞表面的摩擦力和弹性：

```
1. 右键 > Create > 2D > Physics Material 2D
2. 设置属性：
   - Friction: 0~1（摩擦力，0 = 完全光滑）
   - Bounciness: 0~1（弹性，0 = 无弹跳，1 = 完美弹跳）
3. 将材质拖到 Collider2D 的 Material 属性上
```

```
// 无摩擦的冰面材质
Friction = 0, Bounciness = 0

// 弹跳球材质
Friction = 0, Bounciness = 1
```

---

## 5. 2D 物理系统

Unity 的 2D 物理引擎（Box2D）独立于 3D 物理系统运行。

### 碰撞检测矩阵

两个物体要产生碰撞/触发事件，必须满足：

| 条件 | 碰撞（Collision） | 触发（Trigger） |
|------|-------------------|-----------------|
| 物体 A | Rigidbody2D + Collider2D | Rigidbody2D + Collider2D (Is Trigger) |
| 物体 B | Collider2D | Collider2D |
| 结果 | 阻挡 + OnCollision 回调 | 穿透 + OnTrigger 回调 |

> **关键规则**：至少一方必须有 Rigidbody2D。两个都没有 Rigidbody2D 的 Collider2D 不会产生物理事件。

### Layer 碰撞矩阵

控制哪些 Layer 之间可以碰撞：

```
Edit > Project Settings > Physics 2D > Layer Collision Matrix
```

```
// 常见 Layer 设置
Player      // 玩家
Enemy       // 敌人
Ground      // 地面
Collectible // 收集品
Platform    // 单向平台

// 禁用 Enemy 和 Collectible 之间的碰撞
// 在矩阵中取消勾选
```

### OnCollision 回调（碰撞事件）

当两个 Collider2D 碰撞（Is Trigger = false）时触发：

```csharp
// 碰撞开始
private void OnCollisionEnter2D(Collision2D collision)
{
    // collision.gameObject: 碰到的物体
    // collision.contacts: 碰撞接触点数组
    // collision.contacts[0].normal: 碰撞法线
    // collision.relativeVelocity: 相对速度

    Debug.Log($"碰到了: {collision.gameObject.name}");

    // 检查是否从上方碰到地面
    if (collision.contacts[0].normal.y > 0.7f)
    {
        Debug.Log("站在地面上");
    }
}

// 碰撞持续中（每物理帧调用）
private void OnCollisionStay2D(Collision2D collision)
{
    // 用于持续接触的逻辑
}

// 碰撞结束
private void OnCollisionExit2D(Collision2D collision)
{
    // 离开碰撞时的逻辑
}
```

### OnTrigger 回调（触发事件）

当 Collider2D 进入触发器区域（Is Trigger = true）时触发：

```csharp
// 进入触发区
private void OnTriggerEnter2D(Collider2D other)
{
    // other: 进入触发区的物体的 Collider2D
    // other.gameObject: 对应的 GameObject

    if (other.CompareTag("Player"))
    {
        Debug.Log("玩家进入区域");
        // 拾取物品、进入检查点等
    }
}

// 持续在触发区中
private void OnTriggerStay2D(Collider2D other)
{
    // 用于持续效果（如毒液区域持续扣血）
}

// 离开触发区
private void OnTriggerExit2D(Collider2D other)
{
    // 离开区域时的逻辑
}
```

### Raycast 射线检测

2D 射线检测用于地面检测、视线判断、射击等：

```csharp
// 单次射线检测
RaycastHit2D hit = Physics2D.Raycast(
    origin,        // 射线起点
    direction,     // 射线方向
    distance,      // 最大距离
    layerMask      // 检测的 Layer（可选）
);

if (hit.collider != null)
{
    Debug.Log($"射线击中: {hit.collider.gameObject.name}");
    Debug.Log($"击中点: {hit.point}");
    Debug.Log($"击中法线: {hit.normal}");
    Debug.Log($"击中距离: {hit.distance}");
}

// 圆形区域检测（地面检测常用）
Collider2D ground = Physics2D.OverlapCircle(
    groundCheck.position,  // 圆心
    groundCheckRadius,     // 半径
    groundLayer            // 地面 Layer
);
bool isGrounded = ground != null;

// 盒形区域检测
Collider2D[] hits = Physics2D.OverlapBoxAll(
    center,    // 中心点
    size,      // 盒子大小
    angle,     // 旋转角度
    layerMask  // 检测 Layer
);
```

---

## 6. 2D 输入系统

### 旧输入系统（Input Manager）

Unity 默认的输入系统，通过 `Input` 类访问：

```csharp
// 轴输入（-1 到 1 的连续值，有平滑过渡）
float moveX = Input.GetAxis("Horizontal");   // A/D 或 左/右
float moveY = Input.GetAxis("Vertical");     // W/S 或 上/下

// 原始轴输入（-1, 0, 1 的离散值，无平滑）
float moveX = Input.GetAxisRaw("Horizontal"); // 推荐用于 2D 平台

// 按键检测
bool jumpPressed = Input.GetButtonDown("Jump");      // 按下瞬间
bool jumpHeld    = Input.GetButton("Jump");           // 持续按住
bool jumpReleased = Input.GetButtonUp("Jump");        // 释放瞬间

// 鼠标输入
Vector3 mousePos = Input.mousePosition;
bool mouseClicked = Input.GetMouseButtonDown(0);
```

### 常用轴名称

| 轴名 | 默认映射 | 说明 |
|------|----------|------|
| Horizontal | A/D, ←/→ | 水平移动 |
| Vertical | W/S, ↑/↓ | 垂直移动 |
| Jump | Space | 跳跃 |
| Fire1 | Ctrl, 鼠标左键 | 攻击/射击 |
| Fire2 | Alt, 鼠标右键 | 副攻击 |
| Submit | Enter | 确认 |
| Cancel | Escape | 取消 |

### 新输入系统（Input System Package）

Unity 推荐的新输入系统，更灵活、支持多设备：

```
// 安装
Window > Package Manager > Input System > Install
```

```
// 创建 Input Actions
1. 右键 > Create > Input Actions
2. 定义 Action Map（如 Player）
3. 添加 Actions（如 Move, Jump, Attack）
4. 绑定按键（如 WASD, Space, Left Click）
5. Generate C# Class 生成代码
```

```csharp
// 新输入系统使用示例
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        inputActions.Player.Jump.performed += OnJump;
    }

    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();

    private void Update()
    {
        // 读取移动输入
        Vector2 moveInput = inputActions.Player.Move.ReadValue<Vector2>();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        // 跳跃逻辑
    }
}
```

> **本章使用旧输入系统**（`Input.GetAxisRaw`），因为更简单、兼容性更好。新输入系统在后续章节介绍。

---

## 7. 精灵动画

### Animation 窗口

创建精灵帧动画：

```
1. 选中 GameObject
2. Window > Animation > Animation
3. 点击 Create 创建 Animation Clip
4. 拖入精灵帧序列
5. 设置采样率（Samples）控制播放速度
```

### Animator Controller

管理多个动画之间的切换：

```
1. 右键 > Create > Animator Controller
2. 拖到 GameObject 的 Animator 组件上
3. 双击打开 Animator 窗口
4. 创建状态（States）：
   - Idle（默认）
   - Run
   - Jump
   - Fall
5. 创建过渡（Transitions）：
   - Idle → Run（条件：Speed > 0.1）
   - Run → Idle（条件：Speed < 0.1）
   - Any State → Jump（条件：IsJumping）
6. 创建参数（Parameters）：
   - Speed: Float
   - IsJumping: Bool
   - IsGrounded: Bool
```

### 通过脚本控制 Animator

```csharp
Animator animator = GetComponent<Animator>();

// 设置参数
animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
animator.SetBool("IsGrounded", isGrounded);
animator.SetBool("IsJumping", rb.velocity.y > 0);

// 播放指定状态
animator.Play("Run");

// 设置播放速度
animator.speed = 1.5f;
```

---

## 8. 实战：可移动可跳跃的 2D 角色

### 项目设置

```
1. 创建新项目（2D 模板）
2. 在 Assets 中创建文件夹：
   - Sprites/   — 存放精灵图片
   - Scripts/   — 存放脚本
   - Prefabs/   — 存放预制体
   - Scenes/    — 存放场景
3. 设置 Layer：
   - Ground     — 地面层
   - Player     — 玩家层
```

### Step 1：导入角色精灵

```
1. 将角色精灵图片拖入 Assets/Sprites/
2. 选中图片，设置：
   - Texture Type: Sprite (2D and UI)
   - Sprite Mode: Multiple（如果是精灵图集）或 Single
   - Pixels Per Unit: 32（根据你的图片分辨率调整）
   - Filter Mode: Point (no filter)（像素风格）
   - Compression: None
3. 如需切割：Sprite Editor > Slice > Apply
4. 将精灵拖入场景创建 GameObject
```

### Step 2：添加 Rigidbody2D + CapsuleCollider2D

```
1. 选中角色 GameObject
2. Add Component > Physics 2D > Rigidbody 2D
   - Body Type: Dynamic
   - Gravity Scale: 3（更紧凑的跳跃手感）
   - Collision Detection: Continuous
   - Freeze Rotation Z: ✅（防止角色旋转）
3. Add Component > Physics 2D > Capsule Collider 2D
   - Size: 调整为角色的碰撞范围
   - Offset: 微调位置使其与精灵对齐
4. 设置 Tag: Player
5. 设置 Layer: Player
```

### Step 3：PlayerController2D.cs

创建 `Assets/Scripts/PlayerController2D.cs`：

```csharp
using UnityEngine;

/// <summary>
/// 2D 平台角色控制器
/// 功能：左右移动、跳跃、地面检测、角色翻转
/// </summary>
public class PlayerController2D : MonoBehaviour
{
    [Header("移动设置")]
    [SerializeField] private float moveSpeed = 7f;

    [Header("跳跃设置")]
    [SerializeField] private float jumpForce = 14f;
    [SerializeField] private float fallMultiplier = 2.5f;   // 下落加速
    [SerializeField] private float lowJumpMultiplier = 2f;   // 短按跳跃减速

    [Header("地面检测")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    // 组件引用
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;

    // 状态
    private bool isGrounded;
    private float moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        // 获取输入
        moveInput = Input.GetAxisRaw("Horizontal");

        // 地面检测
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // 跳跃（在 Update 中检测输入，在 FixedUpdate 中执行物理）
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // 可变跳跃高度：松开跳跃键时减速上升
        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }

        // 角色翻转
        if (moveInput != 0)
        {
            sr.flipX = moveInput < 0;
        }

        // 更新动画
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        // 水平移动（在 FixedUpdate 中处理物理）
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // 改善跳跃手感：下落时增加重力
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        // 短按跳跃时快速下落
        else if (rb.velocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsJumping", rb.velocity.y > 0.1f);
        animator.SetBool("IsFalling", rb.velocity.y < -0.1f);
    }

    // 地面检测可视化（Scene 视图中）
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
```

> 完整版本见 [examples/PlayerController2D.cs](examples/PlayerController2D.cs)。

### Step 4：添加地面

**方式 A：简单 Sprite 地面**

```
1. 创建一个空 GameObject，命名为 "Ground"
2. 添加 Sprite Renderer（使用简单的方块精灵或纯色）
3. Add Component > Box Collider 2D
4. 设置 Layer: Ground
5. 调整 Scale 让它足够宽
```

**方式 B：Tilemap 地面（推荐）**

```
1. Hierarchy > 2D Object > Tilemap > Rectangular
2. 会自动创建 Grid > Tilemap 对象
3. Window > 2D > Tile Palette 打开调色板
4. 将精灵拖入 Tile Palette 创建 Tile
5. 用画笔工具在 Scene 视图中绘制地面
6. 选中 Tilemap 对象，添加 Tilemap Collider 2D
   - 勾选 Used By Composite
7. 添加 Composite Collider 2D
8. Rigidbody 2D 设为 Static
```

### Step 5：设置地面检测

```
1. 在角色下创建一个空子物体，命名为 "GroundCheck"
2. 将其放置在角色脚底位置（Y 值略低于角色底部）
3. 在 PlayerController2D 的 Inspector 中：
   - Ground Check: 拖入 GroundCheck 物体
   - Ground Layer: 选择 Ground 层
```

### Step 6：测试

```
1. 按 Play 运行
2. A/D 或 ←/→ 控制左右移动
3. Space 跳跃
4. 检查：
   - ✅ 角色能在地面左右移动
   - ✅ 按 Space 跳跃，松开 Space 短跳
   - ✅ 角色不会旋转
   - ✅ 角色翻转朝向正确
   - ✅ 离开地面边缘会下落
```

---

## 9. 常见错误

### ❌ 角色穿过地面

**原因**：地面没有 Collider2D，或 Collider2D 没有覆盖整个地面。

**解决**：
- 确保地面有 Collider2D 组件
- Tilemap 需要 Tilemap Collider 2D + Composite Collider 2D
- 检查角色和地面是否在会碰撞的 Layer 上

### ❌ 跳跃不生效

**原因**：地面检测失败，`isGrounded` 始终为 `false`。

**解决**：
- 检查 GroundCheck 物体是否在角色脚底
- 检查 `groundCheckRadius` 是否太小
- 检查地面的 Layer 是否与 `groundLayer` 匹配
- 在 Scene 视图中查看 Gizmos 确认检测范围

### ❌ 角色不断旋转

**原因**：Rigidbody2D 没有锁定 Z 轴旋转。

**解决**：勾选 Rigidbody2D 的 `Freeze Rotation Z`。

### ❌ 碰撞检测不触发回调

**原因**：至少一方没有 Rigidbody2D，或 Layer 不匹配。

**解决**：
- 确保至少一方有 Rigidbody2D
- 检查 Layer Collision Matrix 设置
- 确认 Collider2D 的 `Is Trigger` 设置正确

### ❌ 精灵模糊/锯齿

**原因**：Filter Mode 设置不当。

**解决**：
- 像素风格：Filter Mode = `Point (no filter)`
- 高清风格：Filter Mode = `Bilinear`
- 确保 Compression = None（小图）

### ❌ 精灵大小不对

**原因**：Pixels Per Unit (PPU) 设置与图片分辨率不匹配。

**解决**：
- 调整 PPU 值（像素艺术通常 16 或 32）
- 或者调整 GameObject 的 Scale

---

## 10. 练习题

### 练习 1：二段跳

**任务**：修改 PlayerController2D，支持空中再跳一次。

**提示**：
```csharp
private int jumpCount = 0;
private int maxJumpCount = 2;

// Update 中
if (Input.GetButtonDown("Jump"))
{
    if (isGrounded || jumpCount < maxJumpCount)
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        jumpCount++;
    }
}

// 着地时重置
if (isGrounded)
{
    jumpCount = 0;
}
```

### 练习 2：墙跳

**任务**：角色贴近墙壁时可以蹬墙跳跃。

**提示**：
- 用 `Physics2D.Raycast` 向角色两侧发射射线检测墙壁
- 贴墙时减缓下落速度（`rb.velocity.y = Mathf.Clamp(...)`）
- 按跳跃键时向反方向弹射

### 练习 3：收集品系统

**任务**：创建金币收集品，玩家碰到后消失并加分。

**提示**：
- 创建金币 GameObject，添加 Sprite Renderer + Circle Collider 2D (Is Trigger)
- 创建 `Collectible.cs` 脚本（见 [examples/Collectible.cs](examples/Collectible.cs)）
- 用 `GameManager` 单例管理分数

### 练习 4：移动平台

**任务**：创建一个左右移动的平台，玩家可以站在上面。

**提示**：
- 平台使用 Rigidbody2D (Body Type: Kinematic)
- 用 `MovePosition` 在两个点之间移动
- 玩家站在平台上时自动跟随（Unity 会自动处理摩擦力）

### 练习 5：单向平台

**任务**：创建只能从下方跳上去的平台（如马里奥中的平台）。

**提示**：
- 使用 Platform Effector 2D 组件
- 勾选 `Use One Way`
- Collider2D 的 `Used By Effector` 勾选
- 调整 Surface Arc 控制可通行角度

---

## 11. 知识检查清单

完成本章后，你应该能够回答以下问题：

- [ ] 2D 模式和 3D 模式的核心区别是什么？
- [ ] Sprite Renderer 的 Sorting Layer 和 Order In Layer 有什么作用？
- [ ] Pixels Per Unit (PPU) 如何影响精灵在场景中的大小？
- [ ] 如何将一张精灵图集切割成多个子精灵？
- [ ] Rigidbody2D 的三种 Body Type（Dynamic/Kinematic/Static）各适用于什么场景？
- [ ] Gravity Scale = 0 和 Body Type = Kinematic 的区别是什么？
- [ ] Is Trigger 勾选与不勾选的区别是什么？分别调用什么回调？
- [ ] OnCollisionEnter2D 和 OnTriggerEnter2D 的参数分别是什么？
- [ ] 如何用 Physics2D.OverlapCircle 检测地面？
- [ ] Input.GetAxis 和 Input.GetAxisRaw 的区别是什么？
- [ ] 如何实现可变跳跃高度（按住跳高、松开跳低）？
- [ ] Tilemap 地面需要哪些组件才能与 Rigidbody2D 碰撞？
- [ ] Layer Collision Matrix 的作用是什么？
- [ ] 如何通过脚本翻转精灵朝向？

---

## 下一步

本章建立了 2D 游戏开发的基础。下一章将学习 **Tilemap 地图编辑**——用 Unity 的 Tilemap 系统创建复杂的游戏关卡。

---

> **本章代码**：[examples/](examples/) 目录包含完整的示例脚本。
>
> **Unity 版本**：本章内容基于 Unity 2022 LTS / Unity 6，部分 UI 可能因版本略有差异。
