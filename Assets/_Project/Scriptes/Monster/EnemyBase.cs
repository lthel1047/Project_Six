using UnityEngine;
using ProjectSix.Core;

namespace ProjectSix.Combat
{

/// <summary>
/// Abstract base for all enemies (monsters and bosses).
/// Implements IDamageable so PlayerAttack can target any enemy type via interface.
/// Subclasses implement UpdateMovement() and ReturnToPool() only.
/// </summary>
public abstract class EnemyBase : MonoBehaviour, IDamageable
{
    [SerializeField] protected int   m_BaseHealth    = 3;
    [SerializeField] protected float m_BaseMoveSpeed = 2f;

    protected int   m_Health;
    protected float m_MoveSpeed;   // runtime = m_BaseMoveSpeed * speedMult, set in InitBase

    protected Transform m_PlayerTransform;
    protected ItemPool  m_ItemPool;

    /// <summary>Weapon types this enemy can drop (fallback when FloorManager is absent).</summary>
    protected abstract WeaponType[] DropTable { get; }

    /// <summary>How many items drop on death.</summary>
    protected abstract int ItemDropCount { get; }

    /// <summary>Fired just before the enemy is returned to its pool.</summary>
    public event System.Action<EnemyBase> OnDied;

    // IDamageable
    public int  CurrentHealth => m_Health;
    public bool IsDead        => m_Health <= 0;

    public Transform PlayerTransform => m_PlayerTransform;
    public float     MoveSpeed       => m_MoveSpeed;

    protected void InitBase(ItemPool itemPool, Transform playerTransform,
                            float hpMult = 1f, float speedMult = 1f)
    {
        m_ItemPool        = itemPool;
        m_PlayerTransform = playerTransform;
        m_Health          = Mathf.Max(1, Mathf.RoundToInt(m_BaseHealth * hpMult));
        m_MoveSpeed       = m_BaseMoveSpeed * speedMult;
    }

    protected virtual void Update() => UpdateMovement();

    protected abstract void UpdateMovement();

    public void TakeDamage(int damage)
    {
        m_Health -= damage;
        if (m_Health <= 0)
            Die();
    }

    private void Die()
    {
        DropItems();
        OnDied?.Invoke(this);
        ReturnToPool();
    }

    private void DropItems()
    {
        if (m_ItemPool == null) return;

        for (int i = 0; i < ItemDropCount; i++)
        {
            Vector2 offset  = Random.insideUnitCircle * 1.5f;
            Vector3 dropPos = transform.position + new Vector3(offset.x, 0f, offset.y);

            var (type, element) = PickOneDrop();
            Item item = m_ItemPool.Get(dropPos, Quaternion.identity);
            item.Init(m_ItemPool, type, element);
        }
    }

    /// <summary>
    /// Returns one (WeaponType, ElementType) pair for a drop.
    /// Default uses FloorManager's monster table; falls back to the subclass DropTable array.
    /// Boss overrides this to use the boss-specific table.
    /// </summary>
    protected virtual (WeaponType type, ElementType element) PickOneDrop()
    {
        if (FloorManager.Instance != null)
            return FloorManager.Instance.PickMonsterDrop();

        WeaponType[] table = DropTable;
        return (table[Random.Range(0, table.Length)], ElementType.None);
    }

    protected abstract void ReturnToPool();
}

} // namespace ProjectSix.Combat
