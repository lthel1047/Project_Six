using UnityEngine;

/// <summary>
/// Handles monster health, damage intake, and death behavior.
/// On death, drops an Item from the ItemPool and returns itself to the MonsterPool.
/// Dependencies are injected via Init() by EnemySpawner — never serialized directly,
/// since Monster instances live in a pool and cannot hold scene-level Inspector references.
/// </summary>
public class Monster : MonoBehaviour
{
    private const int k_MaxSeparationTargets = 16;
    private static readonly Collider[] s_SeparationBuffer = new Collider[k_MaxSeparationTargets];

    [SerializeField] private int m_BaseHealth = 3;
    [SerializeField] private float m_MoveSpeed = 2f;
    [SerializeField] private float m_SeparationRadius = 1.2f;  // Distance to push away from neighbors
    [SerializeField] private float m_SeparationStrength = 2f;  // How strongly to separate

    private int m_Health;
    private MonsterPool m_MonsterPool;
    private ItemPool m_ItemPool;
    private Transform m_PlayerTransform;
    private int m_MonsterLayerMask;

    /// <summary>
    /// Fired when this monster dies, before it is returned to the pool.
    /// EnemySpawner subscribes to decrement its active enemy counter.
    /// </summary>
    public event System.Action<Monster> OnDied;

    /// <summary>
    /// Called by EnemySpawner immediately after fetching this monster from the pool.
    /// Resets state and injects pool references so the monster can clean up after itself on death.
    /// </summary>
    public void Init(MonsterPool monsterPool, ItemPool itemPool, Transform playerTransform)
    {
        m_MonsterPool = monsterPool;
        m_ItemPool = itemPool;
        m_PlayerTransform = playerTransform;
        m_Health = m_BaseHealth; // Reset health on each spawn (pool instances retain state)
        m_MonsterLayerMask = LayerMask.GetMask("Monster");
    }

    private void Update()
    {
        MoveTowardPlayer();
    }

    /// <summary>
    /// Chase AI with separation: moves toward player while pushing away from nearby monsters.
    /// Uses NonAlloc overlap to avoid heap allocation each frame.
    /// </summary>
    private void MoveTowardPlayer()
    {
        if (m_PlayerTransform == null) return;

        Vector3 chaseDir = (m_PlayerTransform.position - transform.position).normalized;
        Vector3 separationDir = CalcSeparation();
        Vector3 finalDir = (chaseDir + separationDir).normalized;

        transform.position += finalDir * m_MoveSpeed * Time.deltaTime;
    }

    /// <summary>
    /// Returns a push-away vector based on overlapping neighboring monsters.
    /// Zero if no neighbors are within separation radius.
    /// </summary>
    private Vector3 CalcSeparation()
    {
        int count = Physics.OverlapSphereNonAlloc(
            transform.position, m_SeparationRadius, s_SeparationBuffer, m_MonsterLayerMask);

        Vector3 push = Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            if (s_SeparationBuffer[i].transform == transform) continue; // Skip self

            Vector3 away = transform.position - s_SeparationBuffer[i].transform.position;
            float dist = away.magnitude;
            if (dist > 0f)
                push += away.normalized / dist; // Closer neighbors push harder
        }

        return push * m_SeparationStrength;
    }

    /// <summary>
    /// Applies damage. If health reaches zero or below, triggers death sequence.
    /// </summary>
    public void TakeDamage(int damage)
    {
        m_Health -= damage;

        if (m_Health <= 0)
            Die();
    }

    /// <summary>
    /// Drops an item at the current position via the pool, notifies listeners,
    /// then returns this monster to its own pool — no Destroy calls.
    /// </summary>
    // Monster drops low-to-mid tier weapons only
    private static readonly WeaponType[] k_DropTable = { WeaponType.Dagger, WeaponType.Sword, WeaponType.Spear };

    private void Die()
    {
        if (m_ItemPool != null)
        {
            WeaponType drop = k_DropTable[Random.Range(0, k_DropTable.Length)];
            Item droppedItem = m_ItemPool.Get(transform.position, Quaternion.identity);
            droppedItem.Init(m_ItemPool, drop);
        }

        // Notify EnemySpawner so it can decrement its active enemy counter
        OnDied?.Invoke(this);

        // Return self to pool — never Destroy
        if (m_MonsterPool != null)
            m_MonsterPool.Return(this);
        else
            gameObject.SetActive(false);
    }
}
