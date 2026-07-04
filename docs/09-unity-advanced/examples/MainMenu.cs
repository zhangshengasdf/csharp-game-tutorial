using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 主菜单控制器
/// 功能：开始游戏、继续游戏、设置、退出
///
/// 使用方法：
/// 1. 创建新场景 "MainMenu"
/// 2. 创建 Canvas（Screen Space - Overlay）
/// 3. 添加按钮：开始游戏、设置、退出
/// 4. 挂载此脚本到 Canvas 或空 GameObject
/// 5. 在 Inspector 中拖入按钮引用
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Header("按钮引用")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("面板引用")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("设置 UI")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private TextMeshProUGUI volumeText;
    [SerializeField] private Toggle fullscreenToggle;

    [Header("场景名称")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("过渡动画")]
    [SerializeField] private Animator transitionAnimator;
    [SerializeField] private float transitionDuration = 1f;

    private void Start()
    {
        // 绑定按钮事件
        if (startButton != null)
            startButton.onClick.AddListener(OnStartGame);

        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueGame);

        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnOpenSettings);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitGame);

        // 初始化设置 UI
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = Screen.fullScreen;
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
        }

        // 检查是否有存档，决定是否显示"继续"按钮
        if (continueButton != null)
        {
            bool hasSave = PlayerPrefs.HasKey("HasSave");
            continueButton.interactable = hasSave;
        }

        // 显示主面板，隐藏设置面板
        ShowMainPanel();

        // 确保鼠标可见
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // === 按钮回调 ===

    /// <summary>
    /// 开始新游戏
    /// </summary>
    public void OnStartGame()
    {
        // 清除存档标记（如果需要重新开始）
        PlayerPrefs.DeleteKey("HasSave");
        PlayerPrefs.Save();

        LoadGameScene();
    }

    /// <summary>
    /// 继续游戏
    /// </summary>
    public void OnContinueGame()
    {
        // 这里可以加载存档数据
        // SaveSystem.LoadGame();
        LoadGameScene();
    }

    /// <summary>
    /// 打开设置面板
    /// </summary>
    public void OnOpenSettings()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    /// <summary>
    /// 返回主面板
    /// </summary>
    public void OnBackToMain()
    {
        ShowMainPanel();
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void OnQuitGame()
    {
#if UNITY_EDITOR
        // 在编辑器中停止播放
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // 在构建版本中退出
        Application.Quit();
#endif
    }

    // === 设置回调 ===

    private void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        if (volumeText != null)
        {
            volumeText.text = $"{Mathf.RoundToInt(value * 100)}%";
        }
        // 保存音量设置
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    private void OnFullscreenChanged(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }

    // === 私有方法 ===

    private void ShowMainPanel()
    {
        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private void LoadGameScene()
    {
        if (transitionAnimator != null)
        {
            // 播放过渡动画后加载场景
            StartCoroutine(LoadSceneWithTransition());
        }
        else
        {
            // 直接加载场景
            SceneManager.LoadScene(gameSceneName);
        }
    }

    private System.Collections.IEnumerator LoadSceneWithTransition()
    {
        // 播放淡出动画
        transitionAnimator.SetTrigger("FadeOut");

        // 等待动画播放
        yield return new WaitForSeconds(transitionDuration);

        // 异步加载场景
        AsyncOperation async = SceneManager.LoadSceneAsync(gameSceneName);
        while (!async.isDone)
        {
            yield return null;
        }
    }
}
