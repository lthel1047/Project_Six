using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player input and movement.
/// Combo logic is handled by PlayerCombo.
/// Attack logic is handled by PlayerAttack.
/// Item pickup is detected here and delegated to PlayerCombo and the Item's pool.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(PlayerCombo), typeof(PlayerAttack))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float           m_MoveSpeed   = 5f;
    [SerializeField] private WeaponComboTable m_ComboTable;

    private Rigidbody    m_Rigidbody;
    private PlayerCombo  m_PlayerCombo;
    private PlayerAttack m_PlayerAttack;
    private Vector2      m_MoveInput;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_PlayerCombo = GetComponent<PlayerCombo>();
        m_PlayerAttack = GetComponent<PlayerAttack>();
    }

    /// <summary>
    /// Receives move input from the PlayerInput component (via Send Messages).
    /// </summary>
    private void OnMove(InputValue value)
    {
        m_MoveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    /// <summary>
    /// Applies the cached move input as Rigidbody velocity.
    /// Runs in FixedUpdate to stay in sync with the physics step.
    /// </summary>
    private void HandleMovement()
    {
        Vector3 moveDirection = new Vector3(m_MoveInput.x, 0f, m_MoveInput.y).normalized;
        m_Rigidbody.linearVelocity = moveDirection * m_MoveSpeed;
    }

    /// <summary>
    /// Detects item pickup via trigger collision.
    /// Delegates combo reset to PlayerCombo and pool return to the Item itself.
    /// No Destroy calls — the Item handles its own pool return.
    /// </summary>
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Item")) return;

        Item item = other.GetComponent<Item>();
        if (item == null) return;

        if (m_PlayerCombo.IsComboActive && m_ComboTable != null)
        {
            // Combine current weapon with incoming weapon
            WeaponComboTable.ComboEntry result = m_ComboTable.Resolve(m_PlayerAttack.EquippedWeapon, item.WeaponType);
            m_PlayerAttack.EquipWeapon(item.WeaponType, result.DamageMultiplier, result.RadiusMultiplier, result.AttackRateMultiplier);
            Debug.Log($"[Combo] {m_PlayerAttack.EquippedWeapon} + {item.WeaponType} = {result.ComboName}");
        }
        else
        {
            // No active weapon — equip directly with base stats
            m_PlayerAttack.EquipWeapon(item.WeaponType);
        }

        m_PlayerCombo.AcquireItem(); // Reset 3-second timer and increment combo count
        item.ReturnToPool();
    }
}
