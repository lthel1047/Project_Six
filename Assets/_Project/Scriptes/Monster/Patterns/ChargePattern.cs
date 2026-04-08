using UnityEngine;

/// <summary>
/// Boss locks on to the player's position at Enter(), then charges at high speed.
/// After the charge (k_ChargeDuration), briefly pauses before the pattern ends.
/// </summary>
public class ChargePattern : BossPattern
{
    private const float k_ChargeSpeed    = 10f;
    private const float k_ChargeDuration = 0.6f; // Fast rush window

    public override float Duration => 1.5f; // Rush + short pause

    private Vector3 m_ChargeDirection;

    public override void Enter(Boss boss)
    {
        base.Enter(boss);

        // Lock direction at the moment of charge — can't steer mid-charge
        if (boss.PlayerTransform != null)
            m_ChargeDirection = (boss.PlayerTransform.position - boss.transform.position).normalized;
    }

    public override void Execute(Boss boss, float deltaTime)
    {
        m_Timer += deltaTime;

        if (m_Timer < k_ChargeDuration)
            boss.transform.position += m_ChargeDirection * k_ChargeSpeed * deltaTime;
        // else: pause until Duration expires, then Boss cycles to next pattern
    }
}
