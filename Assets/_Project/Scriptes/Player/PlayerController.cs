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
    [SerializeField] private float m_MoveSpeed = 5f;

    private Rigidbody m_Rigidbody;
    private PlayerCombo m_PlayerCombo;
    private PlayerAttack m_PlayerAttack;
    private Vector2 m_MoveInput;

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
        if (item != null)
        {
            m_PlayerAttack.EquipWeapon(item.WeaponType); // Apply weapon stats before returning
            m_PlayerCombo.AcquireItem();                 // Reset the 3-second timer and increment combo
            item.ReturnToPool();                         // Return item to pool — no Destroy
        }
    }
}
