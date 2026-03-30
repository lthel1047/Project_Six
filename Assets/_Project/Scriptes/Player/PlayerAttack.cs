using UnityEngine;

/// <summary>
/// Handles the player's automatic area attack while a combo is active.
/// Uses OverlapSphereNonAlloc with a static pre-allocated buffer to achieve zero
/// heap allocation during gameplay — never allocates a Collider[] per frame.
/// </summary>
[RequireComponent(typeof(PlayerCombo))]
public class PlayerAttack : MonoBehaviour
{
    private const int k_MaxHitTargets = 32;

    // Pre-allocated buffer shared across all calls. Safe as a static because there
    // is exactly one player in the scene and PerformAreaAttack is never called recursively.
    private static readonly Collider[] s_HitBuffer = new Collider[k_MaxHitTargets];

    [Header("Weapon Stats")]
    [SerializeField] private WeaponStats[] m_WeaponStats = new WeaponStats[]
    {
        new WeaponStats { Type = WeaponType.Dagger, AttackRadius = 1.5f, Damage = 1, AttackRate = 3f },
        new WeaponStats { Type = WeaponType.Sword,  AttackRadius = 2.5f, Damage = 2, AttackRate = 1.5f },
        new WeaponStats { Type = WeaponType.Spear,  AttackRadius = 4.0f, Damage = 2, AttackRate = 0.8f },
        new WeaponStats { Type = WeaponType.Magic,  AttackRadius = 6.0f, Damage = 4, AttackRate = 0.5f },
    };

    private PlayerCombo m_PlayerCombo;
    private float m_AttackCooldownTimer = 0f;
    private int m_MonsterLayerMask;

    // Active weapon stats — defaults to Dagger until first item is picked up
    private float m_AttackRadius = 1.5f;
    private int   m_AttackDamage = 1;
    private float m_AttackRate   = 3f;

    private void Awake()
    {
        m_PlayerCombo = GetComponent<PlayerCombo>();
        m_MonsterLayerMask = LayerMask.GetMask("Monster");
    }

    /// <summary>Currently equipped weapon type. Used by IngameUI.</summary>
    public WeaponType EquippedWeapon { get; private set; } = WeaponType.Dagger;

    /// <summary>
    /// Called by PlayerController on item pickup. Looks up and applies the matching WeaponStats.
    /// </summary>
    public void EquipWeapon(WeaponType weaponType)
    {
        foreach (WeaponStats stats in m_WeaponStats)
        {
            if (stats.Type != weaponType) continue;
            EquippedWeapon = weaponType;
            m_AttackRadius = stats.AttackRadius;
            m_AttackDamage = stats.Damage;
            m_AttackRate   = stats.AttackRate;
            Debug.Log($"[Attack] Equipped {weaponType} — radius:{m_AttackRadius} dmg:{m_AttackDamage} rate:{m_AttackRate}");
            return;
        }
    }

    private void Update()
    {
        // Skip attack logic entirely when the 3-second combo is not active
        if (!m_PlayerCombo.IsComboActive)
        {
            m_AttackCooldownTimer = 0f; // Reset cooldown when combo breaks
            return;
        }

        m_AttackCooldownTimer -= Time.deltaTime;
        if (m_AttackCooldownTimer <= 0f)
        {
            PerformAreaAttack();
            m_AttackCooldownTimer = 1f / m_AttackRate;
        }
    }

    /// <summary>
    /// Damages all monsters within m_AttackRadius using a non-allocating overlap query.
    /// </summary>
    private void PerformAreaAttack()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position, m_AttackRadius, s_HitBuffer, m_MonsterLayerMask);

        Debug.Log($"[Attack] Attacking — hits: {hitCount}");

        for (int i = 0; i < hitCount; i++)
        {
            // GetComponentInParent handles cases where the collider is on a child object
            Monster monster = s_HitBuffer[i].GetComponentInParent<Monster>();
            if (monster != null)
            {
                monster.TakeDamage(m_AttackDamage);
                continue;
            }

            Boss boss = s_HitBuffer[i].GetComponentInParent<Boss>();
            if (boss != null)
                boss.TakeDamage(m_AttackDamage);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, m_AttackRadius);
    }
}
