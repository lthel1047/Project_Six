using UnityEngine;

/// <summary>
/// Abstract base for all enemies (monsters and bosses).
/// Handles HP, damage intake, death sequence, and item drops.
/// Subclasses implement UpdateMovement() and ReturnToPool() only.
/// New enemy types require no changes to this class.
/// </summary>
public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] protected int   m_BaseHealth = 3;
    [SerializeField] protected float m_MoveSpeed  = 2f;

    protected int       m_Health;
    protected Transform m_PlayerTransform;
    protected ItemPool  m_ItemPool;

    /// <summary>Weapon types this enemy can drop. Defined per subclass.</summary>
    protected abstract WeaponType[] DropTable { get; }

    /// <summary>How many items drop on death. Defined per subclass.</summary>
    protected abstract int ItemDropCount { get; }

    /// <summary>Fired just before the enemy is returned to its pool.</summary>
    public event System.Action<EnemyBase> OnDied;

    // ── Initialization ─────────────────────────────────────────────────────────

    /// <summary>Exposed for BossPatterns that need to read boss position/speed.</summary>
    public Transform PlayerTransform => m_PlayerTransform;
    public float     MoveSpeed       => m_MoveSpeed;

    protected void InitBase(ItemPool itemPool, Transform playerTransform)
    {
        m_ItemPool        = itemPool;
        m_PlayerTransform = playerTransform;
        m_Health          = m_BaseHealth;
    }

    // ── Update ─────────────────────────────────────────────────────────────────

    // Virtual so Boss can override and drive its own update (pattern system).
    protected virtual void Update() => UpdateMovement();

    /// <summary>Movement AI. Implemented differently per enemy type.</summary>
    protected abstract void UpdateMovement();

    // ── Combat ─────────────────────────────────────────────────────────────────

    public void TakeDamage(int damage)
    {
        m_Health -= damage;
        if (m_Health <= 0)
            Die();
    }

    // ── Death ──────────────────────────────────────────────────────────────────

    private void Die()
    {
        DropItems();
        OnDied?.Invoke(this);
        ReturnToPool();
    }

    private void DropItems()
    {
        if (m_ItemPool == null) return;

        WeaponType[] table = DropTable;
        for (int i = 0; i < ItemDropCount; i++)
        {
            Vector2 offset  = Random.insideUnitCircle * 1.5f;
            Vector3 dropPos = transform.position + new Vector3(offset.x, 0f, offset.y);

            Item item = m_ItemPool.Get(dropPos, Quaternion.identity);
            item.Init(m_ItemPool, table[Random.Range(0, table.Length)]);
        }
    }

    /// <summary>Returns this enemy to its type-specific pool. Implemented per subclass.</summary>
    protected abstract void ReturnToPool();
}
