using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

/// <summary>
/// 场景加载管理器
/// 功能：异步加载场景、加载进度条、场景过渡动画、跨场景持久化
///
/// 使用方法：
/// 1. 创建一个空 GameObject，命名为 "SceneLoader"
/// 2. 挂载此脚本
/// 3. 创建 DontDestroyOnLoad 的 Canvas 用于加载界面
/// 4. 通过 SceneLoader.Instance.LoadScene("场景名") 加载场景
///
/// 场景添加到 Build Settings：
/// File > Build Settings > 将场景拖入 Scenes In Build 列表
/// </summary>
public class SceneLoader : MonoBehaviour
{
    // 单例模式（跨场景持久化）
    public static SceneLoader Instance { get; private set; }

    [Header("加载界面 UI")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private Image fadeImage; // 淡入淡出覆盖层

    [Header("加载设置")]
    [SerializeField] private float minimumLoadTime = 1f; // 最短显示时间
    [SerializeField] private float fadeDuration = 0.5f;   // 淡入淡出时间

    [Header("加载提示")]
    [SerializeField] private string[] loadingTips = new string[]
    {
        "按住 Shift 可以加速移动",
        "收集金币可以解锁新角色",
        "小心陷阱！",
        "在空中按跳跃键可以二段跳",
        "Boss 有攻击间隙，抓住机会！"
    };

    // 状态
    private bool isLoading;
    private AsyncOperation currentAsyncOp;

    private void Awake()
    {
        // 单例模式
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 隐藏加载界面
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }

    // === 公共方法 ===

    /// <summary>
    /// 加载场景（带加载界面）
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (isLoading)
        {
            Debug.LogWarning("正在加载中，请稍候...");
            return;
        }

        StartCoroutine(LoadSceneAsync(sceneName));
    }

    /// <summary>
    /// 加载场景（通过索引）
    /// </summary>
    public void LoadScene(int sceneIndex)
    {
        if (isLoading) return;

        string sceneName = SceneUtility.GetScenePathByBuildIndex(sceneIndex);
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    /// <summary>
    /// 重新加载当前场景
    /// </summary>
    public void ReloadCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        LoadScene(currentScene);
    }

    /// <summary>
    /// 加载下一个场景（按 Build Settings 顺序）
    /// </summary>
    public void LoadNextScene()
    {
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            LoadScene(nextIndex);
        }
        else
        {
            Debug.LogWarning("已经是最后一个场景");
        }
    }

    /// <summary>
    /// 淡入淡出加载（无加载界面）
    /// </summary>
    public void LoadSceneWithFade(string sceneName)
    {
        if (isLoading) return;
        StartCoroutine(FadeAndLoad(sceneName));
    }

    /// <summary>
    /// 检查场景是否存在于 Build Settings
    /// </summary>
    public bool IsSceneInBuild(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (name == sceneName) return true;
        }
        return false;
    }

    // === 协程 ===

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        isLoading = true;

        // 显示加载界面
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
        }

        // 显示随机提示
        if (tipText != null && loadingTips.Length > 0)
        {
            tipText.text = loadingTips[Random.Range(0, loadingTips.Length)];
        }

        // 重置进度条
        if (progressBar != null) progressBar.value = 0f;
        if (progressText != null) progressText.text = "0%";

        // 开始异步加载
        currentAsyncOp = SceneManager.LoadSceneAsync(sceneName);
        currentAsyncOp.allowSceneActivation = false;

        float startTime = Time.time;

        // 等待加载完成（allowSceneActivation = false 时，progress 最大到 0.9）
        while (!currentAsyncOp.isDone)
        {
            float progress = Mathf.Clamp01(currentAsyncOp.progress / 0.9f);

            // 更新 UI
            if (progressBar != null) progressBar.value = progress;
            if (progressText != null) progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";

            // 检查是否加载完成且满足最短时间
            if (currentAsyncOp.progress >= 0.9f)
            {
                float elapsed = Time.time - startTime;
                if (elapsed >= minimumLoadTime)
                {
                    // 允许场景激活
                    currentAsyncOp.allowSceneActivation = true;
                }
            }

            yield return null;
        }

        // 隐藏加载界面
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }

        isLoading = false;
        currentAsyncOp = null;
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        isLoading = true;

        // 淡出（屏幕变黑）
        if (fadeImage != null)
        {
            yield return StartCoroutine(Fade(0f, 1f));
        }

        // 加载场景
        AsyncOperation async = SceneManager.LoadSceneAsync(sceneName);
        while (!async.isDone)
        {
            yield return null;
        }

        // 淡入（屏幕恢复）
        if (fadeImage != null)
        {
            yield return StartCoroutine(Fade(1f, 0f));
        }

        isLoading = false;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeImage == null) yield break;

        float elapsed = 0f;
        Color color = fadeImage.color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            color.a = alpha;
            fadeImage.color = color;
            yield return null;
        }

        color.a = to;
        fadeImage.color = color;
    }

    // === 场景事件回调 ===

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"场景加载完成: {scene.name}");

        // 每次场景加载后可以执行全局初始化
        // 例如：恢复时间缩放（如果暂停过）
        Time.timeScale = 1f;
    }
}
