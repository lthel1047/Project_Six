using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// First concrete boss. Cycles between chasing and charging at the player.
/// To create a new boss type, extend Boss and override CreatePatterns() only.
/// </summary>
public class ChaseBoss : Boss
{
    private BossPool m_Pool;

    public void Init(BossPool pool, ItemPool itemPool, Transform playerTransform,
                     float hpMult = 1f, float speedMult = 1f)
    {
        m_Pool = pool;
        InitBossBase(itemPool, playerTransform, hpMult, speedMult);
    }

    protected override BossPattern[] CreatePatterns() => new BossPattern[]
    {
        new ChasePattern(),
        new ChargePattern(),
    };

    protected override void ReturnToPool()
    {
        if (m_Pool != null)
            m_Pool.Return(this);
        else
            gameObject.SetActive(false);
    }
}

} // namespace ProjectSix.Combat
