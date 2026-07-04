using UnityEngine;

/// <summary>
/// 靶子生成器：点击鼠标或按空格生成目标
/// 
/// 使用方法:
/// 1. 创建空物体，命名为 "TargetSpawner"
/// 2. 挂载此脚本
/// 3. 在 Inspector 中设置 Target Prefab
/// 4. 设置 Spawn Layer Mask 为地面层级
/// </summary>
public class TargetSpawner : MonoBehaviour
{
    [Header("生成设置")]
    [SerializeField]
    [Tooltip("目标预制体")]
    private GameObject targetPrefab;

    [SerializeField]
    [Tooltip("生成时的高度偏移")]
    private float spawnHeight = 0.5f;

    [Header("生成范围")]
    [SerializeField]
    [Tooltip("X 轴生成范围")]
    private Vector2 spawnRangeX = new Vector2(-5f, 5f);

    [SerializeField]
    [Tooltip("Z 轴生成范围")]
    private Vector2 spawnRangeZ = new Vector2(-5f, 5f);

    [Header("生成限制")]
    [SerializeField]
    [Tooltip("最大目标数量")]
    private int maxTargets = 10;

    [SerializeField]
    [Tooltip("生成冷却时间（秒）")]
    private float spawnCooldown = 0.5f;

    [Header("射线检测")]
    [SerializeField]
    [Tooltip("射线检测的层级")]
    private LayerMask spawnLayerMask;

    [SerializeField]
    [Tooltip("射线检测距离")]
    private float raycastDistance = 100f;

    [Header("生成模式")]
    [SerializeField]
    [Tooltip("是否启用鼠标点击生成")]
    private bool enableMouseClick = true;

    [SerializeField]
    [Tooltip("是否启用空格键随机生成")]
    private bool enableSpaceRandom = true;

    // 私有变量
    private float lastSpawnTime;
    private Camera mainCamera;

    void Awake()
    {
        // 获取主摄像机引用
        mainCamera = Camera.main;
    }

    void Update()
    {
        // 鼠标点击生成
        if (enableMouseClick && Input.GetMouseButtonDown(0))
        {
            TrySpawnAtClick();
        }

        // 空格键随机生成
        if (enableSpaceRandom && Input.GetKeyDown(KeyCode.Space))
        {
            SpawnRandom();
        }
    }

    /// <summary>
    /// 在鼠标点击位置生成目标
    /// </summary>
    void TrySpawnAtClick()
    {
        // 冷却检查
        if (Time.time - lastSpawnTime < spawnCooldown)
        {
            return;
        }

        // 数量限制检查
        if (GetCurrentTargetCount() >= maxTargets)
        {
            Debug.Log("目标数量已达上限！");
            return;
        }

        // 从摄像机发射射线
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, raycastDistance, spawnLayerMask))
        {
            // 在点击位置生成目标
            Vector3 spawnPosition = hit.point + Vector3.up * spawnHeight;
            SpawnTarget(spawnPosition);
            lastSpawnTime = Time.time;
        }
    }

    /// <summary>
    /// 在随机位置生成目标
    /// </summary>
    public void SpawnRandom()
    {
        // 数量限制检查
        if (GetCurrentTargetCount() >= maxTargets)
        {
            Debug.Log("目标数量已达上限！");
            return;
        }

        // 随机位置
        float x = Random.Range(spawnRangeX.x, spawnRangeX.y);
        float z = Random.Range(spawnRangeZ.x, spawnRangeZ.y);
        Vector3 spawnPosition = new Vector3(x, spawnHeight, z);

        SpawnTarget(spawnPosition);
    }

    /// <summary>
    /// 在指定位置生成目标
    /// </summary>
    public void SpawnTarget(Vector3 position)
    {
        if (targetPrefab == null)
        {
            Debug.LogError("Target Prefab 未设置！");
            return;
        }

        // 实例化目标
        GameObject target = Instantiate(
            targetPrefab,
            position,
            Quaternion.identity
        );

        // 设置随机颜色（可选）
        Target targetScript = target.GetComponent<Target>();
        if (targetScript != null)
        {
            // 随机颜色
            Color randomColor = new Color(
                Random.Range(0f, 1f),
                Random.Range(0f, 1f),
                Random.Range(0f, 1f)
            );
            targetScript.SetColor(randomColor);
        }

        Debug.Log($"生成目标: {position}");
    }

    /// <summary>
    /// 获取当前目标数量
    /// </summary>
    int GetCurrentTargetCount()
    {
        return GameObject.FindGameObjectsWithTag("Target").Length;
    }

    /// <summary>
    /// 在 Scene 视图中绘制生成范围
    /// </summary>
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        
        // 绘制生成范围
        Vector3 center = new Vector3(
            (spawnRangeX.x + spawnRangeX.y) / 2f,
            spawnHeight,
            (spawnRangeZ.x + spawnRangeZ.y) / 2f
        );
        
        Vector3 size = new Vector3(
            spawnRangeX.y - spawnRangeX.x,
            0.1f,
            spawnRangeZ.y - spawnRangeZ.x
        );
        
        Gizmos.DrawWireCube(center, size);
    }
}
