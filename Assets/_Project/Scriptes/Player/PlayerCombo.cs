using UnityEngine;

/// <summary>
/// Manages the player's 3-second combo system: timer, combo count, and scale inflation.
/// The timer never pauses — it runs through floor transitions and all other game states.
/// </summary>
public class PlayerCombo : MonoBehaviour
{
    private const float k_ComboDuration = 3.0f;  // The core 3-second rule
    private const float k_ScalePerCombo = 0.05f; // Character grows 5% per combo stack

    private int m_ComboCount = 0;
    private float m_ComboTimer = 0f;
    private Vector3 m_InitialScale;

    /// <summary>
    /// True while the 3-second timer is still running (weapon/attack is active).
    /// </summary>
    public bool IsComboActive => m_ComboTimer > 0f;

    /// <summary>
    /// Remaining time on the current combo timer. Used by UI to display the countdown.
    /// </summary>
    public float ComboTimer => m_ComboTimer;

    /// <summary>
    /// Current consecutive combo count.
    /// </summary>
    public int ComboCount => m_ComboCount;

    private void Start()
    {
        m_InitialScale = transform.localScale;
    }

    private void Update()
    {
        HandleComboTimer();
    }

    /// <summary>
    /// Counts down the timer each frame. Resets combo on expiry.
    /// </summary>
    private void HandleComboTimer()
    {
        if (!IsComboActive) return;

        m_ComboTimer -= Time.deltaTime;
        if (m_ComboTimer <= 0f)
            ResetCombo();
    }

    /// <summary>
    /// Called by PlayerController when the player picks up an item.
    /// Resets the 3-second timer and increments the combo.
    /// </summary>
    public void AcquireItem()
    {
        m_ComboTimer = k_ComboDuration;
        m_ComboCount++;
        UpdateComboInflation();
        Debug.Log($"Item acquired. Combo: {m_ComboCount}");
    }

    /// <summary>
    /// Called when the boss hits the player. Reduces combo count by one step.
    /// If combo reaches zero, the combo expires entirely.
    /// </summary>
    public void DecrementCombo()
    {
        if (!IsComboActive) return;

        m_ComboCount = Mathf.Max(0, m_ComboCount - 1);

        if (m_ComboCount == 0)
            ResetCombo();
        else
            UpdateComboInflation();

        Debug.Log($"[Combo] Boss hit! Combo: {m_ComboCount}");
    }

    /// <summary>
    /// Resets combo count, timer, and character scale to their base values.
    /// </summary>
    private void ResetCombo()
    {
        Debug.Log($"Combo expired. Final combo: {m_ComboCount}");
        m_ComboCount = 0;
        m_ComboTimer = 0f;
        transform.localScale = m_InitialScale;
    }

    /// <summary>
    /// Scales the character up by k_ScalePerCombo for each combo stack.
    /// </summary>
    private void UpdateComboInflation()
    {
        float scaleMultiplier = 1.0f + (m_ComboCount * k_ScalePerCombo);
        transform.localScale = m_InitialScale * scaleMultiplier;
    }
}
