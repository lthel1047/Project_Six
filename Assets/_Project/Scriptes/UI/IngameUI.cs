using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ProjectSix.Core;

/// <summary>
/// Displays all real-time gameplay information:
/// combo timer bar, combo count, current weapon, kill progress, and boss phase alert.
/// Place this component on the root Canvas in Ingame.unity.
/// </summary>
public class IngameUI : BaseUI
{
    [Header("References")]
    [SerializeField] private PlayerCombo   m_PlayerCombo;
    [SerializeField] private PlayerAttack  m_PlayerAttack;
    [SerializeField] private EnemySpawner  m_EnemySpawner;

    [Header("Timer")]
    [SerializeField] private Image         m_TimerFillBar;   // Image type: Filled, fill method: Horizontal
    [SerializeField] private TextMeshProUGUI m_TimerText;    // "3.0"

    [Header("Combo")]
    [SerializeField] private TextMeshProUGUI m_ComboText;    // "COMBO x5"

    [Header("Weapon")]
    [SerializeField] private TextMeshProUGUI m_WeaponText;   // "SWORD"

    [Header("Kill Progress")]
    [SerializeField] private TextMeshProUGUI m_KillText;     // "12 / 20"

    [Header("Boss Alert")]
    [SerializeField] private GameObject    m_BossAlertPanel; // Shown only during boss phase

    private const float k_ComboDuration = 3f;

    public override void Init()
    {
        if (m_BossAlertPanel != null)
            m_BossAlertPanel.SetActive(false);
    }

    private void Update()
    {
        UpdateTimer();
        UpdateCombo();
        UpdateWeapon();
        UpdateKillProgress();
        UpdateBossAlert();
    }

    private void UpdateTimer()
    {
        float remaining = m_PlayerCombo.ComboTimer;
        float fill = Mathf.Clamp01(remaining / k_ComboDuration);

        if (m_TimerFillBar != null)
        {
            m_TimerFillBar.fillAmount = fill;
            // Turn red when under 1 second
            m_TimerFillBar.color = remaining < 1f ? Color.red : Color.green;
        }

        if (m_TimerText != null)
            m_TimerText.text = m_PlayerCombo.IsComboActive ? remaining.ToString("F1") : "—";
    }

    private void UpdateCombo()
    {
        if (m_ComboText == null) return;

        m_ComboText.text = m_PlayerCombo.IsComboActive
            ? $"COMBO x{m_PlayerCombo.ComboCount}"
            : "NO WEAPON";
    }

    private void UpdateWeapon()
    {
        if (m_WeaponText == null) return;

        m_WeaponText.text = m_PlayerCombo.IsComboActive
            ? m_PlayerAttack.EquippedWeapon.ToString().ToUpper()
            : "—";
    }

    private void UpdateKillProgress()
    {
        if (m_KillText == null) return;

        if (m_EnemySpawner.IsBossPhase)
        {
            m_KillText.text = "BOSS!";
        }
        else
        {
            m_KillText.text = $"{m_EnemySpawner.TotalKills} / {m_EnemySpawner.KillsToSpawnBoss}";
        }
    }

    private void UpdateBossAlert()
    {
        if (m_BossAlertPanel == null) return;
        m_BossAlertPanel.SetActive(m_EnemySpawner.IsBossPhase);
    }
}
