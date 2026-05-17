using System.Collections;
using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Handles all player hit reactions: knockback, invincibility frames, hit flash, and screen shake.
///
/// Detection: OnTriggerEnter checks the Monster layer — works for both normal monsters and boss
/// (Boss.cs additionally calls TakeHit() directly for combo-decrement + knockback sync).
///
/// Hit flash uses MaterialPropertyBlock — zero new material allocations.
/// Knockback temporarily overrides PlayerController movement via IsKnockbackActive flag.
///
/// Inspector setup:
///   - Attach to the Player GameObject alongside PlayerController.
///   - Monster GameObjects must be on the "Monster" layer and have a Trigger Collider.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerHitHandler : MonoBehaviour
{
    [Header("Knockback")]
    [SerializeField] private float m_KnockbackForce    = 9f;
    [SerializeField] private float m_KnockbackDuration = 0.18f;

    [Header("Invincibility Frames")]
    [SerializeField] private float m_IframeDuration = 0.75f;

    [Header("Hit Flash")]
    [SerializeField] private int   m_FlashCount    = 4;
    [SerializeField] private float m_FlashInterval = 0.07f;
    [SerializeField] private Color m_FlashColor    = new Color(1f, 0.15f, 0.15f, 1f);

    [Header("Screen Shake")]
    [SerializeField] private float m_ShakeIntensity = 0.28f;
    [SerializeField] private float m_ShakeDuration  = 0.22f;

    // ── Public state ───────────────────────────────────────────────────────────
    public bool IsKnockbackActive { get; private set; }
    public bool IsInvincible      => m_IframeTimer > 0f;

    // ── Private ────────────────────────────────────────────────────────────────
    private Rigidbody         m_Rigidbody;
    private Renderer[]        m_Renderers;
    private MaterialPropertyBlock m_PropBlock;
    private int               m_MonsterLayerMask;
    private float             m_IframeTimer;

    // Cached shader property IDs (no string lookup per frame)
    private static readonly int k_BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int k_ColorId     = Shader.PropertyToID("_Color");

    // ── Lifecycle ──────────────────────────────────────────────────────────────

    private void Awake()
    {
        m_Rigidbody        = GetComponent<Rigidbody>();
        m_Renderers        = GetComponentsInChildren<Renderer>();
        m_PropBlock        = new MaterialPropertyBlock();
        m_MonsterLayerMask = 1 << LayerMask.NameToLayer("Monster");
    }

    private void Update()
    {
        if (m_IframeTimer > 0f)
            m_IframeTimer -= Time.deltaTime;
    }

    // ── Trigger detection (Monster layer) ─────────────────────────────────────

    private void OnTriggerEnter(Collider other)
    {
        // Only react to objects on the Monster layer
        if ((m_MonsterLayerMask & (1 << other.gameObject.layer)) == 0) return;
        TakeHit(other.transform.position);
    }

    // ── Public hit API ─────────────────────────────────────────────────────────

    /// <summary>
    /// Called by trigger detection or directly by Boss.OnTriggerEnter.
    /// <paramref name="attackerPosition"/> determines knockback direction.
    /// Does nothing if iframes are active.
    /// </summary>
    public void TakeHit(Vector3 attackerPosition)
    {
        if (IsInvincible) return;

        m_IframeTimer = m_IframeDuration;

        Vector3 dir = (transform.position - attackerPosition);
        dir.y = 0f;
        dir   = dir == Vector3.zero ? Vector3.back : dir.normalized;

        StartCoroutine(ApplyKnockback(dir));
        StartCoroutine(FlashEffect());
        CameraShake.Instance?.Shake(m_ShakeIntensity, m_ShakeDuration);
    }

    // ── Knockback ──────────────────────────────────────────────────────────────

    private IEnumerator ApplyKnockback(Vector3 dir)
    {
        IsKnockbackActive              = true;
        m_Rigidbody.linearVelocity     = dir * m_KnockbackForce;
        yield return new WaitForSeconds(m_KnockbackDuration);
        IsKnockbackActive              = false;
    }

    // ── Hit flash (MaterialPropertyBlock — no material instantiation) ──────────

    private IEnumerator FlashEffect()
    {
        for (int i = 0; i < m_FlashCount; i++)
        {
            SetFlashColor(m_FlashColor);
            yield return new WaitForSeconds(m_FlashInterval);
            ClearFlashColor();
            yield return new WaitForSeconds(m_FlashInterval);
        }
    }

    private void SetFlashColor(Color color)
    {
        foreach (var r in m_Renderers)
        {
            if (r == null) continue;
            r.GetPropertyBlock(m_PropBlock);
            m_PropBlock.SetColor(k_BaseColorId, color); // URP
            m_PropBlock.SetColor(k_ColorId,     color); // Built-in fallback
            r.SetPropertyBlock(m_PropBlock);
        }
    }

    private void ClearFlashColor()
    {
        foreach (var r in m_Renderers)
        {
            if (r == null) continue;
            r.SetPropertyBlock(null); // restores to material's own color
        }
    }
}

} // namespace ProjectSix.Combat
