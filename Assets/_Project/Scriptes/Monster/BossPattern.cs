namespace ProjectSix.Combat
{

/// <summary>
/// Abstract base for all boss attack/movement patterns.
/// Each pattern runs for a fixed Duration, then the boss cycles to the next pattern.
/// To add a new pattern, extend this class and override Execute().
/// </summary>
public abstract class BossPattern
{
    protected float m_Timer;

    public abstract float Duration { get; }

    public bool IsComplete => m_Timer >= Duration;

    public virtual void Enter(Boss boss) { m_Timer = 0f; }

    public abstract void Execute(Boss boss, float deltaTime);

    public virtual void Exit(Boss boss) { }
}

} // namespace ProjectSix.Combat
