/// <summary>
/// Pool for ChaseBoss instances.
/// Add a new pool class per boss type (SpinBossPool, RangedBossPool, etc.).
/// </summary>
public class BossPool : ObjectPool<ChaseBoss> { }
