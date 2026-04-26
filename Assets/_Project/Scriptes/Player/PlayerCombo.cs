using UnityEngine;
using ProjectSix.Core;

namespace ProjectSix.Combat
{

/// <summary>
/// Manages the player's 3-second combo system: timer, combo count, and scale inflation.
/// Implements IChainable so EchoSyncSystem can substitute this with a different implementation.
/// </summary>
public class PlayerCombo : MonoBehaviour, IChainable
{
    private const float k_ComboDuration = 3.0f;
    private const float k_ScalePerCombo = 0.05f;

    private int   m_ComboCount = 0;
    private float m_ComboTimer = 0f;
    private Vector3 m_InitialScale;

    // IChainable
    public int   ChainCount    => m_ComboCount;
    public float ChainTimer    => m_ComboTimer;
    public bool  IsChainActive => m_ComboTimer > 0f;
    public event System.Action       OnChainExpired;
    public event System.Action<int>  OnChainCountChanged;

    // Legacy aliases kept for IngameUI / PlayerAttack backward compat
    public bool  IsComboActive => IsChainActive;
    public float ComboTimer    => ChainTimer;
    public int   ComboCount    => ChainCount;

    /// <summary>Freeze the 3-second timer at full. Toggle via DebugCheats (F6).</summary>
    public bool GodMode { get; set; }

    private void Start()
    {
        m_InitialScale = transform.localScale;
    }

    private void Update()
    {
        HandleComboTimer();
    }

    private void HandleComboTimer()
    {
        if (!IsComboActive) return;

        if (GodMode) { m_ComboTimer = k_ComboDuration; return; }

        m_ComboTimer -= Time.deltaTime;
        if (m_ComboTimer <= 0f)
            ResetCombo();
    }

    // IChainable impl
    public void AcquireChain()
    {
        m_ComboTimer = k_ComboDuration;
        m_ComboCount++;
        UpdateComboInflation();
        OnChainCountChanged?.Invoke(m_ComboCount);
        Debug.Log($"Chain acquired. Count: {m_ComboCount}");
    }

    public void DecrementChain()
    {
        if (!IsChainActive) return;
        m_ComboCount = Mathf.Max(0, m_ComboCount - 1);
        if (m_ComboCount == 0) ForceExpire();
        else UpdateComboInflation();
        OnChainCountChanged?.Invoke(m_ComboCount);
        Debug.Log($"[Chain] Boss hit! Count: {m_ComboCount}");
    }

    public void ForceExpire() => ResetCombo();

    // Legacy bridge so PlayerController doesn't need changing
    public void AcquireItem()     => AcquireChain();
    public void DecrementCombo()  => DecrementChain();

    private void ResetCombo()
    {
        Debug.Log($"Chain expired. Final: {m_ComboCount}");
        m_ComboCount = 0;
        m_ComboTimer = 0f;
        transform.localScale = m_InitialScale;
        OnChainExpired?.Invoke();
    }

    private void UpdateComboInflation()
    {
        float scaleMultiplier = 1.0f + (m_ComboCount * k_ScalePerCombo);
        transform.localScale = m_InitialScale * scaleMultiplier;
    }
}

} // namespace ProjectSix.Combat
