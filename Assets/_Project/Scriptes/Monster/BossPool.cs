/// <summary>
/// Concrete subclass of ObjectPool for Boss.
/// Required because Unity cannot serialize generic components directly.
/// </summary>
public class BossPool : ObjectPool<Boss> { }
