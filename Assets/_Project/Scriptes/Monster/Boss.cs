using UnityEngine;

/// <summary>
/// High-HP boss enemy. Chases the player and drops an item on death.
/// Spawned and managed by BossSpawner — never by EnemySpawner.
/// </summary>
public class Boss : MonoBehaviour
{
    [SerializeField] private int m_BaseHealth = 30;
    [SerializeField] private float m_MoveSpeed = 1.5f;

    private int m_Health;
    private BossPool m_BossPool;
    private ItemPool m_ItemPool;
    private Transform m_PlayerTransform;

    /// <summary>Fired when this boss dies. BossSpawner subscribes to end the boss phase.</summary>
    public event System.Action<Boss> OnDied;

    /// <summary>
    /// Called by BossSpawner after fetching from the pool.
    /// </summary>
    public void Init(BossPool bossPool, ItemPool itemPool, Transform playerTransform)
    {
        m_BossPool = bossPool;
        m_ItemPool = itemPool;
        m_PlayerTransform = playerTransform;
        m_Health = m_BaseHealth;
    }

    private void Update()
    {
        MoveTowardPlayer();
    }

    private void MoveTowardPlayer()
    {
        if (m_PlayerTransform == null) return;

        Vector3 direction = (m_PlayerTransform.position - transform.position).normalized;
        transform.position += direction * m_MoveSpeed * Time.deltaTime;
    }

    public void TakeDamage(int damage)
    {
        m_Health -= damage;
        Debug.Log($"[Boss] HP remaining: {m_Health}");

        if (m_Health <= 0)
            Die();
    }

    private void Die()
    {
        // Boss drops high-tier weapons — reward for surviving the boss fight
        if (m_ItemPool != null)
        {
            WeaponType[] dropTable = { WeaponType.Sword, WeaponType.Spear, WeaponType.Magic };
            const int k_ItemDropCount = 3;
            for (int i = 0; i < k_ItemDropCount; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 2f;
                Vector3 dropPos = transform.position + new Vector3(offset.x, 0f, offset.y);
                WeaponType drop = dropTable[Random.Range(0, dropTable.Length)];
                Item item = m_ItemPool.Get(dropPos, Quaternion.identity);
                item.Init(m_ItemPool, drop);
            }
        }

        Debug.Log("[Boss] Boss defeated.");
        OnDied?.Invoke(this);

        if (m_BossPool != null)
            m_BossPool.Return(this);
        else
            gameObject.SetActive(false);
    }
}
