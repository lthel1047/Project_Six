namespace ProjectSix.Combat
{

/// <summary>
/// Pool for ChaseBoss instances.
/// Add a new pool class per boss type (SpinBossPool, RangedBossPool, etc.).
/// </summary>
public class BossPool : ProjectSix.Core.ObjectPool<ChaseBoss> { }

} // namespace ProjectSix.Combat
