/// <summary>
/// Concrete subclass of ObjectPool for Item.
/// Unity cannot serialize generic components directly, so this wrapper is required
/// to attach the pool as a component in the Inspector.
/// </summary>
public class ItemPool : ObjectPool<Item> { }
