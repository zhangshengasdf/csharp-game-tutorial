using UnityEngine;

/// <summary>
/// 游戏管理器：单例模式，管理分数和游戏状态
/// 
/// 使用方法:
/// 1. 创建空物体，命名为 "GameManager"
/// 2. 挂载此脚本
/// 3. 此脚本会自动持久化到新场景
/// </summary>
public class GameManager : MonoBehaviour
{
    // 单例实例
    public static GameManager Instance { get; private set; }

    [Header("游戏设置")]
    [SerializeField]
    [Tooltip("初始分数")]
    private int startingScore = 0;

    [SerializeField]
    [Tooltip("是否显示 GUI")]
    private bool showGUI = true;

    // 游戏状态
    private int currentScore;
    private int targetsHit;
    private int targetsMissed;
    private int totalTargetsSpawned;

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
            QuitGame();
        }

        // 按 G 切换 GUI 显示
        if (Input.GetKeyDown(KeyCode.G))
        {
            showGUI = !showGUI;
        }
    }

    /// <summary>
    /// 添加分数
    /// </summary>
    public void AddScore(int points)
    {
        currentScore += points;
        targetsHit++;
        Debug.Log($"得分！+{points} | 当前分数: {currentScore}");
    }

    /// <summary>
    /// 扣除分数
    /// </summary>
    public void SubtractScore(int points)
    {
        currentScore -= points;
        if (currentScore < 0)
        {
            currentScore = 0;
        }
        targetsMissed++;
        Debug.Log($"扣分！-{points} | 当前分数: {currentScore}");
    }

    /// <summary>
    /// 重置分数
    /// </summary>
    public void ResetScore()
    {
        currentScore = startingScore;
        targetsHit = 0;
        targetsMissed = 0;
        totalTargetsSpawned = 0;
        Debug.Log("分数已重置！");
    }

    /// <summary>
    /// 记录目标生成
    /// </summary>
    public void OnTargetSpawned()
    {
        totalTargetsSpawned++;
    }

    /// <summary>
    /// 记录目标消失（未命中）
    /// </summary>
    public void OnTargetExpired()
    {
        targetsMissed++;
    }

    /// <summary>
    /// 获取当前分数
    /// </summary>
    public int GetCurrentScore()
    {
        return currentScore;
    }

    /// <summary>
    /// 获取命中数
    /// </summary>
    public int GetTargetsHit()
    {
        return targetsHit;
    }

    /// <summary>
    /// 获取未命中数
    /// </summary>
    public int GetTargetsMissed()
    {
        return targetsMissed;
    }

    /// <summary>
    /// 获取命中率
    /// </summary>
    public float GetAccuracy()
    {
        if (totalTargetsSpawned == 0) return 0f;
        return (float)targetsHit / totalTargetsSpawned * 100f;
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("退出游戏");
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    /// <summary>
    /// 在屏幕上显示分数
    /// </summary>
    void OnGUI()
    {
        if (!showGUI) return;

        // 设置样式
        GUIStyle headerStyle = new GUIStyle();
        headerStyle.fontSize = 28;
        headerStyle.fontStyle = FontStyle.Bold;
        headerStyle.normal.textColor = Color.white;

        GUIStyle normalStyle = new GUIStyle();
        normalStyle.fontSize = 20;
        normalStyle.normal.textColor = Color.white;

        GUIStyle smallStyle = new GUIStyle();
        smallStyle.fontSize = 14;
        smallStyle.normal.textColor = Color.gray;

        // 绘制背景
        GUI.Box(new Rect(10, 10, 250, 180), "");

        // 显示分数
        GUI.Label(new Rect(20, 20, 230, 30), $"分数: {currentScore}", headerStyle);
        
        // 显示统计
        GUI.Label(new Rect(20, 55, 230, 25), $"命中: {targetsHit}", normalStyle);
        GUI.Label(new Rect(20, 80, 230, 25), $"未中: {targetsMissed}", normalStyle);
        
        // 显示命中率
        float accuracy = GetAccuracy();
        GUI.Label(new Rect(20, 110, 230, 25), $"命中率: {accuracy:F1}%", normalStyle);
        
        // 显示操作提示
        GUI.Label(new Rect(20, 145, 230, 20), "R: 重置 | G: 切换显示 | ESC: 退出", smallStyle);
    }
}
