# 第09章：Unity 进阶

> **目标**：掌握 Unity 游戏开发的进阶技术——UI 系统、动画状态机、音频管理、场景切换、ScriptableObject 数据驱动设计。
>
> **实战项目**：为第10章的平台跳跃游戏搭建完整的 UI 系统（血条、主菜单）、角色动画状态机、音效管理器和场景管理框架。
>
> **前置知识**：[第08章 Unity 2D 开发](../08-unity-2d/)——掌握 Sprite、Rigidbody2D、Collider2D、Animator 基础、输入系统。

---

## TL;DR

> - **Canvas** 是所有 UI 元素的根容器；三种模式：Screen Space - Overlay / Camera / World Space
> - **TextMeshPro (TMP)** 替代旧版 Text，支持更好的文字渲染和富文本
> - **Button / Slider / Image** 是最常用的 UI 控件；通过 `onClick.AddListener` 绑定事件
> - **Anchor** 决定 UI 元素在不同分辨率下的对齐方式；善用锚点实现响应式布局
> - **Animator 状态机**管多个动画的切换；**Parameters**（Bool/Float/Trigger）驱动过渡条件
> - **Blend Tree** 在多个动画之间平滑混合（如根据速度混合 Idle ↔ Run）
> - **AudioSource + AudioClip** 播放音效；**AudioMixer** 分组控制音量
> - **SceneManager.LoadScene** 切换场景；**DontDestroyOnLoad** 实现跨场景持久化
> - **ScriptableObject** 创建数据资产——道具配置、角色属性、关卡设计数据
> - **Prefab Variant** 继承基础 Prefab 并覆盖部分属性，避免重复

---

## 目录

1. [UI 系统基础](#1-ui-系统基础)
2. [UI 控件详解](#2-ui-控件详解)
3. [响应式 UI 布局](#3-响应式-ui-布局)
4. [动画状态机进阶](#4-动画状态机进阶)
5. [Blend Tree 混合动画](#5-blend-tree-混合动画)
6. [音频系统](#6-音频系统)
7. [场景管理](#7-场景管理)
8. [ScriptableObject 数据驱动](#8-scriptableobject-数据驱动)
9. [Prefab 变体与嵌套](#9-prefab-变体与嵌套)
10. [实战：游戏 UI + 数据系统](#10-实战游戏-ui--数据系统)
11. [常见错误](#11-常见错误)
12. [练习题](#12-练习题)
13. [知识检查清单](#13-知识检查清单)

---

## 1. UI 系统基础

### Canvas — UI 的根

所有 UI 元素必须是 **Canvas** 的子物体。Canvas 是 UI 的渲染根容器。

```
创建 Canvas：Hierarchy > UI > Canvas
```

Canvas 有三种渲染模式：

| 模式 | 说明 | 适用场景 |
|------|------|----------|
| **Screen Space - Overlay** | UI 覆盖在屏幕上，不受相机影响 | HUD、主菜单、血条 |
| **Screen Space - Camera** | UI 渲染在指定相机前，受相机参数影响 | 需要透视效果的 UI |
| **World Space** | UI 作为 3D/2D 世界中的物体 | NPC 头顶血条、世界中的交互面板 |

```
// Screen Space - Overlay 最常用
// Canvas 会自动创建 EventSystem 物体（处理输入事件）
```

### Canvas Scaler — 适配不同分辨率

**Canvas Scaler** 控制 UI 在不同分辨率下的缩放行为：

```
选中 Canvas > Inspector > Canvas Scaler > UI Scale Mode
```

| 模式 | 说明 | 推荐场景 |
|------|------|----------|
| **Constant Pixel Size** | 固定像素大小，不缩放 | 像素风格游戏 |
| **Scale With Screen Size** | 根据屏幕尺寸缩放 | **最常用**，响应式 UI |
| **Constant Physical Size** | 根据物理尺寸（英寸）缩放 | 需要物理精确的场景 |

```
// 推荐设置：Scale With Screen Size
// Reference Resolution: 1920 x 1080（你的设计分辨率）
// Screen Match Mode: Match Width Or Height
// Match: 0.5（宽高各占一半权重）
```

### EventSystem — UI 事件核心

创建 Canvas 时会自动创建 **EventSystem** 物体。它负责：
- 处理鼠标/触摸输入
- 将事件分发给 UI 控件（Button 点击、Slider 拖动等）
- 管理 UI 选中状态

> **警告**：场景中只能有一个 EventSystem。删除它会导致所有 UI 交互失效。

### Canvas Group — 批量控制

**Canvas Group** 可以一次性控制一组 UI 的透明度、交互性、射线遮挡：

```
选中一组 UI > Add Component > Canvas Group
```

| 属性 | 说明 |
|------|------|
| **Alpha** | 整体透明度（0~1） |
| **Interactable** | 是否可交互 |
| **Blocks Raycasts** | 是否阻挡射线（点击） |
| **Ignore Parent Groups** | 是否忽略父级 Canvas Group |

```csharp
// 淡入淡出 UI 面板
CanvasGroup panel = GetComponent<CanvasGroup>();
// 淡出
panel.alpha = Mathf.Lerp(panel.alpha, 0f, Time.deltaTime * fadeSpeed);
panel.interactable = false;
panel.blocksRaycasts = false;
```

---

## 2. UI 控件详解

### TextMeshPro (TMP) — 文字显示

Unity 推荐使用 **TextMeshPro** 替代旧版 Text，支持更好的渲染质量和富文本。

```
创建：Hierarchy > UI > Text - TextMeshPro
```

首次使用 TMP 时，Unity 会提示导入 TMP Essential Resources，点击 Import。

| 属性 | 说明 |
|------|------|
| **Text** | 显示的文字内容 |
| **Font Asset** | 字体资源 |
| **Font Size** | 字号 |
| **Color** | 文字颜色 |
| **Alignment** | 对齐方式（左/中/右/上/下） |
| **Overflow** | 溢出处理（截断、自动缩小、省略号） |
| **Rich Text** | 启用富文本标签 |

```csharp
// 通过脚本设置文字
using TMPro;

TextMeshProUGUI scoreText = GetComponent<TextMeshProUGUI>();
scoreText.text = $"分数: {score}";

// 富文本示例
scoreText.text = "<b>粗体</b> <i>斜体</i> <color=red>红色</color> <size=150%>大字</size>";
```

### Button — 按钮

```
创建：Hierarchy > UI > Button - TextMeshPro
```

Button 结构：
```
Button (Image + Button 组件)
  └── Text (TMP) — 按钮文字
```

| 属性 | 说明 |
|------|------|
| **Interactable** | 是否可交互 |
| **Transition** | 状态过渡方式（Color Tint / Sprite Swap / Animation） |
| **Navigation** | 键盘/手柄导航 |
| **OnClick()** | 点击事件列表 |

```csharp
// 方式 1：Inspector 中拖拽绑定（不推荐，不灵活）
// Button > OnClick() > + > 拖入目标物体 > 选择方法

// 方式 2：代码绑定（推荐）
Button startButton = GetComponent<Button>();
startButton.onClick.AddListener(OnStartGame);

private void OnStartGame()
{
    SceneManager.LoadScene("GameScene");
}
```

**Transition 类型**：

| 类型 | 说明 | 适用场景 |
|------|------|----------|
| **Color Tint** | 不同状态显示不同颜色 | 简单按钮 |
| **Sprite Swap** | 不同状态显示不同精灵 | 需要自定义外观的按钮 |
| **Animation** | 不同状态播放不同动画 | 复杂动画按钮 |

### Slider — 滑动条

```
创建：Hierarchy > UI > Slider
```

Slider 结构：
```
Slider
  ├── Background (Image)
  ├── Fill Area
  │   └── Fill (Image) — 已填充部分
  └── Handle Slide Area
      └── Handle (Image) — 拖动手柄
```

```csharp
// 读取/设置 Slider 值
Slider volumeSlider = GetComponent<Slider>();
volumeSlider.value = 0.8f;  // 设置值
float current = volumeSlider.value;  // 读取值

// 监听值变化
volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

private void OnVolumeChanged(float value)
{
    AudioListener.volume = value;
}
```

### Image — 图片显示

```
创建：Hierarchy > UI > Image
```

```csharp
// 通过脚本更换图片
Image icon = GetComponent<Image>();
icon.sprite = newSprite;
icon.color = Color.red;  // 颜色叠加
icon.fillAmount = 0.7f;  // 填充模式下的填充比例（血条常用）
```

**Image Type 属性**：

| 类型 | 说明 | 适用场景 |
|------|------|----------|
| **Simple** | 简单拉伸 | 普通图片 |
| **Sliced** | 九宫格拉伸（边缘不变形） | 按钮背景、面板 |
| **Tiled** | 平铺 | 背景纹理 |
| **Filled** | 填充（圆形/水平/垂直） | **血条**、技能冷却 |

```csharp
// 血条效果：用 Image Type = Filled
Image healthFill = GetComponent<Image>();
healthFill.type = Image.Type.Filled;
healthFill.fillMethod = Image.FillMethod.Horizontal;
healthFill.fillAmount = currentHealth / maxHealth; // 0~1
```

---

## 3. 响应式 UI 布局

### Anchor 锚点

**Anchor** 决定 UI 元素相对于父容器的定位方式。每个 UI 元素都有四个锚点（左下、右下、左上、右上）。

```
选中 UI 元素 > RectTransform > 点击方块图标（Anchor Presets）
```

| 锚点预设 | 效果 |
|----------|------|
| **Stretch - Stretch** | 拉伸填满父容器 |
| **Top / Bottom / Left / Right** | 固定在父容器的某个边缘 |
| **Center** | 居中 |
| **Top Left / Top Right** | 固定在角落 |

```
// 通过代码设置锚点
RectTransform rt = GetComponent<RectTransform>();

// 设置锚点到左上角
rt.anchorMin = new Vector2(0, 1);  // 左上
rt.anchorMax = new Vector2(0, 1);  // 左上
rt.pivot = new Vector2(0, 1);      // 轴心在左上

// 拉伸模式（填满父容器）
rt.anchorMin = Vector2.zero;  // 左下
rt.anchorMax = Vector2.one;   // 右上
rt.offsetMin = Vector2.zero;  // 左下偏移
rt.offsetMax = Vector2.zero;  // 右上偏移
```

### Layout Group — 自动布局

**Layout Group** 自动排列子物体：

| 组件 | 说明 |
|------|------|
| **Horizontal Layout Group** | 水平排列 |
| **Vertical Layout Group** | 垂直排列 |
| **Grid Layout Group** | 网格排列 |

```csharp
// 背包网格布局示例
// 在 InventoryPanel 上添加 Grid Layout Group
// Cell Size: 80 x 80
// Spacing: 5 x 5
// Constraint: Fixed Column Count = 5
```

### Content Size Fitter — 自适应大小

让 UI 元素根据内容自动调整大小：

```
Add Component > Content Size Fitter
```

| 属性 | 说明 |
|------|------|
| **Horizontal Fit** | Unconstrained / Preferred Size |
| **Vertical Fit** | Unconstrained / Preferred Size |

常用于：聊天消息框、动态文字、背包物品格。

### Scroll View — 滚动视图

```
创建：Hierarchy > UI > Scroll View
```

Scroll View 结构：
```
Scroll View
  ├── Viewport（可视区域）
  │   └── Content（内容容器，可滚动）
  ├── Scrollbar Horizontal（水平滚动条）
  └── Scrollbar Vertical（垂直滚动条）
```

```csharp
// 动态添加内容到滚动视图
ScrollRect scroll = GetComponent<ScrollRect>();
Transform content = scroll.content;

// 实例化子物体并添加到 Content 下
for (int i = 0; i < itemCount; i++)
{
    GameObject item = Instantiate(itemPrefab, content);
    item.GetComponentInChildren<TextMeshProUGUI>().text = $"物品 {i}";
}

// 自动滚动到底部
Canvas.ForceUpdateCanvases();
scroll.verticalNormalizedPosition = 0f;
```

---

## 4. 动画状态机进阶

### Animator Controller 回顾

在第08章我们初步使用了 Animator。本章深入状态机的高级用法。

**Animator Controller 核心概念**：

| 概念 | 说明 |
|------|------|
| **State** | 动画状态（如 Idle、Run、Jump） |
| **Transition** | 状态之间的过渡（带条件） |
| **Parameter** | 控制过渡的变量（Bool、Float、Int、Trigger） |
| **Layer** | 动画层（如身体 + 手臂分别控制） |
| **Blend Tree** | 在多个动画间平滑混合 |
| **State Machine Behaviour** | 在状态上附加脚本逻辑 |

### 创建 Animator Controller

```
1. Project 窗口 > 右键 > Create > Animator Controller
2. 命名（如 "PlayerAnimator"）
3. 拖到角色 GameObject 的 Animator 组件
4. 双击打开 Animator 窗口
```

### Parameters 参数

在 Animator 窗口左侧 Parameters 面板添加参数：

| 类型 | 说明 | 用途 |
|------|------|------|
| **Bool** | true/false | 是否在地面、是否持有武器 |
| **Float** | 浮点数 | 移动速度、方向 |
| **Int** | 整数 | 武器类型、状态编号 |
| **Trigger** | 一次性触发 | 攻击、受伤、死亡 |

```csharp
// 通过代码设置参数
Animator anim = GetComponent<Animator>();

anim.SetBool("IsGrounded", true);
anim.SetFloat("Speed", 5.0f);
anim.SetInteger("WeaponType", 2);
anim.SetTrigger("Attack");
```

### Transition 条件设置

```
右键状态 > Make Transition > 连接到目标状态
选中过渡箭头 > Inspector > Conditions > 添加条件
```

| 属性 | 说明 | 推荐值 |
|------|------|--------|
| **Has Exit Time** | 是否等待动画播放完再过渡 | 通常取消勾选 |
| **Exit Time** | 过渡开始的时间点（0~1） | 0.75（默认） |
| **Fixed Duration** | 固定过渡时间 | 勾选 |
| **Transition Duration** | 过渡时长（秒） | 0.1~0.2 |
| **Conditions** | 触发条件列表 | 根据需要设置 |

> **最佳实践**：大部分过渡的 Has Exit Time 应该取消勾选，用条件控制过渡时机。

### State Machine Behaviour

在状态上附加 C# 脚本，在状态进入/退出/持续时执行逻辑：

```
选中 Animator 中的状态 > Add Behaviour > 创建脚本
```

```csharp
using UnityEngine;

public class AttackStateBehaviour : StateMachineBehaviour
{
    // 状态进入时调用
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("进入攻击状态");
        // 禁用移动输入
    }

    // 每帧调用（状态持续期间）
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // 攻击判定逻辑
    }

    // 状态退出时调用
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("退出攻击状态");
        // 恢复移动输入
    }
}
```

### Animation Layer 动画层

用于同时播放多个动画（如：下半身跑步 + 上半身射击）：

```
Animator 窗口 > Layers 面板 > + 创建新层
```

| 属性 | 说明 |
|------|------|
| **Weight** | 层权重（0~1） |
| **Blending** | Override（覆盖）/ Additive（叠加） |
| **Mask** | Avatar Mask（控制影响哪些骨骼） |

```
// 创建 Avatar Mask
1. 右键 > Create > Avatar Mask
2. 在 Humanoid 中取消/勾选身体部位
3. 将 Mask 拖到 Layer 的 Mask 属性
```

```csharp
// 通过代码控制层权重
Animator anim = GetComponent<Animator>();
anim.SetLayerWeight(1, 1.0f); // 设置第2层权重为1
```

---

## 5. Blend Tree 混合动画

**Blend Tree** 根据参数值在多个动画之间平滑混合。

### 创建 Blend Tree

```
Animator 窗口 > 右键 > Create State > From New Blend Tree
双击 Blend Tree 进入编辑
```

### 1D Blend Tree

根据一个参数混合：

```
Blend Tree 设置：
- Parameter: Speed (Float)
- 添加 Motion: Idle (Speed = 0), Walk (Speed = 0.5), Run (Speed = 1)
```

```
Speed: 0          0.5          1
       Idle   →   Walk   →   Run
```

### 2D Blend Tree

根据两个参数混合（如水平和垂直输入）：

```
Blend Tree 设置：
- Blend Type: 2D Simple Directional
- Parameter X: MoveX
- Parameter Y: MoveY
- 添加 Motion：
  - Idle (0, 0)
  - Run Right (1, 0)
  - Run Left (-1, 0)
  - Run Forward (0, 1)
  - Run Backward (0, -1)
```

```csharp
// 通过代码设置 Blend Tree 参数
Animator anim = GetComponent<Animator>();
float moveX = Input.GetAxisRaw("Horizontal");
float moveY = Input.GetAxisRaw("Vertical");

anim.SetFloat("MoveX", moveX);
anim.SetFloat("MoveY", moveY);
```

### Directional Blend Tree

适用于 8 方向移动动画：

```
Blend Type: 2D Freeform Directional 或 2D Freeform Cartesian
添加 8 个方向的动画 + Idle
```

---

## 6. 音频系统

### AudioSource 与 AudioClip

**AudioClip** 是音频资源文件（.wav, .mp3, .ogg）。
**AudioSource** 是播放音频的组件。

```
添加 AudioSource：选中 GameObject > Add Component > Audio Source
```

| 属性 | 说明 | 推荐值 |
|------|------|--------|
| **AudioClip** | 播放的音频片段 | 拖入音频文件 |
| **Output** | 输出到哪个 Mixer | Master / SFX / Music |
| **Play On Awake** | 自动播放 | BGM: ✅, SFX: ❌ |
| **Loop** | 循环播放 | BGM: ✅, SFX: ❌ |
| **Volume** | 音量 (0~1) | 1 |
| **Pitch** | 音调 (1 = 正常) | 1 |
| **Spatial Blend** | 2D/3D 混合 | 2D 游戏: 0 (2D) |
| **Priority** | 优先级 (0=最高, 256=最低) | 128 |

### 2D vs 3D 音频

| 属性 | 2D 音频 | 3D 音频 |
|------|---------|---------|
| **Spatial Blend** | 0 | 1 |
| **效果** | 始终全音量 | 根据距离衰减 |
| **适用** | BGM、UI 音效 | 环境音、脚步声 |

```csharp
// 通过代码播放音效
AudioSource audioSource = GetComponent<AudioSource>();

// 播放
audioSource.Play();

// 延迟播放
audioSource.PlayDelayed(0.5f);

// 在指定位置播放一次性音效（不需要 AudioSource 组件）
AudioClip clip = Resources.Load<AudioClip>("Sounds/Explosion");
AudioSource.PlayClipAtPoint(clip, transform.position);

// 停止
audioSource.Stop();

// 暂停/恢复
audioSource.Pause();
audioSource.UnPause();
```

### AudioMixer 混音器

**AudioMixer** 用于分组控制音量、添加音频效果。

```
创建：Project 窗口 > 右键 > Create > Audio Mixer
```

```
Audio Mixer 结构：
Master（主音量）
  ├── BGM（背景音乐）
  ├── SFX（音效）
  └── Voice（语音）
```

```
使用步骤：
1. 创建 Audio Mixer（如 "MainMixer"）
2. 在 Mixer 中创建 Group：BGM, SFX, Voice
3. 将 Master 设为父级
4. 将 AudioSource 的 Output 设置为对应的 Group
5. 在代码中控制 Group 音量
```

```csharp
// 通过代码控制 Mixer 音量
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    public void SetMasterVolume(float volume)
    {
        // volume 范围：0.0001 ~ 1（线性）
        // 转换为分贝：20 * log10(volume)
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
    }

    public void SetBGMVolume(float volume)
    {
        audioMixer.SetFloat("BGMVolume", Mathf.Log10(volume) * 20);
    }

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(volume) * 20);
    }
}
```

> **注意**：Mixer 的 Volume 属性单位是分贝（dB），需要将线性值 (0~1) 转换。

### 音频管理最佳实践

```csharp
/// <summary>
/// 全局音频管理器（单例，跨场景持久化）
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("音频片段")]
    [SerializeField] private AudioClip buttonClick;
    [SerializeField] private AudioClip playerHurt;
    [SerializeField] private AudioClip coinPickup;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        sfxSource.PlayOneShot(clip, volumeScale);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;
        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    // 快捷方法
    public void PlayButtonClick() => PlaySFX(buttonClick);
    public void PlayPlayerHurt() => PlaySFX(playerHurt);
    public void PlayCoinPickup() => PlaySFX(coinPickup);
}
```

---

## 7. 场景管理

### 场景基础

Unity 的场景（Scene）是游戏的逻辑单元：主菜单是一个场景，游戏关卡是另一个场景。

```
创建场景：File > New Scene > 保存到 Assets/Scenes/
```

**Build Settings**（构建设置）：必须将场景添加到 Build Settings 才能在运行时加载。

```
File > Build Settings > 将场景拖入 "Scenes In Build" 列表
```

### SceneManager.LoadScene

```csharp
using UnityEngine.SceneManagement;

// 通过场景名称加载
SceneManager.LoadScene("GameScene");

// 通过索引加载（Build Settings 中的顺序）
SceneManager.LoadScene(0);

// 同步加载（会阻塞，场景大时会卡顿）
SceneManager.LoadScene("GameScene");

// 异步加载（推荐，可配合进度条）
AsyncOperation async = SceneManager.LoadSceneAsync("GameScene");
```

### 异步加载与进度条

```csharp
IEnumerator LoadSceneAsync(string sceneName)
{
    AsyncOperation async = SceneManager.LoadSceneAsync(sceneName);
    async.allowSceneActivation = false; // 加载完不自动切换

    while (!async.isDone)
    {
        // progress 最大到 0.9（allowSceneActivation = false 时）
        float progress = Mathf.Clamp01(async.progress / 0.9f);
        progressBar.value = progress;
        progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";

        // 加载完成，等待用户确认或延迟
        if (async.progress >= 0.9f)
        {
            async.allowSceneActivation = true; // 允许切换
        }

        yield return null;
    }
}
```

### DontDestroyOnLoad — 跨场景持久化

默认情况下，切换场景会销毁所有物体。使用 `DontDestroyOnLoad` 保留特定物体：

```csharp
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // 防止重复
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // 切换场景时保留
    }
}
```

> **适用对象**：GameManager、AudioManager、SceneLoader、玩家存档数据。

### 场景事件

```csharp
// 监听场景加载完成
SceneManager.sceneLoaded += OnSceneLoaded;

private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
{
    Debug.Log($"场景加载完成: {scene.name}");
    // 初始化新场景的逻辑
}

// 监听场景卸载
SceneManager.sceneUnloaded += OnSceneUnloaded;
```

---

## 8. ScriptableObject 数据驱动

### 什么是 ScriptableObject

**ScriptableObject** 是 Unity 的数据容器，用于存储大量共享数据，不需要挂载到 GameObject。

```
对比：
- MonoBehaviour → 挂载到物体，每实例一份
- ScriptableObject → 独立数据资产，全局共享
```

| 用途 | 说明 |
|------|------|
| **游戏配置** | 道具属性、角色属性、关卡参数 |
| **共享数据** | 多个物体引用同一份数据 |
| **编辑器工具** | 自定义 Inspector、编辑器窗口 |
| **事件系统** | ScriptableObject 事件频道 |

### 创建 ScriptableObject

```csharp
// 步骤 1：定义数据类
[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public string description;
    public Sprite icon;
    public int value;
    public float healAmount;
}
```

```
步骤 2：在 Project 窗口创建实例
右键 > Create > Game > Item Data
```

```csharp
// 步骤 3：在脚本中引用
public class Inventory : MonoBehaviour
{
    [SerializeField] private ItemData[] startingItems;

    public void UseItem(ItemData item)
    {
        Debug.Log($"使用 {item.itemName}，恢复 {item.healAmount} 点生命");
    }
}
```

### ScriptableObject 优势

| 优势 | 说明 |
|------|------|
| **数据与逻辑分离** | 修改数据不需要改代码 |
| **共享引用** | 多个 Prefab 引用同一数据，修改一处全局生效 |
| **编辑器友好** | 在 Inspector 中可视化编辑 |
| **版本控制友好** | 数据文件独立，便于团队协作 |
| **内存效率** | 数据资产在内存中只有一份 |

### 常见应用

```csharp
// 角色配置
[CreateAssetMenu(menuName = "Game/Character Config")]
public class CharacterConfig : ScriptableObject
{
    public string characterName;
    public float maxHealth;
    public float moveSpeed;
    public float jumpForce;
    public Sprite avatar;
    public RuntimeAnimatorController animator;
}

// 关卡配置
[CreateAssetMenu(menuName = "Game/Level Config")]
public class LevelConfig : ScriptableObject
{
    public string levelName;
    public int difficulty;
    public float timeLimit;
    public GameObject[] enemyPrefabs;
    public AudioClip bgm;
}
```

---

## 9. Prefab 变体与嵌套

### Prefab 基础回顾

**Prefab** 是可复用的 GameObject 模板。

```
创建 Prefab：将 GameObject 从 Hierarchy 拖入 Project 窗口
使用 Prefab：从 Project 窗口拖入 Hierarchy 或 Scene
```

### Prefab Variant（变体）

**Prefab Variant** 继承基础 Prefab，可以覆盖部分属性，而不影响原始 Prefab。

```
创建变体：
1. 右键基础 Prefab > Create > Prefab Variant
2. 打开变体 Prefab，修改属性
3. 变体的修改会覆盖基础 Prefab 的属性
4. 基础 Prefab 的其他属性仍然继承
```

**示例**：

```
基础 Prefab: Enemy
  - Health: 100
  - Speed: 3
  - Sprite: 普通敌人精灵

Prefab Variant: FastEnemy (继承 Enemy)
  - Speed: 6  ← 覆盖
  - Sprite: 快速敌人精灵  ← 覆盖
  - Health: 100  ← 继承自 Enemy

Prefab Variant: TankEnemy (继承 Enemy)
  - Health: 300  ← 覆盖
  - Speed: 1.5  ← 覆盖
```

> **优势**：修改 Enemy 基础 Prefab 时，所有变体自动更新继承的属性。

### Prefab 嵌套

**Prefab 嵌套**：一个 Prefab 可以包含其他 Prefab 作为子物体。

```
示例：
Player Prefab
  ├── Body (Sprite Renderer)
  ├── Weapon (Weapon Prefab) ← 嵌套的 Prefab
  └── HealthBar (HealthBar Prefab) ← 嵌套的 Prefab
```

```csharp
// 修改嵌套 Prefab 的属性
// 在 Player Prefab 中选中 Weapon 子物体，修改属性
// 这些修改只影响当前 Player 实例
```

### Prefab 工作流最佳实践

| 场景 | 推荐方式 |
|------|----------|
| 需要大量相似物体 | 基础 Prefab + Variant |
| 物体有子组件 | Prefab 嵌套 |
| 需要配置不同数据 | ScriptableObject + Prefab |
| 需要运行时生成 | `Instantiate(prefab)` |

---

## 10. 实战：游戏 UI + 数据系统

### 项目结构

```
Assets/
├── Prefabs/
│   ├── UI/
│   │   ├── HealthBar.prefab
│   │   ├── MainMenu.prefab
│   │   └── PauseMenu.prefab
│   └── Characters/
│       └── Player.prefab
├── ScriptableObjects/
│   ├── Items/
│   │   ├── HealthPotion.asset
│   │   └── Sword.asset
│   └── Characters/
│       └── PlayerConfig.asset
├── Scripts/
│   ├── UI/
│   │   ├── HealthBarUI.cs
│   │   ├── MainMenu.cs
│   │   └── PauseMenu.cs
│   ├── Manager/
│   │   ├── AudioManager.cs
│   │   ├── GameManager.cs
│   │   └── SceneLoader.cs
│   └── Data/
│       └── ItemData.cs
├── Audio/
│   ├── BGM/
│   └── SFX/
├── Animations/
│   └── Player/
└── Scenes/
    ├── MainMenu.unity
    └── GameScene.unity
```

### 实战 1：血条 HUD

创建一个跟随玩家的血条 UI：

```csharp
// HealthBarUI.cs - 完整实现见 examples/
using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private float smoothSpeed = 5f;

    private float targetHealth;
    private float maxHealth = 100f;

    public void SetHealth(float current, float max)
    {
        maxHealth = max;
        targetHealth = current;
        healthSlider.maxValue = max;
    }

    private void Update()
    {
        // 平滑过渡
        healthSlider.value = Mathf.Lerp(
            healthSlider.value, targetHealth, smoothSpeed * Time.deltaTime);

        // 根据血量变色
        float percent = healthSlider.value / maxHealth;
        fillImage.color = percent > 0.5f ? Color.green :
                          percent > 0.25f ? Color.yellow : Color.red;
    }
}
```

**设置步骤**：

```
1. 创建 Canvas（Screen Space - Overlay）
2. Canvas Scaler: Scale With Screen Size, 1920x1080
3. 在 Canvas 下创建 Slider：
   - 删除 Handle Slide Area
   - Background 设为深灰色
   - Fill 设为绿色
4. 创建 Image 作为扣血延迟显示（红色背景）
5. 创建 TextMeshPro 显示数值
6. 挂载 HealthBarUI.cs，拖入引用
```

### 实战 2：主菜单

创建主菜单场景：

```csharp
// MainMenu.cs - 完整实现见 examples/
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private string gameSceneName = "GameScene";

    private void Start()
    {
        startButton.onClick.AddListener(() => SceneManager.LoadScene(gameSceneName));
        quitButton.onClick.AddListener(() => Application.Quit());

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
```

**设置步骤**：

```
1. 创建新场景 "MainMenu"
2. 创建 Canvas + 按钮布局
3. 添加 Title 文字（TextMeshPro）
4. 创建"开始游戏"和"退出"按钮
5. 挂载 MainMenu.cs，绑定按钮
6. 保存场景，添加到 Build Settings
```

### 实战 3：角色动画状态机

创建完整的角色动画状态机：

```
Animator Controller 设置：
1. 创建 Animation Clip:
   - Idle（待机循环）
   - Run（跑步循环）
   - Jump（跳跃上升）
   - Fall（下落循环）
   - Attack（攻击一次）
   - Hurt（受伤一次）
   - Die（死亡一次）

2. 创建 Parameters:
   - Speed: Float
   - IsGrounded: Bool
   - IsJumping: Bool
   - IsFalling: Bool
   - Attack: Trigger
   - Hurt: Trigger
   - Die: Trigger

3. 创建 Transitions:
   - Entry → Idle（默认状态）
   - Idle → Run (Speed > 0.1)
   - Run → Idle (Speed < 0.1)
   - Any State → Jump (IsGrounded = false, IsJumping = true)
   - Any State → Fall (IsGrounded = false, IsFalling = true)
   - Jump → Idle (IsGrounded = true)
   - Fall → Idle (IsGrounded = true)
   - Any State → Attack (Attack trigger)
   - Any State → Hurt (Hurt trigger)
   - Any State → Die (Die trigger)
```

```csharp
// PlayerAnimator.cs - 完整实现见 examples/
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rb;

    private void Update()
    {
        animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsJumping", rb.velocity.y > 0.1f && !isGrounded);
        animator.SetBool("IsFalling", rb.velocity.y < -0.1f && !isGrounded);
    }

    public void TriggerAttack() => animator.SetTrigger("Attack");
    public void TriggerHurt() => animator.SetTrigger("Hurt");
    public void TriggerDie() => animator.SetTrigger("Die");
}
```

### 实战 4：ScriptableObject 道具配置

创建数据驱动的道具系统：

```csharp
// ItemData.cs - 完整实现见 examples/
[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public string description;
    public Sprite icon;
    public ItemType itemType;
    public int value;
    public float healAmount;
    public float attackBonus;
    // ...
}
```

```
创建道具数据：
1. 右键 > Create > Game > Item Data
2. 命名为 "HealthPotion"
3. 设置：
   - Item Name: 生命药水
   - Description: 恢复 50 点生命值
   - Item Type: Consumable
   - Heal Amount: 50
   - Value: 25
4. 同样创建 "Sword", "Shield" 等道具
```

### 实战 5：场景切换

创建场景加载系统：

```csharp
// SceneLoader.cs - 完整实现见 examples/
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider progressBar;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        loadingPanel.SetActive(true);
        AsyncOperation async = SceneManager.LoadSceneAsync(sceneName);
        async.allowSceneActivation = false;

        while (!async.isDone)
        {
            progressBar.value = Mathf.Clamp01(async.progress / 0.9f);
            if (async.progress >= 0.9f)
                async.allowSceneActivation = true;
            yield return null;
        }

        loadingPanel.SetActive(false);
    }
}
```

---

## 11. 常见错误

### ❌ UI 点击无反应

**原因**：场景中没有 EventSystem，或 UI 被其他物体遮挡。

**解决**：
- 确保场景中有 EventSystem 物体
- 检查 Canvas 的 Render Mode 设置
- 检查 UI 的 `Raycast Target` 属性
- 用 `GraphicRaycaster` 调试射线检测

### ❌ 血条在不同分辨率下位置错乱

**原因**：没有正确设置 Anchor。

**解决**：
- 使用 Anchor Presets（如 Top Left）
- 使用 Canvas Scaler 的 `Scale With Screen Size` 模式
- 测试不同分辨率（Game 窗口 > 下拉菜单 > 分辨率）

### ❌ 动画不播放 / 不切换

**原因**：参数名拼写错误，或条件设置不当。

**解决**：
- 检查 Animator Parameters 名称是否与代码中一致
- 检查 Transition 的 Conditions 是否正确
- 取消 `Has Exit Time`（除非需要等待动画播完）
- 用 Animator 窗口的实时预览调试

### ❌ 音效没有声音

**原因**：AudioSource 没有 AudioClip，或音量为 0，或被 Mute。

**解决**：
- 检查 AudioSource 的 AudioClip 属性
- 检查 Volume 是否 > 0
- 检查 AudioMixer 的 Group 是否被 Mute
- 检查 AudioListener 是否存在（通常在相机上）

### ❌ 场景加载失败

**原因**：场景没有添加到 Build Settings。

**解决**：
- `File > Build Settings > Add Open Scenes` 或手动拖入
- 检查场景名称拼写
- 确保场景文件没有损坏

### ❌ DontDestroyOnLoad 物体重复

**原因**：每次加载场景都会创建新实例。

**解决**：
```csharp
private void Awake()
{
    if (Instance != null && Instance != this)
    {
        Destroy(gameObject); // 销毁重复的
        return;
    }
    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```

---

## 12. 练习题

### 练习 1：暂停菜单

**任务**：创建暂停菜单，按 Esc 暂停/恢复游戏。

**提示**：
```csharp
// 暂停
Time.timeScale = 0f;  // 停止游戏时间
pausePanel.SetActive(true);
Cursor.lockState = CursorLockMode.None;
Cursor.visible = true;

// 恢复
Time.timeScale = 1f;
pausePanel.SetActive(false);
Cursor.lockState = CursorLockMode.Locked;
Cursor.visible = false;
```

### 练习 2：分数显示系统

**任务**：创建一个分数 UI，金币收集时分数增加并有动画效果。

**提示**：
- 使用 TextMeshPro 显示分数
- 使用 DOTween 或协程实现数字滚动效果
- 收集金币时触发 `AudioManager.Instance.PlayCoinPickup()`

### 练习 3：技能冷却 UI

**任务**：创建技能图标，点击后进入冷却，显示冷却遮罩。

**提示**：
- 使用 Image (Filled) 作为冷却遮罩
- `fillAmount` 从 1 递减到 0
- 冷却期间按钮不可交互

### 练习 4：对话系统

**任务**：创建简单的 NPC 对话系统。

**提示**：
- 使用 ScriptableObject 存储对话内容
- 创建 DialogManager 控制对话流程
- 用 TextMeshPro 逐字显示文字

### 练习 5：设置菜单

**任务**：创建设置菜单，包含音量控制、全屏切换、分辨率选择。

**提示**：
- 使用 Slider 控制音量
- 使用 Toggle 切换全屏
- 使用 Dropdown 选择分辨率
- 用 `PlayerPrefs` 保存设置

---

## 13. 知识检查清单

完成本章后，你应该能够回答以下问题：

- [ ] Canvas 的三种渲染模式分别是什么？各适用于什么场景？
- [ ] Canvas Scaler 的 `Scale With Screen Size` 模式如何工作？
- [ ] EventSystem 的作用是什么？删除它会怎样？
- [ ] TextMeshPro 相比旧版 Text 有什么优势？
- [ ] Button 的 `onClick.AddListener` 如何使用？
- [ ] Slider 如何用于血条显示？
- [ ] Image 的 `fillAmount` 属性有什么用途？
- [ ] Anchor 锚点如何影响 UI 在不同分辨率下的位置？
- [ ] Layout Group 的三种类型分别是什么？
- [ ] Animator 的四种参数类型（Bool/Float/Int/Trigger）各适用于什么场景？
- [ ] Blend Tree 的作用是什么？1D 和 2D 有什么区别？
- [ ] State Machine Behaviour 的 `OnStateEnter` / `OnStateExit` 何时调用？
- [ ] AudioSource 和 AudioClip 的区别是什么？
- [ ] AudioMixer 如何分组控制音量？
- [ ] `SceneManager.LoadScene` 同步和异步加载的区别是什么？
- [ ] `DontDestroyOnLoad` 的作用是什么？需要注意什么问题？
- [ ] ScriptableObject 和 MonoBehaviour 的区别是什么？
- [ ] Prefab Variant 如何继承和覆盖基础 Prefab 的属性？
- [ ] 如何实现异步场景加载配合进度条？
- [ ] Canvas Group 的四个属性分别控制什么？

---

## 下一步

本章建立了 Unity 进阶开发的基础。下一章将**整合所有知识**——用本章学到的 UI 系统、动画状态机、音频管理、场景切换，加上第08章的 2D 物理和角色控制，完成一个**完整的 2D 平台跳跃游戏**。

---

> **本章代码**：[examples/](examples/) 目录包含完整的示例脚本。
>
> **Unity 版本**：本章内容基于 Unity 2022 LTS / Unity 6，部分 UI 可能因版本略有差异。
