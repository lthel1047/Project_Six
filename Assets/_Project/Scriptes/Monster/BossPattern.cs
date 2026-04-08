/// <summary>
/// Abstract base for all boss attack/movement patterns.
/// Each pattern runs for a fixed Duration, then the boss cycles to the next pattern.
/// To add a new pattern, extend this class and override Execute().
/// </summary>
public abstract class BossPattern
{
    protected float m_Timer;

    /// <summary>How long this pattern runs before handing off to the next.</summary>
    public abstract float Duration { get; }

    public bool IsComplete => m_Timer >= Duration;

    /// <summary>Called once when the boss enters this pattern.</summary>
    public virtual void Enter(Boss boss) { m_Timer = 0f; }

    /// <summary>Called every frame while this pattern is active.</summary>
    public abstract void Execute(Boss boss, float deltaTime);

    /// <summary>Called once when the boss leaves this pattern.</summary>
    public virtual void Exit(Boss boss) { }
}
