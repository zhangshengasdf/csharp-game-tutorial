# Unity MonoBehaviour 生命周期速查表

## 执行顺序图

```
场景加载
    │
    ▼
┌─────────────────────────────────────────────────────────────────┐
│                    初始化阶段                                     │
├─────────────────────────────────────────────────────────────────┤
│  Awake()        → 对象创建时立即执行（最先）                      │
│  OnEnable()     → 对象每次激活时执行                              │
│  Start()        → 第一帧 Update 之前执行（仅一次）                │
└─────────────────────────────────────────────────────────────────┘
    │
    ▼
┌─────────────────────────────────────────────────────────────────┐
│                    游戏循环（每帧重复）                           │
├─────────────────────────────────────────────────────────────────┤
│  FixedUpdate()  → 固定时间间隔（默认 0.02s）- 物理计算           │
│  Update()       → 每帧调用 - 游戏逻辑                            │
│  LateUpdate()   → Update 之后 - 摄像机跟随                       │
└─────────────────────────────────────────────────────────────────┘
    │
    ▼
┌─────────────────────────────────────────────────────────────────┐
│                    清理阶段                                       │
├─────────────────────────────────────────────────────────────────┤
│  OnDisable()    → 对象每次禁用时执行                              │
│  OnDestroy()    → 对象销毁时执行                                  │
└─────────────────────────────────────────────────────────────────┘
    │
    ▼
场景卸载
```

## 各阶段详解

### Awake()
- **时机**: 对象创建时立即执行
- **次数**: 整个生命周期一次
- **禁用时**: 仍会执行
- **用途**: 自身初始化、单例设置、获取自身组件

```csharp
void Awake()
{
    // 获取自身组件
    rb = GetComponent<Rigidbody>();
    
    // 单例设置
    if (Instance == null) Instance = this;
}
```

### OnEnable()
- **时机**: 对象或脚本每次激活时
- **次数**: 每次激活都执行
- **用途**: 注册事件、重置状态

```csharp
void OnEnable()
{
    // 注册事件
    EventManager.OnHit += HandleHit;
}
```

### Start()
- **时机**: 第一帧 Update 之前
- **次数**: 整个生命周期一次
- **禁用时**: 不会执行
- **用途**: 获取其他对象引用、初始化游戏状态

```csharp
void Start()
{
    // 获取其他对象（此时其他对象已 Awake）
    player = GameObject.Find("Player");
    
    // 初始化游戏状态
    currentHealth = maxHealth;
}
```

### FixedUpdate()
- **时机**: 固定时间间隔（默认 0.02 秒）
- **频率**: 与帧率无关
- **用途**: 物理计算、Rigidbody 操作

```csharp
void FixedUpdate()
{
    // 物理操作
    rb.AddForce(Vector3.up * force);
    rb.MovePosition(targetPosition);
}
```

### Update()
- **时机**: 每帧调用
- **频率**: 依赖帧率
- **用途**: 输入处理、游戏逻辑、移动

```csharp
void Update()
{
    // 输入检测
    if (Input.GetKeyDown(KeyCode.Space))
    {
        Jump();
    }
    
    // 帧率无关移动
    transform.Translate(direction * speed * Time.deltaTime);
}
```

### LateUpdate()
- **时机**: 所有 Update 执行完毕后
- **频率**: 与 Update 相同
- **用途**: 摄像机跟随、UI 跟随

```csharp
void LateUpdate()
{
    // 摄像机跟随（确保在角色移动后更新）
    camera.position = player.position + offset;
}
```

### OnDisable()
- **时机**: 对象或脚本每次禁用时
- **次数**: 每次禁用都执行
- **用途**: 注销事件、清理状态

```csharp
void OnDisable()
{
    // 注销事件
    EventManager.OnHit -= HandleHit;
}
```

### OnDestroy()
- **时机**: 对象销毁时
- **次数**: 仅一次
- **用途**: 清理资源、注销全局事件

```csharp
void OnDestroy()
{
    // 清理资源
    Destroy(material);
}
```

## 常见问题

### Q: Awake 和 Start 的区别？
| 特性 | Awake | Start |
|------|-------|-------|
| 执行时机 | 对象创建时 | 第一帧之前 |
| 依赖其他对象 | 不保证 | 保证已 Awake |
| 脚本禁用时 | 仍执行 | 不执行 |

### Q: Update 和 FixedUpdate 的区别？
| 特性 | Update | FixedUpdate |
|------|--------|-------------|
| 调用频率 | 依赖帧率 | 固定间隔 |
| 默认间隔 | 不固定 | 0.02 秒 |
| Time 类 | deltaTime | fixedDeltaTime |
| 用途 | 输入、逻辑 | 物理、Rigidbody |

### Q: 为什么需要 LateUpdate？
用于确保在所有 Update 执行完毕后再更新摄像机，避免抖动。

## 代码模板

```csharp
using UnityEngine;

public class LifecycleTemplate : MonoBehaviour
{
    void Awake()
    {
        // 自身初始化
    }

    void OnEnable()
    {
        // 注册事件
    }

    void Start()
    {
        // 获取外部引用
    }

    void FixedUpdate()
    {
        // 物理计算
    }

    void Update()
    {
        // 游戏逻辑
    }

    void LateUpdate()
    {
        // 摄像机跟随
    }

    void OnDisable()
    {
        // 注销事件
    }

    void OnDestroy()
    {
        // 清理资源
    }
}
```

## 参考资源

- [Unity 官方文档: MonoBehaviour](https://docs.unity3d.com/ScriptReference/MonoBehaviour.html)
- [Unity 官方文档: Execution Order](https://docs.unity3d.com/Manual/ExecutionOrder.html)
