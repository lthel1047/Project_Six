using ProjectSix.Combat;

namespace ProjectSix.Core
{

/// <summary>
/// Implemented by anything that acts as a weapon pickup.
/// Separates weapon data from its MonoBehaviour carrier (Item).
/// </summary>
public interface IWeapon
{
    WeaponType  WeaponType  { get; }
    ElementType ElementType { get; }
    float       AttackRadius { get; }
    int         Damage       { get; }
    float       AttackRate   { get; }

    /// <summary>Called by PlayerAttack when this weapon becomes active.</summary>
    void OnEquipped(IWeaponHolder holder);

    /// <summary>Called when the 3-second timer expires (final burst hook).</summary>
    void OnExpired();
}

/// <summary>
/// Implemented by the player (or any entity) that can hold and fire a weapon.
/// Passed to IWeapon.OnEquipped so the weapon can read the holder's transform.
/// </summary>
public interface IWeaponHolder
{
    UnityEngine.Transform HolderTransform { get; }
    int                   CurrentComboCount { get; }
}

} // namespace ProjectSix.Core
