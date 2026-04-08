/// <summary>
/// First concrete boss. Cycles between chasing and charging at the player.
/// To create a new boss type, extend Boss and override CreatePatterns() only.
/// </summary>
public class ChaseBoss : Boss
{
    private BossPool m_Pool;

    public void Init(BossPool pool, ItemPool itemPool, UnityEngine.Transform playerTransform)
    {
        m_Pool = pool;
        InitBossBase(itemPool, playerTransform);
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
