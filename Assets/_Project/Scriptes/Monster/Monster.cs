using UnityEngine;

/// <summary>
/// Standard chasing monster. Extends EnemyBase — only implements movement AI and pool return.
/// To add a new monster type, create a new class extending EnemyBase and override UpdateMovement().
/// </summary>
public class Monster : EnemyBase
{
    private const int k_MaxSeparationTargets = 16;
    private static readonly Collider[]    s_SeparationBuffer = new Collider[k_MaxSeparationTargets];
    private static readonly WeaponType[]  k_DropTable        = { WeaponType.Dagger, WeaponType.Sword, WeaponType.Spear };

    [SerializeField] private float m_SeparationRadius   = 1.2f;
    [SerializeField] private float m_SeparationStrength = 2f;

    private MonsterPool m_MonsterPool;
    private int         m_MonsterLayerMask;

    protected override WeaponType[] DropTable    => k_DropTable;
    protected override int          ItemDropCount => 1;

    // ── Initialization ─────────────────────────────────────────────────────────

    public void Init(MonsterPool monsterPool, ItemPool itemPool, Transform playerTransform)
    {
        m_MonsterPool      = monsterPool;
        m_MonsterLayerMask = LayerMask.GetMask("Monster");
        InitBase(itemPool, playerTransform);
    }

    // ── Movement ───────────────────────────────────────────────────────────────

    protected override void UpdateMovement()
    {
        if (m_PlayerTransform == null) return;

        Vector3 chaseDir     = (m_PlayerTransform.position - transform.position).normalized;
        Vector3 separationDir = CalcSeparation();
        Vector3 finalDir      = (chaseDir + separationDir).normalized;

        transform.position += finalDir * m_MoveSpeed * Time.deltaTime;
    }

    /// <summary>
    /// Push-away force from neighboring monsters. Closer neighbors push harder.
    /// Uses a static NonAlloc buffer — zero heap allocation per frame.
    /// </summary>
    private Vector3 CalcSeparation()
    {
        int count = Physics.OverlapSphereNonAlloc(
            transform.position, m_SeparationRadius, s_SeparationBuffer, m_MonsterLayerMask);

        Vector3 push = Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            if (s_SeparationBuffer[i].transform == transform) continue;

            Vector3 away = transform.position - s_SeparationBuffer[i].transform.position;
            float   dist = away.magnitude;
            if (dist > 0f)
                push += away.normalized / dist;
        }
        return push * m_SeparationStrength;
    }

    // ── Pool ───────────────────────────────────────────────────────────────────

    protected override void ReturnToPool()
    {
        if (m_MonsterPool != null)
            m_MonsterPool.Return(this);
        else
            gameObject.SetActive(false);
    }
}
