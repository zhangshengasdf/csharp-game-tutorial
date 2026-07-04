// ============================================================
// LevelManager.cs — 多关卡管理器
// 双引擎通用思路：Unity 版 + Godot 版注释
// ============================================================
// 功能：关卡加载、进度追踪、解锁机制、星级评价
// 整合知识：第04章 继承/接口、第05章 集合/JSON、第09/12章 场景管理
// ============================================================

using System;
using System.Collections.Generic;

// ═══════════════════════════════════════════
//  关卡数据结构
// ═══════════════════════════════════════════

/// <summary>
/// 单个关卡的持久化数据（用于存档）
/// </summary>
[Serializable]
public class LevelSaveData
{
    public int levelIndex;
    public bool unlocked;
    public int bestStars;       // 0-3
    public int bestScore;
    public int bestCoinsCollected;
}

/// <summary>
/// 单个关卡的配置数据（游戏设计时定义）
/// </summary>
[Serializable]
public class LevelConfig
{
    public int index;
    public string sceneName;    // Unity 场景名 或 Godot 场景路径
    public string displayName;  // 显示名称（"翡翠森林"）
    public int totalCoins;      // 关卡总金币数
    public string description;  // 关卡描述
}

/// <summary>
/// 完整存档数据
/// </summary>
[Serializable]
public class SaveData
{
    public List<LevelSaveData> levels = new List<LevelSaveData>();
    public int totalScore;
    public int currentLevelIndex;
    public float bgmVolume = 0.8f;
    public float sfxVolume = 0.8f;
    public bool isFullscreen = true;
}

// ═══════════════════════════════════════════
//  LevelManager — 关卡管理核心
// ═══════════════════════════════════════════

/// <summary>
/// 关卡管理器：负责关卡加载、进度追踪、星级计算
///
/// Unity 用法：挂载到 GameManager 对象上，作为 MonoBehaviour
/// Godot 用法：注册为 Autoload，继承 Node
///
/// 第04章知识应用：
/// - 使用 List&lt;T&gt; 管理关卡列表（第05章集合）
/// - 使用 JSON 序列化存档（第05章文件 I/O）
/// - 使用事件解耦 UI（第09/12章事件系统）
/// </summary>
public class LevelManager
{
    // ═══ 事件（通知 UI）═══
    // 第09章（Unity 事件）/ 第12章（Godot Signal）
    public event Action<int> OnLevelUnlocked;
    public event Action<int, int> OnLevelCompleted;  // levelIndex, stars
    public event Action<int> OnLevelLoaded;

    // ═══ 数据 ═══
    private List<LevelConfig> _configs = new List<LevelConfig>();
    private List<LevelSaveData> _saveData = new List<LevelSaveData>();
    private int _currentLevelIndex = -1;

    // ═══ 初始化 ═══

    /// <summary>
    /// 初始化关卡配置（在游戏启动时调用）
    /// </summary>
    public void Initialize()
    {
        // 定义所有关卡（第05章：List 初始化）
        _configs = new List<LevelConfig>
        {
            new LevelConfig
            {
                index = 0,
                sceneName = "Level01",         // Unity: "Level01" / Godot: "res://Scenes/Level01.tscn"
                displayName = "翡翠森林",
                totalCoins = 8,
                description = "学会基本操作的教学关"
            },
            new LevelConfig
            {
                index = 1,
                sceneName = "Level02",
                displayName = "水晶洞穴",
                totalCoins = 12,
                description = "精确跳跃 + 移动平台"
            },
            new LevelConfig
            {
                index = 2,
                sceneName = "Level03",
                displayName = "暗影城堡",
                totalCoins = 15,
                description = "Boss 战最终关"
            }
        };

        // 加载存档（如果有的话）
        LoadSaveData();
    }

    // ═══ 关卡加载 ═══

    /// <summary>
    /// 加载指定关卡
    /// </summary>
    public void LoadLevel(int index)
    {
        if (index < 0 || index >= _configs.Count)
        {
            LogError($"关卡索引越界: {index}");
            return;
        }

        if (!IsLevelUnlocked(index))
        {
            LogError($"关卡 {index} 尚未解锁");
            return;
        }

        _currentLevelIndex = index;
        var config = _configs[index];

        // ── Unity 版 ──
        // UnityEngine.SceneManagement.SceneManager.LoadScene(config.sceneName);

        // ── Godot 版 ──
        // Godot.SceneTree tree = ...;  // 获取 SceneTree
        // tree.ChangeSceneToFile(config.sceneName);

        Log($"加载关卡: {config.displayName} ({config.sceneName})");
        OnLevelLoaded?.Invoke(index);
    }

    /// <summary>
    /// 加载下一关
    /// </summary>
    public void LoadNextLevel()
    {
        int nextIndex = _currentLevelIndex + 1;
        if (nextIndex < _configs.Count)
        {
            LoadLevel(nextIndex);
        }
        else
        {
            Log("所有关卡已通关！显示胜利界面");
            // TODO: 显示全通关界面
        }
    }

    // ═══ 关卡完成 ═══

    /// <summary>
    /// 通关当前关卡
    /// </summary>
    /// <param name="coinsCollected">收集的金币数</param>
    /// <param name="score">本关得分</param>
    /// <param name="deaths">死亡次数</param>
    public void CompleteLevel(int coinsCollected, int score, int deaths)
    {
        if (_currentLevelIndex < 0 || _currentLevelIndex >= _configs.Count)
            return;

        var config = _configs[_currentLevelIndex];
        var save = GetOrCreateLevelSave(_currentLevelIndex);

        // 计算星级（第02章：条件判断）
        int stars = CalculateStars(coinsCollected, config.totalCoins, deaths);

        // 更新最高记录（第02章：比较运算）
        if (stars > save.bestStars) save.bestStars = stars;
        if (score > save.bestScore) save.bestScore = score;
        if (coinsCollected > save.bestCoinsCollected)
            save.bestCoinsCollected = coinsCollected;

        // 解锁下一关
        int nextIndex = _currentLevelIndex + 1;
        if (nextIndex < _configs.Count)
        {
            var nextSave = GetOrCreateLevelSave(nextIndex);
            if (!nextSave.unlocked)
            {
                nextSave.unlocked = true;
                Log($"解锁关卡: {_configs[nextIndex].displayName}");
                OnLevelUnlocked?.Invoke(nextIndex);
            }
        }

        // 保存存档
        SaveToFile();

        Log($"关卡完成: {config.displayName} | 星级: {stars}/3 | 分数: {score}");
        OnLevelCompleted?.Invoke(_currentLevelIndex, stars);
    }

    /// <summary>
    /// 计算星级评价
    /// </summary>
    /// <param name="coinsCollected">收集金币数</param>
    /// <param name="totalCoins">关卡总金币数</param>
    /// <param name="deaths">死亡次数</param>
    /// <returns>0-3 星</returns>
    private int CalculateStars(int coinsCollected, int totalCoins, int deaths)
    {
        // ⭐ 通关（到达终点即可）
        int stars = 1;

        // ⭐⭐ 收集 ≥ 80% 金币
        float coinRatio = totalCoins > 0 ? (float)coinsCollected / totalCoins : 1f;
        if (coinRatio >= 0.8f) stars = 2;

        // ⭐⭐⭐ 100% 金币 + 无死亡
        if (coinRatio >= 1.0f && deaths == 0) stars = 3;

        return stars;
    }

    // ═══ 查询方法 ═══

    /// <summary>关卡是否解锁</summary>
    public bool IsLevelUnlocked(int index)
    {
        var save = _saveData.Find(l => l.levelIndex == index);
        return save != null && save.unlocked;
    }

    /// <summary>获取关卡最高星级</summary>
    public int GetBestStars(int index)
    {
        var save = _saveData.Find(l => l.levelIndex == index);
        return save?.bestStars ?? 0;
    }

    /// <summary>获取关卡最高分</summary>
    public int GetBestScore(int index)
    {
        var save = _saveData.Find(l => l.levelIndex == index);
        return save?.bestScore ?? 0;
    }

    /// <summary>获取关卡配置</summary>
    public LevelConfig GetLevelConfig(int index)
    {
        if (index >= 0 && index < _configs.Count)
            return _configs[index];
        return null;
    }

    /// <summary>获取总关卡数</summary>
    public int TotalLevels => _configs.Count;

    /// <summary>当前关卡索引</summary>
    public int CurrentLevelIndex => _currentLevelIndex;

    /// <summary>总星级</summary>
    public int TotalStars
    {
        get
        {
            int total = 0;
            foreach (var save in _saveData)
                total += save.bestStars;
            return total;
        }
    }

    /// <summary>是否全通关</summary>
    public bool IsAllCompleted
    {
        get
        {
            foreach (var save in _saveData)
                if (save.bestStars == 0) return false;
            return true;
        }
    }

    // ═══ 存档系统（第05章：JSON + 文件 I/O）═══

    /// <summary>
    /// 获取或创建关卡存档数据
    /// </summary>
    private LevelSaveData GetOrCreateLevelSave(int index)
    {
        var save = _saveData.Find(l => l.levelIndex == index);
        if (save == null)
        {
            save = new LevelSaveData
            {
                levelIndex = index,
                unlocked = (index == 0),  // 第 1 关默认解锁
                bestStars = 0,
                bestScore = 0,
                bestCoinsCollected = 0
            };
            _saveData.Add(save);
        }
        return save;
    }

    /// <summary>
    /// 加载存档数据
    /// </summary>
    private void LoadSaveData()
    {
        // ── Unity 版 ──
        // string path = UnityEngine.Application.persistentDataPath + "/save.json";
        // if (System.IO.File.Exists(path))
        // {
        //     string json = System.IO.File.ReadAllText(path);
        //     var data = UnityEngine.JsonUtility.FromJson<SaveData>(json);
        //     _saveData = data.levels ?? new List<LevelSaveData>();
        // }

        // ── Godot 版 ──
        // string path = Godot.OS.GetUserDataDir() + "/save.json";
        // if (Godot.FileAccess.FileExists(path))
        // {
        //     using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
        //     string json = file.GetAsText();
        //     var data = System.Text.Json.JsonSerializer.Deserialize<SaveData>(json);
        //     _saveData = data.levels ?? new List<LevelSaveData>();
        // }

        // 通用：确保所有关卡都有存档条目
        for (int i = 0; i < _configs.Count; i++)
        {
            GetOrCreateLevelSave(i);
        }

        Log($"加载存档: {_saveData.Count} 个关卡数据");
    }

    /// <summary>
    /// 保存存档到文件
    /// </summary>
    private void SaveToFile()
    {
        var data = new SaveData
        {
            levels = _saveData,
            currentLevelIndex = _currentLevelIndex
        };

        // ── Unity 版 ──
        // string json = UnityEngine.JsonUtility.ToJson(data, true);
        // string path = UnityEngine.Application.persistentDataPath + "/save.json";
        // System.IO.File.WriteAllText(path, json);

        // ── Godot 版 ──
        // string json = System.Text.Json.JsonSerializer.Serialize(data,
        //     new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        // string path = Godot.OS.GetUserDataDir() + "/save.json";
        // using var file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Write);
        // file.StoreString(json);

        Log("存档已保存");
    }

    /// <summary>
    /// 加载存档数据到游戏状态
    /// </summary>
    public void LoadFromSaveData(SaveData data)
    {
        if (data?.levels == null) return;
        _saveData = data.levels;
        _currentLevelIndex = data.currentLevelIndex;
    }

    /// <summary>
    /// 获取完整存档数据（用于 GameManager 保存）
    /// </summary>
    public SaveData GetSaveData()
    {
        return new SaveData
        {
            levels = _saveData,
            currentLevelIndex = _currentLevelIndex
        };
    }

    // ═══ 重置 ═══

    /// <summary>重置所有进度（新游戏）</summary>
    public void ResetProgress()
    {
        _saveData.Clear();
        for (int i = 0; i < _configs.Count; i++)
        {
            GetOrCreateLevelSave(i);
        }
        SaveToFile();
        Log("进度已重置");
    }

    // ═══ 日志 ═══

    private void Log(string message)
    {
        // Unity: UnityEngine.Debug.Log(message);
        // Godot: GD.Print(message);
        Console.WriteLine($"[LevelManager] {message}");
    }

    private void LogError(string message)
    {
        // Unity: UnityEngine.Debug.LogError(message);
        // Godot: GD.PrintErr(message);
        Console.WriteLine($"[LevelManager] ERROR: {message}");
    }
}

// ═══════════════════════════════════════════
//  使用示例
// ═══════════════════════════════════════════
//
//  // 初始化
//  var levelManager = new LevelManager();
//  levelManager.Initialize();
//
//  // 加载关卡
//  levelManager.LoadLevel(0);  // 翡翠森林
//
//  // 通关
//  levelManager.CompleteLevel(coinsCollected: 7, score: 1200, deaths: 2);
//  // → 计算星级: 2 星（7/8 = 87.5% ≥ 80%，但有死亡）
//  // → 解锁下一关
//
//  // 查询
//  bool unlocked = levelManager.IsLevelUnlocked(1);  // true
//  int stars = levelManager.GetBestStars(0);          // 2
//  int total = levelManager.TotalStars;               // 2
//
//  // 新游戏
//  levelManager.ResetProgress();
