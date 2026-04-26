using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// All weapon types available in the game, ordered roughly by power tier.
/// </summary>
public enum WeaponType
{
    Dagger = 0,  // Low tier  — fast, short range
    Sword  = 1,  // Mid tier  — balanced
    Spear  = 2,  // Mid tier  — wide AoE, slow
    Magic  = 3,  // High tier — huge AoE, high damage
}

/// <summary>
/// Per-weapon attack stats. Configured in the PlayerAttack Inspector.
/// </summary>
[System.Serializable]
public struct WeaponStats
{
    public WeaponType Type;
    public float AttackRadius;
    public int   Damage;
    public float AttackRate;   // Attacks per second
}

} // namespace ProjectSix.Combat
