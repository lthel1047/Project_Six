namespace ProjectSix.Core
{

/// <summary>
/// Implemented by all entities that can receive damage.
/// Replaces direct EnemyBase.TakeDamage() calls so PlayerAttack
/// doesn't need to know the concrete enemy type.
/// </summary>
public interface IDamageable
{
    int  CurrentHealth { get; }
    bool IsDead        { get; }

    /// <summary>Apply damage. Implementations handle death internally.</summary>
    void TakeDamage(int damage);
}

} // namespace ProjectSix.Core
