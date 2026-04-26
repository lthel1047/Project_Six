using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ProjectSix.Combat;

namespace ProjectSix.Core
{

/// <summary>
/// In-game HUD: 3-second timer, combo count, weapon name, kill progress, boss alert.
///
/// Setup priority:
///   1. Inspector SerializeField references (preferred for final build)
///   2. FindObjectOfType fallback (prototype / worktree builds)
///   3. ProtoUI creates all visual elements in code — no prefab needed
///
/// Attach this component to any GameObject in Ingame.unity (e.g., "HUD" empty object).
/// </summary>
public class IngameUI : BaseUI
{
    [Header("Auto-bind targets (optional — falls back to FindObjectOfType)")]
    [SerializeField] private PlayerCombo  m_PlayerCombo;
    [SerializeField] private PlayerAttack m_PlayerAttack;
    [SerializeField] private EnemySpawner m_EnemySpawner;

    // ── Runtime HUD references ─────────────────────────────────────────────────
    private Image            m_TimerFill;
    private TextMeshProUGUI  m_TimerText;
    private TextMeshProUGUI  m_ComboText;
    private TextMeshProUGUI  m_WeaponText;
    private TextMeshProUGUI  m_KillText;
    private GameObject       m_BossAlertRoot;
    private TextMeshProUGUI  m_BossAlertText;

    private const float k_ComboDuration = 3f;
    private float       m_BossAlertBlink;

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    public override void Init()
    {
        FindAndBind();
        BuildHUD();
    }

    private void Awake()
    {
        // Allow being placed directly in scene (not via UIManager)
        if (m_PlayerCombo == null)
            FindAndBind();
    }

    private void FindAndBind()
    {
        if (m_PlayerCombo  == null) m_PlayerCombo  = FindObjectOfType<PlayerCombo>();
        if (m_PlayerAttack == null) m_PlayerAttack = FindObjectOfType<PlayerAttack>();
        if (m_EnemySpawner == null) m_EnemySpawner = FindObjectOfType<EnemySpawner>();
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
    }

    private void BuildTimerBar(Transform root)
    {
        // Top-center strip
        var bgRT = ProtoUI.CreatePanel(root, "TimerBG", new Color(0.06f, 0.06f, 0.09f, 0.9f));
        bgRT.SetRect(0.25f, 0.93f, 0.75f, 0.99f);

        // Fill bar lives inside the strip
        m_TimerFill = ProtoUI.CreateFillBar(root, "TimerFill",
            anchorMin: new Vector2(0.25f, 0.93f), anchorMax: new Vector2(0.75f, 0.99f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero,
            bgColor: Color.clear,
            fillColor: ProtoUI.Crimson);

        // Timer label
        m_TimerText = ProtoUI.CreateText(root, "TimerLabel",
            "—",
            fontSize: 20, color: Color.white,
            anchorMin: new Vector2(0.5f, 0.93f), anchorMax: new Vector2(0.5f, 0.99f),
            anchoredPos: Vector2.zero, sizeDelta: new Vector2(200, 0));
    }

    private void BuildComboPanel(Transform root)
    {
        // Bottom-left panel
        var panel = ProtoUI.CreatePanel(root, "ComboBG", new Color(0.06f, 0.06f, 0.09f, 0.85f));
        panel.SetRect(0, 0, 0.22f, 0.18f);

        m_ComboText = ProtoUI.CreateText(root, "ComboLabel",
            "NO WEAPON",
            fontSize: 26, color: ProtoUI.Gold,
            anchorMin: new Vector2(0.01f, 0.01f), anchorMax: new Vector2(0.21f, 0.11f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero);

        m_WeaponText = ProtoUI.CreateText(root, "WeaponLabel",
            "—",
            fontSize: 18, color: ProtoUI.TextGray,
            anchorMin: new Vector2(0.01f, 0.10f), anchorMax: new Vector2(0.21f, 0.175f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero);
    }

    private void BuildKillPanel(Transform root)
    {
        // Bottom-right panel
        var panel = ProtoUI.CreatePanel(root, "KillBG", new Color(0.06f, 0.06f, 0.09f, 0.85f));
        panel.SetRect(0.78f, 0, 1f, 0.12f);

        m_KillText = ProtoUI.CreateText(root, "KillLabel",
            "0 / 20",
            fontSize: 22, color: ProtoUI.TextWhite,
            anchorMin: new Vector2(0.79f, 0.01f), anchorMax: new Vector2(0.99f, 0.115f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero,
            alignment: TMPro.TextAlignmentOptions.Right);
    }

    private void BuildBossAlert(Transform root)
    {
        m_BossAlertRoot = new GameObject("BossAlert");
        m_BossAlertRoot.transform.SetParent(root, false);

        var panel = ProtoUI.CreatePanel(m_BossAlertRoot.transform, "AlertBG",
            new Color(0.6f, 0.02f, 0.03f, 0.88f));
        panel.SetRect(0.2f, 0.38f, 0.8f, 0.62f);

        m_BossAlertText = ProtoUI.CreateText(m_BossAlertRoot.transform, "AlertText",
            "⚠  BOSS INCOMING  ⚠",
            fontSize: 42, color: Color.white,
            anchorMin: new Vector2(0.2f, 0.42f), anchorMax: new Vector2(0.8f, 0.58f),
            anchoredPos: Vector2.zero, sizeDelta: Vector2.zero);

        m_BossAlertRoot.SetActive(false);
    }

    // ── Update ─────────────────────────────────────────────────────────────────

    private void Update()
    {
        if (m_PlayerCombo  == null) return;

        UpdateTimer();
        UpdateCombo();
        UpdateWeapon();
        UpdateKillProgress();
        UpdateBossAlert();
    }

    private void UpdateTimer()
    {
        float remaining = m_PlayerCombo.ComboTimer;
        float fill      = Mathf.Clamp01(remaining / k_ComboDuration);

        if (m_TimerFill != null)
        {
            m_TimerFill.fillAmount = fill;
            // Pulse red when under 1 second
            if (remaining > 0f && remaining < 1f)
            {
                float pulse = Mathf.Abs(Mathf.Sin(Time.time * 8f));
                m_TimerFill.color = Color.Lerp(ProtoUI.Crimson, Color.yellow, pulse);
            }
            else
            {
                m_TimerFill.color = ProtoUI.Crimson;
            }
        }

        if (m_TimerText != null)
            m_TimerText.text = m_PlayerCombo.IsComboActive ? $"{remaining:F1}s" : "— s";
    }

    private void UpdateCombo()
    {
        if (m_ComboText == null) return;

        if (m_PlayerCombo.IsComboActive)
        {
            m_ComboText.text  = $"SOUL CHAIN  x{m_PlayerCombo.ComboCount}";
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
            ? "BOSS PHASE"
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
            var c = m_BossAlertText.color;
            m_BossAlertText.color = new Color(c.r, c.g, c.b, Mathf.Lerp(0.5f, 1f, alpha));
        }
    }
}

} // namespace ProjectSix.Core
