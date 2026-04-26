using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ProjectSix.Combat;

namespace ProjectSix.Core
{

/// <summary>
/// In-game HUD built entirely via ProtoUI (no prefabs).
///
/// Layout (1920×1080):
///   TOP-CENTER   — 3-second timer bar
///   TOP-LEFT     — debug overlay (floor / enemies / chain / weapon / drop / FPS / cheat hints)
///   BOTTOM-LEFT  — soul chain combo panel
///   BOTTOM-RIGHT — kill progress / boss phase
///   CENTER       — boss incoming alert (blinks, hidden by default)
/// </summary>
public class IngameUI : BaseUI
{
    [Header("Auto-bind (falls back to FindObjectOfType)")]
    [SerializeField] private PlayerCombo  m_PlayerCombo;
    [SerializeField] private PlayerAttack m_PlayerAttack;
    [SerializeField] private EnemySpawner m_EnemySpawner;
    [SerializeField] private ItemDropper  m_ItemDropper;

    // ── HUD refs ───────────────────────────────────────────────────────────────
    private Image            m_TimerFill;
    private TextMeshProUGUI  m_TimerText;
    private TextMeshProUGUI  m_ComboText;
    private TextMeshProUGUI  m_WeaponText;
    private TextMeshProUGUI  m_KillText;
    private GameObject       m_BossAlertRoot;
    private TextMeshProUGUI  m_BossAlertText;

    // ── Debug overlay refs ─────────────────────────────────────────────────────
    private TextMeshProUGUI  m_DebugInfoText;
    private TextMeshProUGUI  m_CheatHintText;

    private const float k_ComboDuration  = 3f;
    private float       m_BossAlertBlink;
    private float       m_FpsSample;
    private int         m_FpsDisplay;
    private int         m_FpsFrames;

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    private bool m_Initialized;

    public override void Init()
    {
        if (m_Initialized) return;
        m_Initialized = true;
        FindAndBind();
        BuildHUD();
    }

    private void Awake()
    {
        if (m_PlayerCombo == null) FindAndBind();
    }

    // Fallback: if placed directly in scene (not via EnsureHUD), Start() triggers Init.
    private void Start()
    {
        if (!m_Initialized) Init();
    }

    public void FindAndBind()
    {
        if (m_PlayerCombo  == null) m_PlayerCombo  = FindObjectOfType<PlayerCombo>();
        if (m_PlayerAttack == null) m_PlayerAttack = FindObjectOfType<PlayerAttack>();
        if (m_EnemySpawner == null) m_EnemySpawner = FindObjectOfType<EnemySpawner>();
        if (m_ItemDropper  == null) m_ItemDropper  = FindObjectOfType<ItemDropper>();
    }

    // ── HUD Construction ───────────────────────────────────────────────────────

    private void BuildHUD()
    {
        var canvas = ProtoUI.CreateCanvas("IngameHUD", sortOrder: 10);
        var root   = canvas.transform;

        BuildTimerBar(root);
        BuildComboPanel(root);
        BuildKillPanel(root);
        BuildBossAlert(root);
        BuildDebugOverlay(root);
    }

    // ── Timer Bar (top-center) ─────────────────────────────────────────────────

    private void BuildTimerBar(Transform root)
    {
        ProtoUI.CreatePanel(root, "TimerBG", new Color(0.06f, 0.06f, 0.09f, 0.9f))
               .SetRect(0.25f, 0.93f, 0.75f, 0.99f);

        m_TimerFill = ProtoUI.CreateFillBar(root, "TimerFill",
            anchorMin:    new Vector2(0.25f, 0.93f),
            anchorMax:    new Vector2(0.75f, 0.99f),
            anchoredPos:  Vector2.zero,
            sizeDelta:    Vector2.zero,
            bgColor:      Color.clear,
            fillColor:    ProtoUI.Crimson);

        m_TimerText = ProtoUI.CreateText(root, "TimerLabel", "—",
            fontSize: 20, color: Color.white,
            anchorMin: new Vector2(0.5f, 0.93f), anchorMax: new Vector2(0.5f, 0.99f),
            anchoredPos: Vector2.zero, sizeDelta: new Vector2(200, 0));
    }

    // ── Combo Panel (bottom-left) ──────────────────────────────────────────────

    private void BuildComboPanel(Transform root)
    {
        ProtoUI.CreatePanel(root, "ComboBG", new Color(0.06f, 0.06f, 0.09f, 0.85f))
               .SetRect(0, 0, 0.22f, 0.18f);

        m_ComboText = ProtoUI.CreateText(root, "ComboLabel", "NO WEAPON",
            fontSize: 26, color: ProtoUI.Gold,
            anchorMin: new Vector2(0.01f, 0.01f), anchorMax: new Vector2(0.21f, 0.11f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero);

        m_WeaponText = ProtoUI.CreateText(root, "WeaponLabel", "—",
            fontSize: 18, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.01f, 0.10f), anchorMax: new Vector2(0.21f, 0.175f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero);
    }

    // ── Kill Panel (bottom-right) ──────────────────────────────────────────────

    private void BuildKillPanel(Transform root)
    {
        ProtoUI.CreatePanel(root, "KillBG", new Color(0.06f, 0.06f, 0.09f, 0.85f))
               .SetRect(0.78f, 0, 1f, 0.12f);

        m_KillText = ProtoUI.CreateText(root, "KillLabel", "0 / 20",
            fontSize: 22, color: ProtoUI.TextWhite,
            anchorMin: new Vector2(0.79f, 0.01f), anchorMax: new Vector2(0.99f, 0.115f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero,
            alignment: TMPro.TextAlignmentOptions.Right);
    }

    // ── Boss Alert (center) ────────────────────────────────────────────────────

    private void BuildBossAlert(Transform root)
    {
        m_BossAlertRoot = new GameObject("BossAlert");
        m_BossAlertRoot.transform.SetParent(root, false);

        ProtoUI.CreatePanel(m_BossAlertRoot.transform, "AlertBG",
            new Color(0.6f, 0.02f, 0.03f, 0.88f))
            .SetRect(0.2f, 0.38f, 0.8f, 0.62f);

        m_BossAlertText = ProtoUI.CreateText(m_BossAlertRoot.transform, "AlertText",
            "⚠  BOSS INCOMING  ⚠",
            fontSize: 42, color: Color.white,
            anchorMin: new Vector2(0.2f, 0.42f), anchorMax: new Vector2(0.8f, 0.58f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero);

        m_BossAlertRoot.SetActive(false);
    }

    // ── Debug Overlay (top-left / 11-o'clock) ─────────────────────────────────
    // Panel : SetRect(0.004, 0.44, 0.205, 0.985)
    // Canvas px at 1920×1080 :  x 7–394  /  y 475–1064  (589×386 px)
    //
    // Sub-regions (all use stretch anchors so no rect escapes the canvas):
    //   Header      y_norm  0.963–0.983   px 1040–1062  (22 px)
    //   Info text   y_norm  0.488–0.960   px  527–1037  (510 px — 12 lines × 13 pt fits easily)
    //   Cheat hints y_norm  0.441–0.486   px  476–525   ( 49 px — 3 lines × 12 pt)

    private void BuildDebugOverlay(Transform root)
    {
        ProtoUI.CreatePanel(root, "DebugBG", new Color(0f, 0f, 0f, 0.62f))
               .SetRect(0.004f, 0.44f, 0.205f, 0.985f);

        // Header band — top of panel
        ProtoUI.CreateText(root, "DebugHeader", "[ DEBUG ]",
            fontSize: 14, color: ProtoUI.Crimson,
            anchorMin: new Vector2(0.006f, 0.963f), anchorMax: new Vector2(0.203f, 0.983f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero,
            alignment: TextAlignmentOptions.Center);

        // Main info — stretch-anchored to the bulk of the panel, renders top-down
        m_DebugInfoText = ProtoUI.CreateText(root, "DebugInfo", "",
            fontSize: 13, color: ProtoUI.TextWhite,
            anchorMin: new Vector2(0.006f, 0.488f), anchorMax: new Vector2(0.203f, 0.960f),
            anchoredPos: new Vector2(4f, 0f), sizeDelta: new Vector2(-8f, 0f),
            alignment: TextAlignmentOptions.TopLeft);

        // Cheat hints — bottom band of panel
        m_CheatHintText = ProtoUI.CreateText(root, "CheatHints",
            "F1 Kill All     F4 Drop Item\nF2 Force Boss  F5 Next Floor\nF3 +Combo×5    F6 God Mode",
            fontSize: 12, color: new Color(0.55f, 0.55f, 0.55f, 1f),
            anchorMin: new Vector2(0.006f, 0.441f), anchorMax: new Vector2(0.203f, 0.486f),
            anchoredPos: new Vector2(4f, 0f), sizeDelta: new Vector2(-8f, 0f),
            alignment: TextAlignmentOptions.TopLeft);
    }

    // ── Update ─────────────────────────────────────────────────────────────────

    private void Update()
    {
        if (m_PlayerCombo == null) return;

        UpdateTimer();
        UpdateCombo();
        UpdateWeapon();
        UpdateKillProgress();
        UpdateBossAlert();
        UpdateDebugOverlay();
        UpdateFpsSample();
    }

    private void UpdateTimer()
    {
        float remaining = m_PlayerCombo.ComboTimer;
        float fill      = Mathf.Clamp01(remaining / k_ComboDuration);

        if (m_TimerFill != null)
        {
            m_TimerFill.fillAmount = fill;
            if (remaining > 0f && remaining < 1f)
            {
                float pulse = Mathf.Abs(Mathf.Sin(Time.time * 8f));
                m_TimerFill.color = Color.Lerp(ProtoUI.Crimson, Color.yellow, pulse);
            }
            else
            {
                m_TimerFill.color = m_PlayerCombo.GodMode
                    ? ProtoUI.Gold
                    : ProtoUI.Crimson;
            }
        }

        if (m_TimerText != null)
            m_TimerText.text = m_PlayerCombo.IsComboActive
                ? (m_PlayerCombo.GodMode ? "∞" : $"{remaining:F1}s")
                : "— s";
    }

    private void UpdateCombo()
    {
        if (m_ComboText == null) return;

        if (m_PlayerCombo.IsComboActive)
        {
            m_ComboText.text  = $"SOUL CHAIN  ×{m_PlayerCombo.ComboCount}";
            m_ComboText.color = m_PlayerCombo.ComboCount >= 6 ? ProtoUI.Crimson : ProtoUI.Gold;
        }
        else
        {
            m_ComboText.text  = "NO WEAPON";
            m_ComboText.color = ProtoUI.TextGray;
        }
    }

    private void UpdateWeapon()
    {
        if (m_WeaponText == null || m_PlayerAttack == null) return;

        m_WeaponText.text = m_PlayerCombo.IsComboActive
            ? m_PlayerAttack.EquippedWeapon.ToString().ToUpper()
            : "—";
    }

    private void UpdateKillProgress()
    {
        if (m_KillText == null || m_EnemySpawner == null) return;

        m_KillText.text = m_EnemySpawner.IsBossPhase
            ? "BOSS  PHASE"
            : $"KILL  {m_EnemySpawner.TotalKills} / {m_EnemySpawner.KillsToSpawnBoss}";
    }

    private void UpdateBossAlert()
    {
        if (m_BossAlertRoot == null || m_EnemySpawner == null) return;

        bool isBoss = m_EnemySpawner.IsBossPhase;
        m_BossAlertRoot.SetActive(isBoss);

        if (isBoss && m_BossAlertText != null)
        {
            m_BossAlertBlink += Time.deltaTime * 3f;
            float alpha = Mathf.Abs(Mathf.Sin(m_BossAlertBlink));
            var   c     = m_BossAlertText.color;
            m_BossAlertText.color = new Color(c.r, c.g, c.b, Mathf.Lerp(0.5f, 1f, alpha));
        }
    }

    // ── Debug Overlay Update ───────────────────────────────────────────────────

    private void UpdateDebugOverlay()
    {
        if (m_DebugInfoText == null) return;

        // ── Floor / Tier ────────────────────────────────────────────────────
        int   floor = FloorManager.Instance?.CurrentFloor ?? 0;
        int   tier  = (FloorManager.Instance?.CurrentTier ?? 0) + 1;

        // ── Enemies ─────────────────────────────────────────────────────────
        int   activeEnemies = m_EnemySpawner != null ? m_EnemySpawner.TotalKills : 0; // proxy
        int   kills         = m_EnemySpawner?.TotalKills         ?? 0;
        int   killsNeeded   = m_EnemySpawner?.KillsToSpawnBoss   ?? 0;
        bool  isBoss        = m_EnemySpawner?.IsBossPhase        ?? false;

        // ── Chain / Weapon ───────────────────────────────────────────────────
        bool  comboOn   = m_PlayerCombo.IsComboActive;
        int   chain     = m_PlayerCombo.ComboCount;
        float timer     = m_PlayerCombo.ComboTimer;
        bool  godMode   = m_PlayerCombo.GodMode;
        string weapon   = m_PlayerAttack != null
            ? m_PlayerAttack.EquippedWeapon.ToString()
            : "—";

        // ── Next auto-drop ───────────────────────────────────────────────────
        float nextDrop  = m_ItemDropper?.NextDropIn ?? -1f;
        string dropStr  = nextDrop < 0f ? "— (combo active)" : $"{nextDrop:F1}s";

        m_DebugInfoText.text =
            $"FLOOR   {floor}   ·   TIER {tier} / 10\n" +
            $"─────────────────────\n" +
            $"KILLS   {kills} / {killsNeeded}\n" +
            $"BOSS    {(isBoss ? "<color=#ff4444>ACTIVE</color>" : "inactive")}\n" +
            $"─────────────────────\n" +
            $"CHAIN   {(comboOn ? $"×{chain}" : "off")}   " +
                      $"{(comboOn ? (godMode ? "∞" : $"{timer:F1}s") : "—")}\n" +
            $"WEAPON  {(comboOn ? weapon : "—")}\n" +
            $"GOD     {(godMode ? "<color=#ffd700>ON  ●</color>" : "off  ○")}\n" +
            $"─────────────────────\n" +
            $"AUTO DROP  {dropStr}\n" +
            $"FPS        {m_FpsDisplay}\n" +
            $"─────────────────────";
    }

    private void UpdateFpsSample()
    {
        m_FpsFrames++;
        m_FpsSample += Time.unscaledDeltaTime;
        if (m_FpsSample >= 0.5f)
        {
            m_FpsDisplay = Mathf.RoundToInt(m_FpsFrames / m_FpsSample);
            m_FpsFrames  = 0;
            m_FpsSample  = 0f;
        }
    }

    public override void Clear() { }
}

} // namespace ProjectSix.Core
