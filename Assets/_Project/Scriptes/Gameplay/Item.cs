using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Represents a poolable item the player can pick up.
/// Carries a WeaponType and ElementType — both are read by PlayerController on pickup.
/// ElementType is None by default; elemental items will be introduced in a later pass.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Item : MonoBehaviour
{
    private ProjectSix.Core.ObjectPool<Item> m_Pool;

    public WeaponType  WeaponType  { get; private set; }
    public ElementType ElementType { get; private set; }

    /// <summary>
    /// Called after fetching from the pool.
    /// </summary>
    public void Init(ProjectSix.Core.ObjectPool<Item> pool, WeaponType weaponType, ElementType elementType = ElementType.None)
    {
        m_Pool      = pool;
        WeaponType  = weaponType;
        ElementType = elementType;
    }

    /// <summary>
    /// Returns this item to its pool. Called by PlayerController upon pickup.
    /// </summary>
    public void ReturnToPool()
    {
        if (m_Pool != null)
            m_Pool.Return(this);
        else
            gameObject.SetActive(false);
    }
}

} // namespace ProjectSix.Combat
