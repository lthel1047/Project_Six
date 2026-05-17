using UnityEngine;
using ProjectSix.Core;

namespace ProjectSix.Combat
{

/// <summary>
/// The staircase object that sends the player to the next floor.
///
/// Spawned in world-space by BossSpawner after the boss dies.
/// Player walks into the trigger → FloorTransition plays → at midpoint:
///   - FloorManager.AdvanceFloor() increments the floor
///   - EnemySpawner.ResetForNewFloor() clears kills and restores normal spawning
///   - All remaining enemies are instantly killed (floor is cleared)
///
/// Visual (no prefab): a pulsing gold quad built from a world-space cube with
/// an emissive-looking color.  For a polished build replace this with a real mesh.
/// </summary>
[RequireComponent(typeof(Collider))]
public class StairController : MonoBehaviour
{
    private bool  m_Used;
    private float m_PulseTimer;

    // Renderer ref for pulsing emissive color
    private Renderer m_Renderer;

    private static readonly Color k_BaseColor = new Color(1.0f, 0.82f, 0.15f, 1f);
    private static readonly Color k_PeakColor = new Color(1.0f, 0.95f, 0.55f, 1f);

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    private void Awake()
    {
        m_Renderer = GetComponentInChildren<Renderer>();
    }

    private void Update()
    {
        if (m_Used) return;

        // Gentle scale pulse
        m_PulseTimer    += Time.deltaTime * 2.5f;
        float pulse      = 0.85f + Mathf.Sin(m_PulseTimer) * 0.15f;
        transform.localScale = new Vector3(pulse, 1f, pulse);

        // Color pulse (if renderer present)
        if (m_Renderer != null)
        {
            float t = (Mathf.Sin(m_PulseTimer) + 1f) * 0.5f;
            m_Renderer.material.color = Color.Lerp(k_BaseColor, k_PeakColor, t);
        }
    }

    // ── Trigger ────────────────────────────────────────────────────────────────

    private void OnTriggerEnter(Collider other)
    {
        if (m_Used) return;
        if (!other.CompareTag("Player")) return;
        if (FloorTransition.Instance == null || FloorTransition.Instance.IsPlaying) return;

        m_Used = true;

        // Get current timer remaining for danger-tint logic
        float timerLeft = FindObjectOfType<PlayerCombo>()?.ComboTimer ?? 99f;

        int nextFloor = (FloorManager.Instance?.CurrentFloor ?? 0) + 1;

        FloorTransition.Instance.Play(
            nextFloor:                nextFloor,
            onMidpoint:               AdvanceToNextFloor,
            timerRemainingAtTrigger:  timerLeft);

        gameObject.SetActive(false);
    }

    // ── Floor Advance ──────────────────────────────────────────────────────────

    private static void AdvanceToNextFloor()
    {
        // Kill any remaining enemies so the new floor starts clean
        var enemies = FindObjectsOfType<EnemyBase>();
        foreach (var e in enemies)
            e.TakeDamage(999999);

        // Advance floor (fires FloorManager.OnFloorChanged → EnemySpawner resets)
        FloorManager.Instance?.AdvanceFloor();
    }

    // ── Factory ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Spawns a staircase object at <paramref name="worldPosition"/>.
    /// Called by BossSpawner after the boss dies.
    /// Uses a primitive cube as a placeholder visual.
    /// </summary>
    public static StairController Spawn(Vector3 worldPosition)
    {
        // Visual: flat gold cube (scale x1.8, y0.25, z1.8)
        var go     = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name    = "Staircase";
        go.transform.position   = worldPosition;
        go.transform.localScale = new Vector3(1.8f, 0.25f, 1.8f);

        // Set gold color
        var rend = go.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            rend.material.color = k_BaseColor;
        }

        // Replace box collider with trigger
        var col = go.GetComponent<BoxCollider>();
        if (col != null) col.isTrigger = true;

        return go.AddComponent<StairController>();
    }
}

} // namespace ProjectSix.Combat
