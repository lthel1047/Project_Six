using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Lookup table for weapon combination results.
/// When the player picks up a weapon while already holding one,
/// the two weapon types are combined using this table.
/// Configure entries in the Inspector or rely on the defaults below.
/// </summary>
public class WeaponComboTable : MonoBehaviour
{
    [System.Serializable]
    public struct ComboEntry
    {
        public WeaponType WeaponA;
        public WeaponType WeaponB;
        public string     ComboName;
        [Range(0.5f, 4f)] public float DamageMultiplier;
        [Range(0.5f, 4f)] public float RadiusMultiplier;
        [Range(0.5f, 4f)] public float AttackRateMultiplier;
    }

    [SerializeField] private ComboEntry[] m_Entries = new ComboEntry[]
    {
        // ── Same + Same ───────────────────────────────────────────────────────
        new ComboEntry { WeaponA = WeaponType.Dagger, WeaponB = WeaponType.Dagger,
            ComboName = "Twin Daggers",  DamageMultiplier = 1.5f, RadiusMultiplier = 1.0f, AttackRateMultiplier = 1.3f },

        new ComboEntry { WeaponA = WeaponType.Sword,  WeaponB = WeaponType.Sword,
            ComboName = "Greatsword",    DamageMultiplier = 2.0f, RadiusMultiplier = 1.3f, AttackRateMultiplier = 0.7f },

        new ComboEntry { WeaponA = WeaponType.Spear,  WeaponB = WeaponType.Spear,
            ComboName = "Twin Spears",   DamageMultiplier = 1.5f, RadiusMultiplier = 2.0f, AttackRateMultiplier = 0.8f },

        new ComboEntry { WeaponA = WeaponType.Magic,  WeaponB = WeaponType.Magic,
            ComboName = "Arcane Storm",  DamageMultiplier = 2.5f, RadiusMultiplier = 3.0f, AttackRateMultiplier = 0.5f },

        // ── Cross Combos ──────────────────────────────────────────────────────
        new ComboEntry { WeaponA = WeaponType.Dagger, WeaponB = WeaponType.Sword,
            ComboName = "Short Sword+",  DamageMultiplier = 1.3f, RadiusMultiplier = 1.2f, AttackRateMultiplier = 1.1f },

        new ComboEntry { WeaponA = WeaponType.Dagger, WeaponB = WeaponType.Spear,
            ComboName = "Halberd",       DamageMultiplier = 1.3f, RadiusMultiplier = 1.5f, AttackRateMultiplier = 0.9f },

        new ComboEntry { WeaponA = WeaponType.Dagger, WeaponB = WeaponType.Magic,
            ComboName = "Magic Edge",    DamageMultiplier = 1.5f, RadiusMultiplier = 1.5f, AttackRateMultiplier = 1.0f },

        new ComboEntry { WeaponA = WeaponType.Sword,  WeaponB = WeaponType.Spear,
            ComboName = "Glaive",        DamageMultiplier = 1.5f, RadiusMultiplier = 1.8f, AttackRateMultiplier = 0.8f },

        new ComboEntry { WeaponA = WeaponType.Sword,  WeaponB = WeaponType.Magic,
            ComboName = "Runesword",     DamageMultiplier = 2.0f, RadiusMultiplier = 1.5f, AttackRateMultiplier = 0.8f },

        new ComboEntry { WeaponA = WeaponType.Spear,  WeaponB = WeaponType.Magic,
            ComboName = "Magic Lance",   DamageMultiplier = 2.0f, RadiusMultiplier = 2.5f, AttackRateMultiplier = 0.7f },
    };

    /// <summary>
    /// Returns the combo result for combining weaponA and weaponB.
    /// Symmetric: (A, B) == (B, A).
    /// Returns a neutral fallback entry if no match is found.
    /// </summary>
    public ComboEntry Resolve(WeaponType weaponA, WeaponType weaponB)
    {
        foreach (ComboEntry entry in m_Entries)
        {
            if ((entry.WeaponA == weaponA && entry.WeaponB == weaponB) ||
                (entry.WeaponA == weaponB && entry.WeaponB == weaponA))
                return entry;
        }

        // Fallback: no bonus — keeps the incoming weapon's base stats
        return new ComboEntry
        {
            ComboName            = "Mixed",
            DamageMultiplier     = 1f,
            RadiusMultiplier     = 1f,
            AttackRateMultiplier = 1f,
        };
    }
}

} // namespace ProjectSix.Combat
