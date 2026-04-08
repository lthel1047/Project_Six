using UnityEngine;

/// <summary>
/// Abstract base for all bosses. Extends EnemyBase and adds:
///   - Pattern system: cycles through BossPattern[] returned by CreatePatterns()
///   - Periodic weapon drop: drops an item every m_PeriodicDropInterval seconds
///   - Player hit detection: reduces PlayerCombo by one step on contact
///
/// To create a new boss type: extend Boss, implement CreatePatterns() and ReturnToPool().
/// Movement is fully driven by patterns — UpdateMovement() is intentionally empty.
/// </summary>
public abstract class Boss : EnemyBase
{
    private static readonly WeaponType[] k_BossDropTable =
        { WeaponType.Sword, WeaponType.Spear, WeaponType.Magic };

    protected override WeaponType[] DropTable    => k_BossDropTable;
    protected override int          ItemDropCount => 3;

    [Header("Boss Systems")]
    [SerializeField] private float m_PeriodicDropInterval = 5f;

    private BossPattern[] m_Patterns;
    private int           m_CurrentPatternIndex;
    private BossPattern   m_CurrentPattern;
    private float         m_DropTimer;

    // ── Initialization ─────────────────────────────────────────────────────────

    /// <summary>
    /// Concrete bosses call this instead of InitBase().
    /// Sets up the base enemy state and initializes the pattern cycle.
    /// </summary>
    protected void InitBossBase(ItemPool itemPool, Transform playerTransform)
    {
        InitBase(itemPool, playerTransform);
        m_DropTimer = 0f;
        m_Patterns  = CreatePatterns();

        if (m_Patterns != null && m_Patterns.Length > 0)
            EnterPattern(0);
    }

    /// <summary>Returns the ordered list of patterns this boss cycles through.</summary>
    protected abstract BossPattern[] CreatePatterns();

    // ── Update ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Boss update is fully driven by patterns and the periodic drop.
    /// Does NOT call base.Update() — UpdateMovement() is left empty on purpose.
    /// </summary>
    protected override void Update()
    {
        ExecuteCurrentPattern();
        HandlePeriodicDrop();
    }

    /// <summary>Intentionally empty — patterns are responsible for all boss movement.</summary>
    protected override void UpdateMovement() { }

    // ── Pattern System ─────────────────────────────────────────────────────────

    private void ExecuteCurrentPattern()
    {
        if (m_CurrentPattern == null) return;

        m_CurrentPattern.Execute(this, Time.deltaTime);

        if (m_CurrentPattern.IsComplete)
        {
            m_CurrentPattern.Exit(this);
            m_CurrentPatternIndex = (m_CurrentPatternIndex + 1) % m_Patterns.Length;
            EnterPattern(m_CurrentPatternIndex);
        }
    }

    private void EnterPattern(int index)
    {
        m_CurrentPattern = m_Patterns[index];
        m_CurrentPattern.Enter(this);
        Debug.Log($"[Boss] Pattern: {m_CurrentPattern.GetType().Name}");
    }

    // ── Periodic Drop ──────────────────────────────────────────────────────────

    private void HandlePeriodicDrop()
    {
        m_DropTimer += Time.deltaTime;
        if (m_DropTimer < m_PeriodicDropInterval) return;

        m_DropTimer = 0f;
        DropSingleItem();
    }

    private void DropSingleItem()
    {
        if (m_ItemPool == null) return;

        WeaponType[] table = DropTable;
        Vector2      offset   = Random.insideUnitCircle * 3f;
        Vector3      dropPos  = transform.position + new Vector3(offset.x, 0f, offset.y);

        Item item = m_ItemPool.Get(dropPos, Quaternion.identity);
        item.Init(m_ItemPool, table[Random.Range(0, table.Length)]);
        Debug.Log("[Boss] Periodic item dropped.");
    }

    // ── Player Hit ─────────────────────────────────────────────────────────────

    private void OnTriggerEnter(Collider other)
    {
        PlayerCombo combo = other.GetComponentInParent<PlayerCombo>();
        if (combo != null)
        {
            combo.DecrementCombo();
            Debug.Log("[Boss] Player hit — combo decremented.");
        }
    }
}
