using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// One entry in a floor-tier drop table.
/// Weight is relative — the picker sums all weights and rolls in [0, total).
/// </summary>
[System.Serializable]
public struct WeaponDropEntry
{
    public WeaponType  Type;
    public ElementType Element;
    [Range(1, 100)] public int Weight;
}

} // namespace ProjectSix.Combat
