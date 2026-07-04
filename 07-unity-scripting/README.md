# 第07章：Unity C# 脚本 — 深入 MonoBehaviour 与游戏对象操控

> **系列**: C# 游戏开发教程 · Part 2 Unity 开发
> **前置**: 第06章 Unity 入门（编辑器、GameObject、Component、Transform）
> **实战项目**: 制作一个"靶场"游戏 — 点击生成目标，目标自动旋转并倒计时消失

---

## TL;DR

> 本章深入 Unity C# 脚本开发。你将掌握 MonoBehaviour 生命周期的每个阶段，
> 学会用 GetComponent 获取组件、用 Instantiate/Destroy 创建和销毁物体，
> 理解协程（Coroutine）实现延时逻辑，最终制作一个完整的"靶场"小游戏：
> 点击鼠标在随机位置生成目标，目标自动旋转并在倒计时结束后消失，命中目标得分。

---

## 目录

1. [MonoBehaviour 生命周期](#1-monobehaviour-生命周期)
2. [GetComponent 组件获取](#2-getcomponent-组件获取)
3. [SerializeField 与 public](#3-serializefield-与-public)
4. [物体操作基础](#4-物体操作基础)
5. [实例化与销毁](#5-实例化与销毁)
6. [Vector3 与 Quaternion](#6-vector3-与-quaternion)
7. [Time 类详解](#7-time-类详解)
8. [调试工具](#8-调试工具)
9. [协程 Coroutine](#9-协程-coroutine)
10. [实战：靶场游戏](#10-实战靶场游戏)
11. [常见错误](#11-常见错误)
12. [练习题](#12-练习题)
13. [知识检查清单](#13-知识检查清单)

---

## 1. MonoBehaviour 生命周期

### 1.1 什么是生命周期

MonoBehaviour 是所有 Unity 脚本的基类。Unity 引擎在特定时刻自动调用特定方法，这些方法的执行顺序就是**生命周期**。

```
┌─────────────────────────────────────────────────────────────────┐
│                    MonoBehaviour 生命周期                         │
├─────────────────────────────────────────────────────────────────┤
│                                                                 │
│  场景加载 ──→ Awake() ──→ OnEnable() ──→ Start()               │
│                                                 │               │
│                                                 ▼               │
│              ┌──────────────────────────────────┐               │
│              │         游戏循环 (每帧)           │               │
│              │                                  │               │
│              │  FixedUpdate()  ← 物理计算       │               │
│              │       │                         │               │
│              │       ▼                         │               │
│              │  Update()       ← 游戏逻辑       │               │
│              │       │                         │               │
│              │       ▼                         │               │
│              │  LateUpdate()   ← 摄像机跟随     │               │
│              │                                  │               │
│              └──────────────────────────────────┘               │
│                                                 │               │
│                                                 ▼               │
│  OnDisable() ──→ OnDestroy() ──→ 场景卸载                      │
│                                                                 │
└─────────────────────────────────────────────────────────────────┘
```

### 1.2 各阶段详解

#### Awake() — 唤醒

```csharp
void Awake()
{
    // 执行时机: 对象创建时立即执行（最先调用）
    // 执行次数: 整个生命周期只执行一次
    // 典型用途: 初始化自身引用、单例设置
    
    Debug.Log("Awake: 我诞生了！");
}
```

**Awake 的特点**:
- 即使脚本组件被禁用（disabled），Awake 仍然会执行
- 所有对象的 Awake 在场景加载时统一调用
- 不依赖其他对象的 Awake 完成

#### Start() — 开始

```csharp
void Start()
{
    // 执行时机: 第一帧 Update 之前（仅执行一次）
    // 执行次数: 整个生命周期只执行一次
    // 典型用途: 获取其他组件引用、初始化游戏状态
    
    Debug.Log("Start: 准备就绪！");
}
```

**Awake vs Start**:

| 特性 | Awake | Start |
|------|-------|-------|
| 执行时机 | 对象创建时 | 第一帧之前 |
| 依赖其他对象 | 不保证 | 保证其他对象已 Awake |
| 脚本禁用时 | 仍执行 | 不执行 |
| 典型用途 | 自身初始化 | 获取外部引用 |

#### OnEnable() — 启用

```csharp
void OnEnable()
{
    // 执行时机: 对象或脚本每次被激活时
    // 执行次数: 每次激活都执行
    // 典型用途: 注册事件、重置状态
    
    Debug.Log("OnEnable: 我被激活了！");
}
```

#### Update() — 更新

```csharp
void Update()
{
    // 执行时机: 每帧调用一次
    // 执行频率: 取决于帧率（通常 30-120 FPS）
    // 典型用途: 处理输入、移动、游戏逻辑
    
    float move = Input.GetAxis("Horizontal");
    transform.Translate(Vector3.right * move * Time.deltaTime);
}
```

#### FixedUpdate() — 固定更新

```csharp
void FixedUpdate()
{
    // 执行时机: 固定时间间隔（默认 0.02 秒 = 50 次/秒）
    // 执行频率: 与帧率无关，由 Time.fixedDeltaTime 决定
    // 典型用途: 物理计算、Rigidbody 操作
    
    rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
}
```

**Update vs FixedUpdate**:

| 特性 | Update | FixedUpdate |
|------|--------|-------------|
| 调用频率 | 依赖帧率 | 固定间隔 |
| 默认间隔 | 不固定 | 0.02 秒 |
| 适用场景 | 输入、逻辑 | 物理、Rigidbody |
| Time 类 | deltaTime | fixedDeltaTime |

#### LateUpdate() — 延迟更新

```csharp
void LateUpdate()
{
    // 执行时机: 所有 Update 执行完毕后
    // 典型用途: 摄像机跟随、UI 跟随
    
    // 摄像机跟随玩家
    transform.position = player.position + offset;
}
```

#### OnDisable() — 禁用

```csharp
void OnDisable()
{
    // 执行时机: 对象或脚本每次被禁用时
    // 典型用途: 注销事件、清理状态
    
    Debug.Log("OnDisable: 我被禁用了！");
}
```

#### OnDestroy() — 销毁

```csharp
void OnDestroy()
{
    // 执行时机: 对象被销毁时
    // 典型用途: 清理资源、注销全局事件
    
    Debug.Log("OnDestroy: 我被销毁了！");
}
```

### 1.3 完整生命周期示例

```csharp
using UnityEngine;

public class LifecycleDemo : MonoBehaviour
{
    void Awake()
    {
        Debug.Log("[1] Awake - 对象创建");
    }

    void OnEnable()
    {
        Debug.Log("[2] OnEnable - 对象激活");
    }

    void Start()
    {
        Debug.Log("[3] Start - 第一帧之前");
    }

    void FixedUpdate()
    {
        // 物理更新（每 0.02 秒）
    }

    void Update()
    {
        // 逻辑更新（每帧）
    }

    void LateUpdate()
    {
        // 延迟更新（Update 之后）
    }

    void OnDisable()
    {
        Debug.Log("[4] OnDisable - 对象禁用");
    }

    void OnDestroy()
    {
        Debug.Log("[5] OnDestroy - 对象销毁");
    }
}
```

---

## 2. GetComponent 组件获取

### 2.1 什么是 GetComponent

GetComponent 是获取同一 GameObject 上其他组件的方法。因为 Unity 采用组件模式，你需要通过 GetComponent 来访问挂载在同一物体上的其他组件。

```csharp
// 语法
T component = GetComponent<T>();

// T 是组件类型（如 Rigidbody、Renderer、Collider 等）
```

### 2.2 基本用法

```csharp
using UnityEngine;

public class GetComponentDemo : MonoBehaviour
{
    void Start()
    {
        // 获取 Rigidbody 组件
        Rigidbody rb = GetComponent<Rigidbody>();
        
        // 获取 Renderer 组件
        Renderer renderer = GetComponent<Renderer>();
        
        // 获取 Collider 组件
        Collider col = GetComponent<Collider>();
        
        // 使用获取的组件
        if (rb != null)
        {
            rb.AddForce(Vector3.up * 10f, ForceMode.Impulse);
        }
        
        if (renderer != null)
        {
            renderer.material.color = Color.red;
        }
    }
}
```

### 2.3 缓存组件引用

**重要**: GetComponent 有性能开销，应该缓存常用组件。

```csharp
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // 缓存组件引用（在 Start 中获取一次）
    private Rigidbody rb;
    private Renderer rend;
    private Animator anim;

    void Start()
    {
        // 在 Start 中获取并缓存
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 使用缓存的引用（性能更好）
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * 5f, ForceMode.Impulse);
            anim.SetTrigger("Jump");
        }
    }

    public void ChangeColor(Color color)
    {
        // 直接使用缓存的引用
        rend.material.color = color;
    }
}
```

### 2.4 获取其他物体的组件

```csharp
// 获取其他物体上的组件
GameObject player = GameObject.Find("Player");
Rigidbody playerRb = player.GetComponent<Rigidbody>();

// 获取子物体上的组件
Transform child = transform.GetChild(0);
Renderer childRenderer = child.GetComponent<Renderer>();

// GetComponentInChildren - 在子物体中搜索
Collider col = GetComponentInChildren<Collider>();

// GetComponentInParent - 在父物体中搜索
Canvas canvas = GetComponentInParent<Canvas>();
```

### 2.5 TryGetComponent（推荐）

Unity 2019.2+ 引入的更安全的获取方式：

```csharp
void Start()
{
    // 推荐方式：避免 null 检查
    if (TryGetComponent<Rigidbody>(out var rb))
    {
        rb.AddForce(Vector3.up * 10f, ForceMode.Impulse);
    }
    
    // 传统方式对比
    Rigidbody rb2 = GetComponent<Rigidbody>();
    if (rb2 != null)
    {
        rb2.AddForce(Vector3.up * 10f, ForceMode.Impulse);
    }
}
```

---

## 3. SerializeField 与 public

### 3.1 Inspector 可见性

Unity Inspector 只显示**public**字段和标记了 **[SerializeField]** 的私有字段。

```csharp
using UnityEngine;

public class VisibilityDemo : MonoBehaviour
{
    // ✅ 在 Inspector 中可见（public）
    public int health = 100;
    public string playerName = "Hero";
    
    // ❌ 在 Inspector 中不可见（private）
    private int secretValue = 42;
    
    // ✅ 在 Inspector 中可见（private + SerializeField）
    [SerializeField]
    private float speed = 5f;
    
    // ✅ 带有标签的私有字段
    [SerializeField]
    [Tooltip("跳跃力度")]
    private float jumpForce = 10f;
}
```

### 3.2 public vs [SerializeField]

| 方式 | Inspector 可见 | 其他脚本可访问 | 推荐场景 |
|------|---------------|---------------|----------|
| `public` | ✅ | ✅ | 需要外部访问的配置 |
| `[SerializeField] private` | ✅ | ❌ | 只在 Inspector 配置的参数 |
| `private` | ❌ | ❌ | 内部状态 |

### 3.3 最佳实践

```csharp
using UnityEngine;

public class BestPracticeDemo : MonoBehaviour
{
    [Header("移动设置")]           // Inspector 分组标题
    [SerializeField]
    [Tooltip("移动速度")]
    private float moveSpeed = 5f;   // 私有 + Inspector 可配置

    [SerializeField]
    [Range(0f, 100f)]               // 滑块范围
    private float jumpForce = 10f;

    [Header("视觉效果")]
    [SerializeField]
    private Color playerColor = Color.blue;

    [SerializeField]
    private ParticleSystem hitEffect;  // 拖拽引用

    // 公开属性（其他脚本可读取）
    public float MoveSpeed => moveSpeed;
    public float JumpForce => jumpForce;

    // 私有状态（外部不可见）
    private int currentHealth;
    private bool isGrounded;
}
```

### 3.4 Inspector 属性特性

```csharp
using UnityEngine;

public class InspectorAttributes : MonoBehaviour
{
    [Header("基本设置")]
    public string title = "Default";

    [Tooltip("鼠标悬停时显示的提示")]
    public float value = 1f;

    [Range(0f, 100f)]  // 滑块
    public float sliderValue = 50f;

    [Min(1f)]  // 最小值限制
    public int minCount = 1;

    [Space(10)]  // 间距
    public float afterSpace;

    [Header("高级设置")]
    [Multiline(3)]  // 多行文本
    public string description = "Line1\nLine2\nLine3";

    [TextArea(2, 5)]  // 文本区域（最小2行，最大5行）
    public string longText;

    [ColorUsage(true, true)]  // HDR 颜色选择器
    public Color hdrColor = Color.white;
}
```

---

## 4. 物体操作基础

### 4.1 gameObject 属性

每个 MonoBehaviour 都有 `gameObject` 属性，指向当前脚本挂载的 GameObject。

```csharp
void Start()
{
    // 获取当前 GameObject
    GameObject myObj = gameObject;
    
    // 常用属性
    string name = gameObject.name;          // 物体名称
    string tag = gameObject.tag;            // 标签
    int layer = gameObject.layer;           // 层级
    bool active = gameObject.activeSelf;    // 是否激活
    
    // 修改属性
    gameObject.name = "NewName";
    gameObject.tag = "Player";
    gameObject.SetActive(false);  // 禁用物体
}
```

### 4.2 transform 属性

transform 是访问 Transform 组件的快捷方式。

```csharp
void Update()
    {
        // 位置
        Vector3 pos = transform.position;           // 世界坐标
        Vector3 localPos = transform.localPosition;  // 局部坐标
        
        // 旋转
        Quaternion rot = transform.rotation;
        Vector3 euler = transform.eulerAngles;       // 欧拉角
        
        // 缩放
        Vector3 scale = transform.localScale;
        
        // 方向
        Vector3 forward = transform.forward;  // 前方
        Vector3 up = transform.up;            // 上方
        Vector3 right = transform.right;      // 右方
    }
```

### 4.3 Tag 标签

Tag 用于标识物体类型，常用于查找和条件判断。

```csharp
void OnTriggerEnter(Collider other)
{
    // 检查标签
    if (other.CompareTag("Enemy"))
    {
        Debug.Log("碰到敌人！");
    }
    
    if (other.CompareTag("Pickup"))
    {
        Debug.Log("捡到道具！");
    }
}

// 通过标签查找物体
GameObject player = GameObject.FindWithTag("Player");
GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
```

### 4.4 Layer 层级

Layer 用于物理碰撞过滤和摄像机渲染过滤。

```csharp
void Start()
{
    // 获取层级
    int myLayer = gameObject.layer;
    string layerName = LayerMask.LayerToName(myLayer);
    
    // 设置层级
    gameObject.layer = LayerMask.NameToLayer("Player");
}
```

---

## 5. 实例化与销毁

### 5.1 Instantiate 实例化

Instantiate 用于在运行时创建新的 GameObject。

```csharp
using UnityEngine;

public class SpawnExample : MonoBehaviour
{
    [SerializeField]
    private GameObject prefab;  // 在 Inspector 中拖入 Prefab

    public void SpawnObject()
    {
        // 基本实例化
        GameObject newObj = Instantiate(prefab);
        
        // 指定位置和旋转
        GameObject newObj2 = Instantiate(
            prefab,
            new Vector3(0, 1, 0),           // 位置
            Quaternion.Euler(0, 45, 0)       // 旋转
        );
        
        // 指定父物体
        GameObject newObj3 = Instantiate(prefab, transform);
    }
}
```

### 5.2 Instantiate 详解

```csharp
// 重载 1: 基本实例化
GameObject obj = Instantiate(prefab);

// 重载 2: 指定位置和旋转
GameObject obj = Instantiate(prefab, position, rotation);

// 重载 3: 指定父物体
GameObject obj = Instantiate(prefab, parentTransform);

// 重载 4: 指定父物体 + 世界坐标
GameObject obj = Instantiate(prefab, parentTransform, true);

// 重载 5: 指定父物体 + 局部坐标
GameObject obj = Instantiate(prefab, parentTransform, false);
```

### 5.3 Destroy 销毁

```csharp
// 销毁物体
Destroy(gameObject);

// 延迟销毁（2秒后）
Destroy(gameObject, 2f);

// 销毁组件
Destroy(GetComponent<Rigidbody>());

// 销毁其他物体
Destroy(otherGameObject);
```

### 5.4 对象池概念

频繁创建和销毁物体会导致内存碎片和性能问题。对象池（Object Pool）是一种优化技术：

```csharp
using UnityEngine;
using System.Collections.Generic;

public class ObjectPool : MonoBehaviour
{
    [SerializeField]
    private GameObject prefab;

    [SerializeField]
    private int poolSize = 10;

    private Queue<GameObject> pool = new Queue<GameObject>();

    void Start()
    {
        // 预创建对象
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            pool.Enqueue(obj);
        }
    }

    public GameObject GetObject()
    {
        if (pool.Count > 0)
        {
            GameObject obj = pool.Dequeue();
            obj.SetActive(true);
            return obj;
        }
        
        // 池中无可用对象，创建新的
        return Instantiate(prefab);
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}
```

---

## 6. Vector3 与 Quaternion

### 6.1 Vector3 基础

Vector3 表示三维向量，用于位置、方向、速度等。

```csharp
// 创建向量
Vector3 pos = new Vector3(1, 2, 3);
Vector3 zero = Vector3.zero;       // (0, 0, 0)
Vector3 one = Vector3.one;         // (1, 1, 1)

// 方向向量
Vector3.up       // (0, 1, 0)
Vector3.down     // (0, -1, 0)
Vector3.forward  // (0, 0, 1)
Vector3.back     // (0, 0, -1)
Vector3.left     // (-1, 0, 0)
Vector3.right    // (1, 0, 0)
```

### 6.2 Vector3 运算

```csharp
Vector3 a = new Vector3(1, 2, 3);
Vector3 b = new Vector3(4, 5, 6);

// 加法
Vector3 sum = a + b;           // (5, 7, 9)

// 减法
Vector3 diff = b - a;          // (3, 3, 3)

// 标量乘法
Vector3 scaled = a * 2f;       // (2, 4, 6)

// 距离
float distance = Vector3.Distance(a, b);

// 长度
float magnitude = a.magnitude;

// 归一化（单位向量）
Vector3 normalized = a.normalized;

// 点积（判断方向关系）
float dot = Vector3.Dot(a.normalized, b.normalized);

// 叉积（垂直向量）
Vector3 cross = Vector3.Cross(a, b);

// 线性插值
Vector3 lerped = Vector3.Lerp(a, b, 0.5f);  // 中间点
```

### 6.3 Quaternion 四元数

Quaternion 用于表示旋转，避免万向节锁（Gimbal Lock）。

```csharp
// 创建旋转
Quaternion identity = Quaternion.identity;              // 无旋转
Quaternion rot = Quaternion.Euler(0, 45, 0);           // 绕 Y 轴旋转 45°
Quaternion fromTo = Quaternion.LookRotation(direction); // 面向某个方向

// 欧拉角 ↔ 四元数
Vector3 euler = rot.eulerAngles;                        // 四元数 → 欧拉角
Quaternion quat = Quaternion.Euler(30, 60, 90);        // 欧拉角 → 四元数

// 旋转插值（平滑旋转）
Quaternion targetRot = Quaternion.Euler(0, 90, 0);
transform.rotation = Quaternion.Slerp(
    transform.rotation,   // 当前旋转
    targetRot,            // 目标旋转
    Time.deltaTime * 2f   // 插值速度
);

// 面向目标
Vector3 direction = target.position - transform.position;
Quaternion lookRot = Quaternion.LookRotation(direction);
transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 5f);
```

### 6.4 常用旋转操作

```csharp
void Update()
{
    // 绕轴旋转
    transform.Rotate(Vector3.up, 90f * Time.deltaTime);           // 绕 Y 轴
    transform.Rotate(Vector3.right, 45f * Time.deltaTime);        // 绕 X 轴
    
    // 绕自身轴旋转
    transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.Self);
    
    // 绕世界轴旋转
    transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
    
    // 绕指定点旋转
    transform.RotateAround(point, axis, angle);
}
```

---

## 7. Time 类详解

### 7.1 Time 常用属性

```csharp
void Update()
{
    // deltaTime: 上一帧到当前帧的时间（秒）
    // 用于帧率无关的运动
    float step = speed * Time.deltaTime;
    
    // time: 游戏开始后的总时间（秒）
    // 用于计时、周期性事件
    float elapsed = Time.time;
    
    // fixedDeltaTime: FixedUpdate 的时间间隔（默认 0.02）
    // 在 FixedUpdate 中使用
    float fixedStep = speed * Time.fixedDeltaTime;
    
    // unscaledDeltaTime: 不受 timeScale 影响的 deltaTime
    // 用于暂停菜单等不受时间缩放影响的逻辑
    float unscaledStep = speed * Time.unscaledDeltaTime;
    
    // realtimeSinceStartup: 真实时间（不受暂停影响）
    float realTime = Time.realtimeSinceStartup;
}
```

### 7.2 Time.timeScale 慢动作

```csharp
public class TimeController : MonoBehaviour
{
    [SerializeField]
    private float slowMotionScale = 0.2f;

    public void EnableSlowMotion()
    {
        Time.timeScale = slowMotionScale;
        // 注意: FixedUpdate 频率也会相应降低
    }

    public void DisableSlowMotion()
    {
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        // 在 Update 中使用 deltaTime（自动受 timeScale 影响）
        float move = speed * Time.deltaTime;
        
        // 在暂停时仍需运行的逻辑使用 unscaledDeltaTime
        float uiAnim = speed * Time.unscaledDeltaTime;
    }
}
```

### 7.3 deltaTime 使用场景

```csharp
void Update()
{
    // ✅ 正确: 帧率无关的移动
    transform.Translate(Vector3.forward * speed * Time.deltaTime);
    
    // ✅ 正确: 帧率无关的旋转
    transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    
    // ✅ 正确: 帧率无关的插值
    transform.position = Vector3.Lerp(start, end, t * Time.deltaTime);
    
    // ❌ 错误: 不使用 deltaTime（帧率依赖）
    transform.Translate(Vector3.forward * speed);
    
    // ❌ 错误: 在 FixedUpdate 中使用 deltaTime
    // 应该使用 fixedDeltaTime
    rb.AddForce(Vector3.up * force * Time.deltaTime);
}
```

---

## 8. 调试工具

### 8.1 Debug.Log 日志

```csharp
void Start()
{
    // 普通日志（白色）
    Debug.Log("游戏开始！");
    
    // 警告日志（黄色）
    Debug.LogWarning("血量过低！");
    
    // 错误日志（红色）
    Debug.LogError("找不到玩家！");
    
    // 格式化日志
    Debug.Log($"玩家位置: {transform.position}");
    Debug.LogFormat("血量: {0}/{1}", currentHealth, maxHealth);
    
    // 带上下文的日志（点击可定位到物体）
    Debug.Log("消息", gameObject);
}
```

### 8.2 Debug.DrawLine 画线

```csharp
void Update()
{
    // 画线段（仅在 Scene 视图可见）
    Debug.DrawLine(
        transform.position,                    // 起点
        transform.position + transform.forward * 5f,  // 终点
        Color.red,                             // 颜色
        0f,                                    // 持续时间（0 = 一帧）
        true                                   // 深度测试（false = 始终可见）
    );
}
```

### 8.3 Debug.DrawRay 射线

```csharp
void Update()
{
    // 画射线
    Debug.DrawRay(
        transform.position,      // 起点
        transform.forward * 10f, // 方向和长度
        Color.green              // 颜色
    );
    
    // 配合 Raycast 使用
    RaycastHit hit;
    if (Physics.Raycast(transform.position, transform.forward, out hit, 10f))
    {
        Debug.DrawRay(transform.position, transform.forward * hit.distance, Color.red);
        Debug.Log($"击中: {hit.collider.name}");
    }
    else
    {
        Debug.DrawRay(transform.position, transform.forward * 10f, Color.green);
    }
}
```

### 8.4 Gizmos 辅助绘图

```csharp
using UnityEngine;

public class GizmoDemo : MonoBehaviour
{
    [SerializeField]
    private float detectionRadius = 5f;

    // 在 Scene 视图中绘制辅助图形
    void OnDrawGizmos()
    {
        // 绘制球体
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }

    // 仅在选中物体时绘制
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        // 绘制线段
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 3f);
    }
}
```

---

## 9. 协程 Coroutine

### 9.1 什么是协程

协程是一种特殊的函数，可以在执行过程中**暂停**，等待一段时间或条件满足后**继续执行**。

```
普通函数: 执行 → 完成
协程:     执行 → 暂停 → 等待 → 继续 → 完成
```

### 9.2 基本语法

```csharp
using UnityEngine;
using System.Collections;

public class CoroutineDemo : MonoBehaviour
{
    void Start()
    {
        // 启动协程
        StartCoroutine(MyCoroutine());
    }

    // 协程方法（返回 IEnumerator）
    IEnumerator MyCoroutine()
    {
        Debug.Log("协程开始");
        
        // 等待 2 秒
        yield return new WaitForSeconds(2f);
        
        Debug.Log("2 秒后");
        
        // 等待下一帧
        yield return null;
        
        Debug.Log("下一帧");
        
        // 等待条件满足
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));
        
        Debug.Log("按下空格键");
        
        // 等待固定时间（不受 timeScale 影响）
        yield return new WaitForSecondsRealtime(1f);
        
        Debug.Log("真实时间 1 秒后");
    }
}
```

### 9.3 yield return 类型

```csharp
IEnumerator CoroutineExamples()
{
    // 等待指定秒数（受 timeScale 影响）
    yield return new WaitForSeconds(2f);
    
    // 等待指定秒数（不受 timeScale 影响）
    yield return new WaitForSecondsRealtime(2f);
    
    // 等待下一帧
    yield return null;
    
    // 等待 FixedUpdate
    yield return new WaitForFixedUpdate();
    
    // 等待 EndOfFrame（所有渲染完成后）
    yield return new WaitForEndOfFrame();
    
    // 等待条件满足
    yield return new WaitUntil(() => someCondition == true);
    
    // 等待条件不满足
    yield return new WaitWhile(() => isLoading == true);
    
    // 等待另一个协程完成
    yield return StartCoroutine(AnotherCoroutine());
}
```

### 9.4 停止协程

```csharp
public class CoroutineControl : MonoBehaviour
{
    private Coroutine currentCoroutine;

    void Start()
    {
        // 保存协程引用
        currentCoroutine = StartCoroutine(TimerCoroutine());
    }

    IEnumerator TimerCoroutine()
    {
        while (true)
        {
            Debug.Log("计时中...");
            yield return new WaitForSeconds(1f);
        }
    }

    public void StopTimer()
    {
        // 方式 1: 通过引用停止
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        
        // 方式 2: 通过方法名停止
        StopCoroutine("TimerCoroutine");
        
        // 方式 3: 停止所有协程
        StopAllCoroutines();
    }
}
```

### 9.5 协程实战：倒计时

```csharp
using UnityEngine;
using System.Collections;

public class Countdown : MonoBehaviour
{
    [SerializeField]
    private float countdownTime = 10f;

    private float currentTime;

    void Start()
    {
        StartCoroutine(CountdownCoroutine());
    }

    IEnumerator CountdownCoroutine()
    {
        currentTime = countdownTime;
        
        while (currentTime > 0)
        {
            Debug.Log($"倒计时: {currentTime:F1}");
            yield return new WaitForSeconds(0.1f);
            currentTime -= 0.1f;
        }
        
        Debug.Log("时间到！");
        OnCountdownComplete();
    }

    void OnCountdownComplete()
    {
        // 倒计时结束后的逻辑
    }
}
```

---

## 10. 实战：靶场游戏

### 10.1 项目概述

我们将制作一个"靶场"游戏：
- 点击鼠标在场景中生成目标
- 目标自动旋转
- 目标在倒计时结束后自动消失
- 命中目标得分
- 显示当前分数

### 10.2 目标脚本 Target.cs

```csharp
using UnityEngine;
using System.Collections;

/// <summary>
/// 靶子脚本：自动旋转 + 倒计时消失
/// </summary>
public class Target : MonoBehaviour
{
    [Header("旋转设置")]
    [SerializeField]
    private float rotateSpeed = 90f;

    [SerializeField]
    private Vector3 rotateAxis = Vector3.up;

    [Header("生命周期")]
    [SerializeField]
    private float lifetime = 5f;

    [SerializeField]
    private float fadeTime = 1f;

    [Header("得分")]
    [SerializeField]
    private int scoreValue = 10;

    private Renderer targetRenderer;
    private Collider targetCollider;
    private float currentAlpha = 1f;

    void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        targetCollider = GetComponent<Collider>();
    }

    void Start()
    {
        StartCoroutine(LifetimeCoroutine());
    }

    void Update()
    {
        // 自动旋转
        transform.Rotate(rotateAxis, rotateSpeed * Time.deltaTime);
    }

    IEnumerator LifetimeCoroutine()
    {
        // 等待生命周期结束
        yield return new WaitForSeconds(lifetime - fadeTime);

        // 开始淡出
        yield return StartCoroutine(FadeOut());

        // 销毁物体
        Destroy(gameObject);
    }

    IEnumerator FadeOut()
    {
        float elapsed = 0f;
        Color originalColor = targetRenderer.material.color;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            currentAlpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            
            Color newColor = originalColor;
            newColor.a = currentAlpha;
            targetRenderer.material.color = newColor;

            yield return null;
        }

        // 禁用碰撞器
        if (targetCollider != null)
        {
            targetCollider.enabled = false;
        }
    }

    public void OnHit()
    {
        // 被击中时的处理
        Debug.Log($"击中目标！得分: {scoreValue}");
        
        // 添加分数
        GameManager.Instance.AddScore(scoreValue);
        
        // 销毁
        Destroy(gameObject);
    }

    public int GetScoreValue()
    {
        return scoreValue;
    }
}
```

### 10.3 生成器脚本 TargetSpawner.cs

```csharp
using UnityEngine;

/// <summary>
/// 靶子生成器：点击鼠标生成目标
/// </summary>
public class TargetSpawner : MonoBehaviour
{
    [Header("生成设置")]
    [SerializeField]
    private GameObject targetPrefab;

    [SerializeField]
    private LayerMask spawnLayerMask;

    [SerializeField]
    private float spawnHeight = 0.5f;

    [Header("生成范围")]
    [SerializeField]
    private Vector2 spawnRangeX = new Vector2(-5f, 5f);

    [SerializeField]
    private Vector2 spawnRangeZ = new Vector2(-5f, 5f);

    [Header("生成限制")]
    [SerializeField]
    private int maxTargets = 10;

    [SerializeField]
    private float spawnCooldown = 0.5f;

    private float lastSpawnTime;

    void Update()
    {
        // 检测鼠标点击
        if (Input.GetMouseButtonDown(0))
        {
            TrySpawnAtClick();
        }

        // 按空格随机生成
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnRandom();
        }
    }

    void TrySpawnAtClick()
    {
        // 冷却检查
        if (Time.time - lastSpawnTime < spawnCooldown)
            return;

        // 数量限制检查
        if (GameObject.FindGameObjectsWithTag("Target").Length >= maxTargets)
        {
            Debug.Log("目标数量已达上限！");
            return;
        }

        // 从摄像机发射射线
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, spawnLayerMask))
        {
            // 在点击位置生成目标
            Vector3 spawnPosition = hit.point + Vector3.up * spawnHeight;
            SpawnTarget(spawnPosition);
            lastSpawnTime = Time.time;
        }
    }

    void SpawnRandom()
    {
        // 数量限制检查
        if (GameObject.FindGameObjectsWithTag("Target").Length >= maxTargets)
            return;

        // 随机位置
        float x = Random.Range(spawnRangeX.x, spawnRangeX.y);
        float z = Random.Range(spawnRangeZ.x, spawnRangeZ.y);
        Vector3 spawnPosition = new Vector3(x, spawnHeight, z);

        SpawnTarget(spawnPosition);
    }

    void SpawnTarget(Vector3 position)
    {
        // 实例化目标
        GameObject target = Instantiate(
            targetPrefab,
            position,
            Quaternion.identity
        );

        // 随机旋转轴
        Target targetScript = target.GetComponent<Target>();
        if (targetScript != null)
        {
            // 可以在这里设置随机参数
        }

        Debug.Log($"生成目标: {position}");
    }
}
```

### 10.4 游戏管理器 GameManager.cs

```csharp
using UnityEngine;

/// <summary>
/// 游戏管理器：单例模式，管理分数和游戏状态
/// </summary>
public class GameManager : MonoBehaviour
{
    // 单例实例
    public static GameManager Instance { get; private set; }

    [Header("游戏设置")]
    [SerializeField]
    private int startingScore = 0;

    [SerializeField]
    private bool useMouseClick = true;

    // 游戏状态
    private int currentScore;
    private int targetsHit;
    private int targetsMissed;

    void Awake()
    {
        // 单例模式实现
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // 初始化分数
        currentScore = startingScore;
    }

    void Update()
    {
        // 按 R 重置分数
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetScore();
        }

        // 按 ESC 退出
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void AddScore(int points)
    {
        currentScore += points;
        targetsHit++;
        Debug.Log($"得分！当前分数: {currentScore}");
    }

    public void SubtractScore(int points)
    {
        currentScore -= points;
        if (currentScore < 0) currentScore = 0;
        targetsMissed++;
        Debug.Log($"扣分！当前分数: {currentScore}");
    }

    public void ResetScore()
    {
        currentScore = startingScore;
        targetsHit = 0;
        targetsMissed = 0;
        Debug.Log("分数已重置！");
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    public int GetTargetsHit()
    {
        return targetsHit;
    }

    // 在 Scene 视图中显示分数
    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 24;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(10, 10, 300, 30), $"分数: {currentScore}", style);
        GUI.Label(new Rect(10, 40, 300, 30), $"命中: {targetsHit}", style);
        GUI.Label(new Rect(10, 70, 300, 30), "按 R 重置 | 按 ESC 退出", style);
    }
}
```

### 10.5 场景搭建步骤

```
1. 创建地面:
   - GameObject → 3D Object → Plane
   - Scale: (2, 1, 2)
   - 添加碰撞器（默认已有）

2. 创建摄像机:
   - 调整位置: (0, 10, 0)
   - 旋转: (90, 0, 0) — 俯视角
   - 或者: (0, 8, -10) — 第三人称视角

3. 创建 Target Prefab:
   - 创建一个 Cylinder 或 Cube
   - 缩放: (1, 0.1, 1) — 扁平靶子
   - 添加 Target.cs 脚本
   - 设置 Tag 为 "Target"
   - 拖入 Project 面板创建 Prefab
   - 删除场景中的实例

4. 创建 GameManager:
   - 创建空物体 (Create Empty)
   - 命名为 "GameManager"
   - 添加 GameManager.cs 脚本

5. 创建 Spawner:
   - 创建空物体
   - 命名为 "TargetSpawner"
   - 添加 TargetSpawner.cs 脚本
   - 在 Inspector 中设置 Target Prefab

6. 设置 Layer:
   - 创建新 Layer: "Ground"
   - 地面物体设置为 Ground Layer
   - Spawner 的 Spawn Layer Mask 设置为 Ground

7. 测试运行:
   - 点击 Play
   - 点击鼠标生成目标
   - 观察目标旋转和消失
```

---

## 11. 常见错误

### 11.1 NullReferenceException

```
错误: "NullReferenceException: Object reference not set to an instance of an object"

原因:
├── GetComponent 返回 null（组件不存在）
├── GameObject.Find 返回 null（找不到物体）
├── Prefab 未赋值（Inspector 中未拖拽）
└── 协程中访问已销毁的物体

解决:
// ✅ 正确: 空值检查
Rigidbody rb = GetComponent<Rigidbody>();
if (rb != null)
{
    rb.AddForce(Vector3.up);
}

// ✅ 正确: TryGetComponent
if (TryGetComponent<Rigidbody>(out var rb))
{
    rb.AddForce(Vector3.up);
}
```

### 11.2 物体销毁后访问

```
错误: 在物体销毁后仍然访问它

原因:
├── Destroy 后继续访问引用
├── 协程中物体被销毁后继续执行
└── 事件回调中物体已被销毁

解决:
// ✅ 正确: 检查物体是否有效
if (target != null)
{
    target.DoSomething();
}

// ✅ 正确: 使用 Object 转换检查
if ((Object)target != null)
{
    target.DoSomething();
}
```

### 11.3 协程不执行

```
检查清单:
├── 方法是否返回 IEnumerator？
├── 是否使用 StartCoroutine() 启动？
├── GameObject 是否激活？
├── 脚本是否启用？
└── yield return 语法是否正确？
```

### 11.4 Instantiate 后物体不可见

```
原因:
├── 位置在摄像机视野外
├── 缩放为 0
├── 材质缺失
└── 层级被隐藏

解决:
// 实例化后设置位置
GameObject obj = Instantiate(prefab);
obj.transform.position = Vector3.zero;  // 确保在视野内
```

### 11.5 GetComponent 性能问题

```
❌ 错误: 在 Update 中频繁调用
void Update()
{
    GetComponent<Rigidbody>().AddForce(Vector3.up);  // 每帧都查找
}

✅ 正确: 缓存引用
private Rigidbody rb;
void Start()
{
    rb = GetComponent<Rigidbody>();  // 只查找一次
}
void Update()
{
    rb.AddForce(Vector3.up);
}
```

---

## 12. 练习题

### 练习 1: 生命周期观察

创建一个脚本，在每个生命周期方法中输出日志，观察执行顺序：

```csharp
// 练习要求:
// 1. 在 Awake, Start, OnEnable, Update, FixedUpdate, LateUpdate 中输出日志
// 2. 运行游戏，观察 Console 输出顺序
// 3. 禁用物体，观察 OnDisable 何时执行
// 4. 销毁物体，观察 OnDestroy 何时执行
```

### 练习 2: 改进靶场游戏

在基础靶场游戏上添加功能：

```csharp
// 练习要求:
// 1. 添加不同类型的目标（不同分值、不同旋转速度）
// 2. 添加目标生成的音效
// 3. 添加命中目标的粒子效果
// 4. 添加计时器（限时模式）
// 5. 添加最高分记录
```

### 练习 3: 对象池实现

将靶场游戏改用对象池：

```csharp
// 练习要求:
// 1. 创建 ObjectPool 脚本
// 2. 预创建 20 个目标
// 3. 使用 GetObject/ReturnObject 替代 Instantiate/Destroy
// 4. 对比性能差异
```

### 练习 4: 协程动画

使用协程实现简单动画：

```csharp
// 练习要求:
// 1. 实现物体上下浮动（使用 Mathf.Sin）
// 2. 实现颜色渐变（从红到绿）
// 3. 实现缩放动画（呼吸效果）
// 4. 组合多个动画
```

### 练习 5: 摄像机控制

创建一个摄像机跟随脚本：

```csharp
// 练习要求:
// 1. 摄像机跟随鼠标位置（在一定范围内）
// 2. 平滑跟随（使用 Lerp）
// 3. 限制摄像机移动范围
// 4. 滚轮缩放
```

---

## 13. 知识检查清单

```
MonoBehaviour 生命周期:
├── ✅ 理解 Awake, Start, OnEnable 的执行顺序
├── ✅ 区分 Update 和 FixedUpdate 的用途
├── ✅ 知道 LateUpdate 的典型用途（摄像机跟随）
├── ✅ 理解 OnDisable 和 OnDestroy 的触发时机
└── ✅ 能在正确的生命周期方法中初始化代码

组件获取:
├── ✅ 使用 GetComponent<T>() 获取组件
├── ✅ 理解为什么需要缓存组件引用
├── ✅ 使用 TryGetComponent 更安全地获取组件
├── ✅ 知道 GetComponentInChildren 和 GetComponentInParent
└── ✅ 理解 GetComponent 的性能影响

Inspector 配置:
├── ✅ 区分 public 和 [SerializeField] 的用途
├── ✅ 使用 [Header], [Tooltip], [Range] 等特性
├── ✅ 理解 Inspector 可见性的规则
└── ✅ 设计良好的 Inspector 布局

物体操作:
├── ✅ 使用 gameObject 和 transform 属性
├── ✅ 理解 Tag 和 Layer 的用途
├── ✅ 使用 GameObject.Find 和 FindWithTag 查找物体
└── ✅ 操作物体的激活状态

实例化与销毁:
├── ✅ 使用 Instantiate 创建物体
├── ✅ 使用 Destroy 销毁物体
├── ✅ 理解对象池的概念和优势
└── ✅ 处理销毁后的空引用问题

数学基础:
├── ✅ 使用 Vector3 进行位置和方向计算
├── ✅ 使用 Quaternion 进行旋转
├── ✅ 理解 Lerp 和 Slerp 的用途
└── ✅ 使用 Time.deltaTime 实现帧率无关的运动

协程:
├── ✅ 创建和启动协程
├── ✅ 使用 yield return 等待
├── ✅ 理解不同 yield 类型的用途
├── ✅ 停止协程的方法
└── ✅ 使用协程实现延时逻辑

调试:
├── ✅ 使用 Debug.Log 输出日志
├── ✅ 使用 Debug.DrawLine/DrawRay 可视化
├── ✅ 使用 Gizmos 绘制辅助图形
└── ✅ 识别和修复常见错误
```

---

## 下一步

在下一章中，我们将学习：

- 2D 游戏开发（Sprite、动画）
- 物理系统（碰撞检测、触发器）
- 粒子系统
- 音效系统
- 完善我们的 2D 平台跳跃游戏

**继续学习**: [第08章 — 2D 游戏开发](../08-2d-development/)

---

## 参考资源

```
官方文档:
├── MonoBehaviour: https://docs.unity3d.com/ScriptReference/MonoBehaviour.html
├── Instantiate: https://docs.unity3d.com/ScriptReference/Object.Instantiate.html
├── Destroy: https://docs.unity3d.com/ScriptReference/Object.Destroy.html
├── Coroutine: https://docs.unity3d.com/Manual/Coroutines.html
├── Vector3: https://docs.unity3d.com/ScriptReference/Vector3.html
├── Quaternion: https://docs.unity3d.com/ScriptReference/Quaternion.html
└── Time: https://docs.unity3d.com/ScriptReference/Time.html

推荐教程:
├── Unity 官方: Scripting Basics
├── Brackeys: C# Scripting
└── Code Monkey: Unity Tutorial Series
```

---

*本章完成时间: 约 3-4 小时*
*难度: ⭐⭐⭐☆☆（中级）*
