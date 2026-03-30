using UnityEngine;

/// <summary>
/// Represents a poolable item that the player can pick up.
/// Carries a WeaponType that determines which attack stats the player receives on pickup.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Item : MonoBehaviour
{
    private ItemPool m_Pool;

    /// <summary>The weapon type this item grants on pickup.</summary>
    public WeaponType WeaponType { get; private set; }

    /// <summary>
    /// Called after fetching from the pool. Sets the pool reference and weapon type.
    /// </summary>
    public void Init(ItemPool pool, WeaponType weaponType)
    {
        m_Pool = pool;
        WeaponType = weaponType;
    }

    /// <summary>
    /// Returns this item to its pool and deactivates it.
    /// Called by PlayerController upon pickup.
    /// </summary>
    public void ReturnToPool()
    {
        if (m_Pool != null)
            m_Pool.Return(this);
        else
            gameObject.SetActive(false);
    }
}
