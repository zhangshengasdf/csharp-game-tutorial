namespace GameCharacters;

/// <summary>
/// NPC 角色
/// 实现 IInteractable 接口，支持对话交互
/// NPC 不参与战斗（HP 设为 999，ATK 为 0）
/// </summary>
public class NPC : Character, IInteractable
{
    // ── NPC 特有属性 ──────────────────────────────────────
    public string Dialog { get; set; }
    public string Role { get; set; }
    public string InteractionPrompt => $"按 E 与 {Name}（{Role}）对话";

    // ── 构造函数 ──────────────────────────────────────────
    public NPC(string name, string dialog, string role = "村民")
        : base(name, health: 999, attack: 0)
    {
        Dialog = dialog;
        Role = role;
    }

    // ── 交互 ─────────────────────────────────────────────
    public void Interact(Character other)
    {
        Console.WriteLine($"  💬 {Name}（{Role}）对 {other.Name} 说：");
        Console.WriteLine($"     「{Dialog}」");
    }

    // ── NPC 不会攻击 ─────────────────────────────────────
    public override void AttackTarget(IDamageable target)
    {
        Console.WriteLine($"  {Name} 是和平的 {Role}，不会攻击！");
    }

    // ── NPC 不会真正死亡 ──────────────────────────────────
    public override void TakeDamage(int amount)
    {
        Console.WriteLine($"  {Name}：哎呀！你打我干什么？");
    }

    public override void Die()
    {
        Console.WriteLine($"  {Name}：我只是个 {Role} 啊...");
    }

    // ── 工厂方法 ──────────────────────────────────────────
    public static NPC CreateHealer() =>
        new("治愈师莉莉", "让我来为你恢复体力吧！", role: "治愈师");

    public static NPC CreateMerchant() =>
        new("商人杰克", "欢迎！看看我的好货吧，冒险者。", role: "商人");

    public static NPC CreateElder() =>
        new("村长", "勇者啊，前方的洞穴里有恶龙作祟，请拯救我们的村庄！", role: "村长");
}
