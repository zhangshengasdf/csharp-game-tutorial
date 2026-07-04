# Unity 2D 物理速查

> 快速参考：Unity 2D 物理系统的核心 API、组件和常见模式。

---

## Rigidbody2D

### Body Type 速查

| 类型 | 重力 | 碰撞响应 | 移动方式 | 典型用途 |
|------|------|----------|----------|----------|
| **Dynamic** | ✅ | ✅ 阻挡 | `velocity`, `AddForce` | 玩家、敌人、可动物体 |
| **Kinematic** | ❌ | ✅ 阻挡 | `MovePosition`, `MoveRotation` | 平台、电梯、移动障碍 |
| **Static** | ❌ | ✅ 阻挡 | 不移动 | 地面、墙壁、固定物体 |

### 常用属性

```csharp
Rigidbody2D rb = GetComponent<Rigidbody2D>();

// 速度
rb.velocity = new Vector2(5f, 0f);          // 直接设置速度
rb.velocity = new Vector2(rb.velocity.x, 10f); // 只改 Y（跳跃）
float speedX = rb.velocity.x;               // 读取水平速度
float speedY = rb.velocity.y;               // 读取垂直速度

// 重力
rb.gravityScale = 1f;    // 正常重力
rb.gravityScale = 0f;    // 无重力
rb.gravityScale = 3f;    // 三倍重力（更紧凑的跳跃）

// 质量与阻力
rb.mass = 1f;
rb.drag = 0f;            // 线性阻力（空气阻力）
rb.angularDrag = 0.05f;  // 角度阻力

// 冻结旋转（2D 角色必须勾选）
rb.freezeRotation = true;
// 或在 Inspector 中勾选 Freeze Rotation Z

// 睡眠模式
rb.sleepMode = RigidbodySleepMode2D.StartAwake;
rb.WakeUp();             // 唤醒
rb.Sleep();              // 休眠
```

### 移动方式

```csharp
// ── Dynamic Body ──

// 方式 1：直接设置速度（推荐用于 2D 平台）
rb.velocity = new Vector2(moveInput * speed, rb.velocity.y);

// 方式 2：施加力
rb.AddForce(Vector2.right * 10f);                    // 持续力
rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse); // 瞬间力（跳跃）

// 方式 3：设置位置（不推荐用于 Dynamic，会破坏物理模拟）
rb.position = newPosition;

// ── Kinematic Body ──

// 方式 1：MovePosition（在 FixedUpdate 中调用）
rb.MovePosition(targetPosition);

// 方式 2：MoveRotation
rb.MoveRotation(angle);

// ── 通用 ──

// 世界坐标 ↔ 局部坐标转换
Vector2 localVel = transform.InverseTransformDirection(rb.velocity);
Vector2 worldVel = transform.TransformDirection(localVel);
```

---

## Collider2D

### 类型速查

| 类型 | 形状 | 属性 | 适用场景 |
|------|------|------|----------|
| **BoxCollider2D** | 矩形 | `size`, `offset` | 平台、墙壁、箱子 |
| **CircleCollider2D** | 圆形 | `radius`, `offset` | 球、圆形角色 |
| **CapsuleCollider2D** | 胶囊 | `size`, `direction`, `offset` | 角色（上下圆角） |
| **PolygonCollider2D** | 多边形 | `points[]` | 不规则形状 |
| **EdgeCollider2D** | 线段 | `points[]` | 地形轮廓、单面墙 |

### Is Trigger 对比

| | 碰撞 (Is Trigger = false) | 触发 (Is Trigger = true) |
|---|---|---|
| **物理阻挡** | ✅ | ❌ 穿透 |
| **回调函数** | `OnCollisionEnter2D` | `OnTriggerEnter2D` |
| **参数类型** | `Collision2D` | `Collider2D` |
| **典型用途** | 地面、墙壁 | 收集品、检查点 |

### 回调函数签名

```csharp
// ── 碰撞回调（Is Trigger = false）──
private void OnCollisionEnter2D(Collision2D collision)
{
    // collision.gameObject      — 碰到的物体
    // collision.collider        — 碰到的 Collider2D
    // collision.contacts[]      — 接触点数组
    // collision.contacts[0].point  — 接触点坐标
    // collision.contacts[0].normal — 接触法线
    // collision.relativeVelocity  — 相对速度
}

private void OnCollisionStay2D(Collision2D collision)  { }
private void OnCollisionExit2D(Collision2D collision)  { }

// ── 触发回调（Is Trigger = true）──
private void OnTriggerEnter2D(Collider2D other)
{
    // other           — 进入触发区的 Collider2D
    // other.gameObject — 对应的 GameObject
    // other.CompareTag("Player") — 检查 Tag
}

private void OnTriggerStay2D(Collider2D other)  { }
private void OnTriggerExit2D(Collider2D other)  { }
```

### 物理材质（Physics Material 2D）

```
创建: 右键 > Create > 2D > Physics Material 2D

属性:
  Friction    — 摩擦力 (0~1, 0=光滑)
  Bounciness  — 弹性 (0~1, 0=无弹跳, 1=完美弹跳)

应用: 拖到 Collider2D 的 Material 属性
```

---

## 射线检测（Raycast）

### Physics2D.Raycast

```csharp
// 单次射线
RaycastHit2D hit = Physics2D.Raycast(
    origin,           // 起点 (Vector2)
    direction,        // 方向 (Vector2)
    distance,         // 最大距离 (float)
    layerMask         // 检测层 (LayerMask, 可选)
);

if (hit.collider != null)
{
    // hit.collider    — 击中的 Collider2D
    // hit.point       — 击中点 (Vector2)
    // hit.normal      — 击中法线 (Vector2)
    // hit.distance    — 距离 (float)
    // hit.transform   — 击中物体的 Transform
}
```

### Overlap 检测

```csharp
// 圆形区域检测（地面检测常用）
Collider2D ground = Physics2D.OverlapCircle(
    groundCheck.position,  // 圆心
    groundCheckRadius,     // 半径
    groundLayer            // 层掩码
);
bool isGrounded = ground != null;

// 盒形区域检测
Collider2D hit = Physics2D.OverlapBox(
    center,     // 中心 (Vector2)
    size / 2f,  // 半尺寸 (Vector2)
    angle,      // 旋转角度 (float)
    layerMask   // 层掩码
);

// 所有重叠的 Collider2D
Collider2D[] hits = Physics2D.OverlapCircleAll(
    center, radius, layerMask
);

// 非分配版本（推荐用于频繁检测，避免 GC）
ContactFilter2D filter = new ContactFilter2D();
filter.SetLayerMask(layerMask);
List<Collider2D> results = new List<Collider2D>();
Physics2D.OverlapCircle(center, radius, filter, results);
```

### 常用检测模式

```csharp
// ── 地面检测（最常用）──
bool IsGrounded(Transform groundCheck, float radius, LayerMask groundLayer)
{
    return Physics2D.OverlapCircle(groundCheck.position, radius, groundLayer);
}

// ── 墙壁检测 ──
bool IsTouchingWall(Transform wallCheck, float distance, Vector2 direction, LayerMask wallLayer)
{
    return Physics2D.Raycast(wallCheck.position, direction, distance, wallLayer);
}

// ── 视线检测 ──
bool CanSeePlayer(Vector2 eyePosition, Vector2 playerPosition, LayerMask obstacleLayer)
{
    RaycastHit2D hit = Physics2D.Raycast(eyePosition, playerPosition - eyePosition,
        Vector2.Distance(eyePosition, playerPosition), obstacleLayer);
    return hit.collider == null; // 没有障碍物阻挡 = 能看到
}

// ── 射击检测 ──
RaycastHit2D Shoot(Vector2 origin, Vector2 direction, float range, LayerMask hitLayer)
{
    return Physics2D.Raycast(origin, direction, range, hitLayer);
}
```

---

## Layer 与碰撞矩阵

### Layer 设置

```
Edit > Project Settings > Tags and Layers

常见 Layer:
  Default     — 默认
  Player      — 玩家
  Enemy       — 敌人
  Ground      — 地面
  Platform    — 平台
  Collectible — 收集品
  Projectile  — 子弹/投射物
  Ignore Ray  — 忽略射线
```

### 碰撞矩阵

```
Edit > Project Settings > Physics 2D > Layer Collision Matrix

取消勾选 = 不碰撞

常见配置:
  Player ↔ Enemy:     ✅ (检测敌人碰撞)
  Player ↔ Collectible: ✅ (检测拾取)
  Enemy ↔ Enemy:      ❌ (敌人之间不碰撞)
  Projectile ↔ Projectile: ❌ (子弹之间不碰撞)
```

### LayerMask 代码使用

```csharp
// Inspector 中设置
[SerializeField] private LayerMask groundLayer;

// 代码中创建
LayerMask mask = LayerMask.GetMask("Ground", "Platform");
LayerMask mask = 1 << LayerMask.NameToLayer("Ground");

// 使用
Physics2D.Raycast(origin, direction, distance, mask);
Physics2D.OverlapCircle(center, radius, mask);
```

---

## 常用物理模式

### 2D 平台角色移动

```csharp
// 水平移动
float moveInput = Input.GetAxisRaw("Horizontal");
rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

// 跳跃
if (Input.GetButtonDown("Jump") && isGrounded)
{
    rb.velocity = new Vector2(rb.velocity.x, jumpForce);
}

// 可变跳跃高度
if (Input.GetButtonUp("Jump") && rb.velocity.y > 0)
{
    rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
}

// 下落加速
if (rb.velocity.y < 0)
{
    rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
}
```

### 简单 AI 巡逻

```csharp
// 在两点之间巡逻
private Vector2 pointA;
private Vector2 pointB;
private Vector2 target;

private void FixedUpdate()
{
    rb.MovePosition(Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime));

    if (Vector2.Distance(rb.position, target) < 0.1f)
    {
        target = target == pointA ? pointB : pointA;
        sr.flipX = target.x < rb.position.x;
    }
}
```

### 抛射物

```csharp
// 发射子弹
Rigidbody2D bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
bullet.velocity = firePoint.right * bulletSpeed;

// 或使用 AddForce
bullet.AddForce(firePoint.right * bulletSpeed, ForceMode2D.Impulse);
```

### 弹跳球

```csharp
// 设置物理材质
// Bounciness = 1, Friction = 0

// 或代码控制弹跳
private void OnCollisionEnter2D(Collision2D collision)
{
    Vector2 reflected = Vector2.Reflect(rb.velocity.normalized, collision.contacts[0].normal);
    rb.velocity = reflected * speed;
}
```

---

## 性能优化

### 物理设置

```
Edit > Project Settings > Physics 2D

- Default Contact Offset: 0.01 (默认即可)
- Velocity Iterations: 8 (默认, 增加可提高精度)
- Position Iterations: 3 (默认)
- Auto Sync Transforms: 关闭 (手动同步)
- Reuse Collision Callbacks: 开启 (减少 GC)
- Queries Hit Triggers: 按需 (射线检测是否命中触发器)
```

### 优化建议

| 问题 | 解决方案 |
|------|----------|
| 频繁 OverlapCircle | 使用 `Physics2D.OverlapCircleNonAlloc` 或 `ContactFilter2D` |
| 太多碰撞体 | 使用 Composite Collider 2D 合并静态碰撞体 |
| 高速物体穿透 | Rigidbody2D 使用 `Continuous` 碰撞检测 |
| 角色卡墙 | 使用 `CapsuleCollider2D` 而非 `BoxCollider2D` |
| GC 分配 | 避免在 Update 中创建新 `Vector2`/`ContactFilter2D` |

---

## 调试技巧

### Gizmos 可视化

```csharp
private void OnDrawGizmosSelected()
{
    // 地面检测
    Gizmos.color = Color.green;
    Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

    // 射线
    Gizmos.color = Color.red;
    Gizmos.DrawLine(origin, origin + direction * distance);

    // 盒形区域
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireCube(center, size);
}
```

### Debug.DrawRay

```csharp
// 在 Scene 视图中绘制射线（仅编辑器有效）
Debug.DrawRay(origin, direction * distance, Color.red, duration);
```

### 物理调试视图

```
Scene 视图 > 左上角 Gizmos 下拉 > Physics 2D > 勾选以下:
  - Show Collision Shapes
  - Show Broadphase Cells
  - Show Contacts
  - Show AABB
```

---

## 常见陷阱

| 陷阱 | 说明 | 解决 |
|------|------|------|
| 两个 Static 碰撞体不触发事件 | 至少一方需要 Rigidbody2D | 给一方添加 Rigidbody2D (Kinematic) |
| 角色穿墙 | 速度过快，碰撞检测失败 | 使用 `Continuous` 碰撞检测 |
| 地面检测不准 | OverlapCircle 半径太小 | 增大半径，用 Gizmos 确认 |
| 角色旋转 | Rigidbody2D 默认允许旋转 | 勾选 `Freeze Rotation Z` |
| 精灵穿透地面 | Collider2D 大小不对 | 调整 Size/Offset 与精灵对齐 |
| 物理帧与渲染帧不同步 | FixedUpdate 和 Update 的区别 | 物理操作放 FixedUpdate，输入检测放 Update |
