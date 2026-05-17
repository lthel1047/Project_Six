using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectSix.Combat
{

/// <summary>
/// Handles player input and movement.
/// Combo logic is handled by PlayerCombo.
/// Attack logic is handled by PlayerAttack.
/// Item pickup is detected here and delegated to PlayerCombo and the Item's pool.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(PlayerCombo), typeof(PlayerAttack))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float            m_MoveSpeed = 5f;
    [SerializeField] private WeaponComboTable m_ComboTable;

    private Rigidbody       m_Rigidbody;
    private PlayerCombo     m_PlayerCombo;
    private PlayerAttack    m_PlayerAttack;
    private PlayerHitHandler m_HitHandler;
    private Vector2         m_MoveInput;

    private void Awake()
    {
        m_Rigidbody    = GetComponent<Rigidbody>();
        m_PlayerCombo  = GetComponent<PlayerCombo>();
        m_PlayerAttack = GetComponent<PlayerAttack>();
        m_HitHandler   = GetComponent<PlayerHitHandler>();
    }

    private void OnMove(InputValue value)
    {
        m_MoveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        // Suppress input during knockback so physics impulse plays out naturally.
        if (m_HitHandler != null && m_HitHandler.IsKnockbackActive) return;

        Vector3 moveDirection = new Vector3(m_MoveInput.x, 0f, m_MoveInput.y).normalized;
        m_Rigidbody.linearVelocity = moveDirection * m_MoveSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Item")) return;

        Item item = other.GetComponent<Item>();
        if (item == null) return;

        if (m_PlayerCombo.IsComboActive && m_ComboTable != null)
        {
            WeaponComboTable.ComboEntry result = m_ComboTable.Resolve(m_PlayerAttack.EquippedWeapon, item.WeaponType);
            m_PlayerAttack.EquipWeapon(item.WeaponType, result.DamageMultiplier, result.RadiusMultiplier, result.AttackRateMultiplier);
            Debug.Log($"[Combo] {m_PlayerAttack.EquippedWeapon} + {item.WeaponType} = {result.ComboName}");
        }
        else
        {
            m_PlayerAttack.EquipWeapon(item.WeaponType);
        }

        m_PlayerCombo.AcquireItem();
        item.ReturnToPool();
    }
}

} // namespace ProjectSix.Combat
