// ============================================================
// 第04章示例：async/await 异步资源加载演示
// ============================================================
// 运行：dotnet run
// ============================================================

using System.Diagnostics;

Console.WriteLine("═══════════════════════════════════════════");
Console.WriteLine("  第04章：async/await 异步资源加载");
Console.WriteLine("═══════════════════════════════════════════\n");

// ─── 1. 基础 async/await ───────────────────────────
await DemoBasicAsync();

// ─── 2. 并行加载多个资源 ──────────────────────────
await DemoParallelLoading();

// ─── 3. 取消加载 ──────────────────────────────────
await DemoCancellation();

// ─── 4. 进度报告 ──────────────────────────────────
await DemoProgressReport();

// ─── 5. 模拟游戏场景加载 ──────────────────────────
await DemoGameSceneLoading();

Console.WriteLine("\n[完成] 所有异步演示结束。");

// ================================================================
//  演示方法
// ================================================================

static async Task DemoBasicAsync()
{
    Console.WriteLine("─── 1. 基础 async/await ───\n");

    Console.WriteLine("  开始加载纹理...");
    var sw = Stopwatch.StartNew();

    string texture = await LoadTextureAsync("hero_sprite.png");

    sw.Stop();
    Console.WriteLine($"  ✅ 加载完成: {texture} (耗时 {sw.ElapsedMilliseconds} ms)");
    Console.WriteLine();
}

static async Task DemoParallelLoading()
{
    Console.WriteLine("─── 2. 并行加载多个资源 ───\n");

    var sw = Stopwatch.StartNew();

    // 同时启动 3 个加载任务
    Task<string> textureTask = LoadTextureAsync("terrain.png");
    Task<string> audioTask   = LoadAudioAsync("bgm_forest.ogg");
    Task<string> modelTask   = LoadModelAsync("dragon.glb");

    // 等待所有完成
    string[] results = await Task.WhenAll(textureTask, audioTask, modelTask);

    sw.Stop();
    Console.WriteLine($"  全部加载完成 (耗时 {sw.ElapsedMilliseconds} ms):");
    foreach (var result in results)
        Console.WriteLine($"    • {result}");

    Console.WriteLine();
}

static async Task DemoCancellation()
{
    Console.WriteLine("─── 3. 取消加载（CancellationToken）───\n");

    using var cts = new CancellationTokenSource();

    // 模拟：500ms 后取消
    cts.CancelAfter(TimeSpan.FromMilliseconds(500));

    try
    {
        Console.WriteLine("  开始加载大型资源（会在 500ms 后取消）...");
        await LoadWithCancellationAsync("huge_level.dat", cts.Token);
        Console.WriteLine("  ✅ 加载完成");
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("  ⚠️ 加载已取消（用户取消或超时）");
    }

    Console.WriteLine();
}

static async Task DemoProgressReport()
{
    Console.WriteLine("─── 4. 进度报告（IProgress<T>）───\n");

    var progress = new Progress<LoadProgress>(p =>
    {
        int barWidth = 30;
        int filled = (int)(p.Percent / 100.0 * barWidth);
        string bar = new('█', filled) + new('░', barWidth - filled);
        Console.Write($"\r  [{bar}] {p.Percent,3}% {p.AssetName}");
    });

    Console.WriteLine("  加载游戏资源:");
    await LoadWithProgressAsync(progress);
    Console.WriteLine("\n  ✅ 全部加载完成");

    Console.WriteLine();
}

static async Task DemoGameSceneLoading()
{
    Console.WriteLine("─── 5. 模拟游戏场景加载 ───\n");

    var scene = new GameSceneLoader();

    Console.WriteLine("  正在加载「黑暗森林」场景...\n");

    await scene.LoadSceneAsync("DarkForest", new Progress<string>(msg =>
    {
        Console.WriteLine($"  📦 {msg}");
    }));

    Console.WriteLine($"\n  ✅ 场景加载完成！共 {scene.LoadedAssetCount} 个资源");
    Console.WriteLine($"  耗时: {scene.LastLoadTimeMs} ms");

    Console.WriteLine();
}

// ================================================================
//  模拟加载方法
// ================================================================

/// <summary>
/// 模拟异步加载纹理（带延迟）
/// </summary>
static async Task<string> LoadTextureAsync(string filename)
{
    Console.WriteLine($"  🖼️  开始加载纹理: {filename}");
    await Task.Delay(300); // 模拟 I/O
    return $"纹理[{filename}] (1024x1024, RGBA)";
}

/// <summary>
/// 模拟异步加载音频
/// </summary>
static async Task<string> LoadAudioAsync(string filename)
{
    Console.WriteLine($"  🎵 开始加载音频: {filename}");
    await Task.Delay(500); // 模拟 I/O
    return $"音频[{filename}] (44.1kHz, 128kbps)";
}

/// <summary>
/// 模拟异步加载 3D 模型
/// </summary>
static async Task<string> LoadModelAsync(string filename)
{
    Console.WriteLine($"  🐉 开始加载模型: {filename}");
    await Task.Delay(800); // 模拟 I/O
    return $"模型[{filename}] (15000 顶点, PBR 材质)";
}

/// <summary>
/// 可取消的异步加载
/// </summary>
static async Task LoadWithCancellationAsync(string filename, CancellationToken token)
{
    for (int i = 0; i < 10; i++)
    {
        token.ThrowIfCancellationRequested();
        await Task.Delay(200, token); // 每 200ms 报告一次
        Console.WriteLine($"  ... 已加载 {(i + 1) * 10}%");
    }
}

// ─── 进度报告相关类型 ──────────────────────────────

record LoadProgress(string AssetName, int Percent);

/// <summary>
/// 带进度的异步加载
/// </summary>
static async Task LoadWithProgressAsync(IProgress<LoadProgress> progress)
{
    var assets = new[]
    {
        ("terrain_mesh",  200),
        ("texture_pack",  400),
        ("shader_bundle", 150),
        ("audio_bank",    300),
        ("ui_atlas",      100),
    };

    int total = assets.Sum(a => a.Item2);
    int loaded = 0;

    foreach (var (name, size) in assets)
    {
        int steps = size / 50;
        for (int i = 0; i < steps; i++)
        {
            await Task.Delay(30);
            loaded += 50;
            int percent = Math.Min(100, loaded * 100 / total);
            progress.Report(new LoadProgress(name, percent));
        }
    }
    progress.Report(new LoadProgress("完成", 100));
}

// ================================================================
//  游戏场景加载器（综合示例）
// ================================================================

/// <summary>
/// 游戏场景加载器 — 组合 async/await、Task.WhenAll、进度报告
/// </summary>
public class GameSceneLoader
{
    public int LoadedAssetCount { get; private set; }
    public long LastLoadTimeMs { get; private set; }

    public async Task LoadSceneAsync(string sceneName, IProgress<string> progress)
    {
        var sw = Stopwatch.StartNew();

        // 阶段 1：加载场景配置
        progress.Report("读取场景配置...");
        await Task.Delay(100);

        // 阶段 2：并行加载基础资源
        progress.Report("并行加载基础资源...");
        await Task.WhenAll(
            LoadAssetAsync("地形网格",    200, progress),
            LoadAssetAsync("光照贴图",    150, progress),
            LoadAssetAsync("天空盒",      100, progress)
        );

        // 阶段 3：并行加载实体资源
        progress.Report("并行加载实体资源...");
        await Task.WhenAll(
            LoadAssetAsync("怪物模型",    300, progress),
            LoadAssetAsync("道具贴图",    200, progress),
            LoadAssetAsync("特效粒子",    250, progress),
            LoadAssetAsync("背景音乐",    400, progress)
        );

        // 阶段 4：初始化场景图
        progress.Report("初始化场景图...");
        await Task.Delay(100);

        sw.Stop();
        LastLoadTimeMs = sw.ElapsedMilliseconds;
        LoadedAssetCount = 10; // 3 + 7
    }

    private async Task LoadAssetAsync(string name, int delayMs, IProgress<string> progress)
    {
        await Task.Delay(delayMs);
        progress.Report($"  ✓ {name} 加载完成");
    }
}
