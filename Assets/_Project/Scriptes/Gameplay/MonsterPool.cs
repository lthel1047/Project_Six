namespace ProjectSix.Combat
{

/// <summary>
/// Concrete subclass of ObjectPool for Monster.
/// Unity cannot serialize generic components directly, so this wrapper is required
/// to attach the pool as a component in the Inspector.
/// </summary>
public class MonsterPool : ProjectSix.Core.ObjectPool<Monster> { }

} // namespace ProjectSix.Combat
