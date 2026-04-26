namespace ProjectSix.Core
{

/// <summary>
/// Optional interface for pool objects that need lifecycle callbacks.
/// ObjectPool calls these automatically if the pooled component implements IPoolable.
/// Useful for resetting state without overriding Awake/OnEnable.
/// </summary>
public interface IPoolable
{
    /// <summary>Called by ObjectPool.Get() right after activation.</summary>
    void OnGetFromPool();

    /// <summary>Called by ObjectPool.Return() right before deactivation.</summary>
    void OnReturnToPool();
}

} // namespace ProjectSix.Core
