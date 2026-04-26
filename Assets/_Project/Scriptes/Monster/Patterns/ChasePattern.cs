using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Boss slowly chases the player for Duration seconds.
/// Used as the idle/transition phase between aggressive patterns.
/// </summary>
public class ChasePattern : BossPattern
{
    public override float Duration => 3f;

    public override void Execute(Boss boss, float deltaTime)
    {
        m_Timer += deltaTime;

        if (boss.PlayerTransform == null) return;

        Vector3 dir = (boss.PlayerTransform.position - boss.transform.position).normalized;
        boss.transform.position += dir * boss.MoveSpeed * deltaTime;
    }
}

} // namespace ProjectSix.Combat
