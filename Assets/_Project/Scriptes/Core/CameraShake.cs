using System.Collections;
using UnityEngine;

namespace ProjectSix
{

/// <summary>
/// Shakes the main camera by rapidly offsetting its local position.
/// Attach to the Main Camera GameObject. Auto-registers as Instance on Awake.
///
/// Usage:
///   CameraShake.Instance?.Shake(intensity, duration);
///
/// Multiple overlapping Shake() calls stack — the largest intensity wins each frame.
/// Position returns to Vector3.zero local offset when all shakes finish.
///
/// Inspector:
///   m_MaxIntensityClamp  — hard cap so boss hits never go off-screen.
///   m_FrequencyMultiplier — how rapidly the noise oscillates (higher = choppier).
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake Settings")]
    [SerializeField] private float m_MaxIntensityClamp   = 0.8f;
    [SerializeField] private float m_FrequencyMultiplier = 28f;

    private Vector3 m_OriginLocalPos;
    private float   m_CurrentIntensity;
    private float   m_ShakeTimer;

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance != null && Instance != this) { enabled = false; return; }
        Instance         = this;
        m_OriginLocalPos = transform.localPosition;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ── Update ─────────────────────────────────────────────────────────────────

    private void Update()
    {
        if (m_ShakeTimer <= 0f)
        {
            // Snap back cleanly when shake ends
            transform.localPosition = m_OriginLocalPos;
            return;
        }

        m_ShakeTimer -= Time.deltaTime;

        // Trauma model: intensity decays over time, displacement = intensity²
        float displacement = m_CurrentIntensity * m_CurrentIntensity;
        float t            = Time.time * m_FrequencyMultiplier;

        transform.localPosition = m_OriginLocalPos + new Vector3(
            (Mathf.PerlinNoise(t,       0f) * 2f - 1f) * displacement,
            (Mathf.PerlinNoise(0f,       t) * 2f - 1f) * displacement,
            0f);

        // Decay intensity toward zero over the shake duration
        m_CurrentIntensity = Mathf.Max(0f, m_CurrentIntensity - Time.deltaTime / m_ShakeTimer);
    }

    // ── Public API ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Triggers a shake. Multiple calls stack — highest remaining intensity wins.
    /// </summary>
    /// <param name="intensity">Trauma value 0–1. Actual displacement = intensity².</param>
    /// <param name="duration">How long the shake lasts in seconds.</param>
    public void Shake(float intensity, float duration)
    {
        intensity = Mathf.Clamp(intensity, 0f, m_MaxIntensityClamp);

        // Stacking: extend timer and raise intensity if new call is stronger
        if (intensity > m_CurrentIntensity)
            m_CurrentIntensity = intensity;

        if (duration > m_ShakeTimer)
            m_ShakeTimer = duration;
    }
}

} // namespace ProjectSix.Core
