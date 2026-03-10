using UnityEngine;

/// <summary>
/// 플레이어의 입력과 움직임을 담당하는 클래스입니다.
/// 콤보 로직은 PlayerCombo 클래스로 분리되었습니다.
/// 공격 로직은 PlayerAttack 클래스로 분리되었습니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(PlayerCombo), typeof(PlayerAttack))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float m_MoveSpeed = 5f;

    private Rigidbody2D m_Rigidbody;
    private PlayerCombo m_PlayerCombo;
    private PlayerAttack m_PlayerAttack;

    void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody2D>();
        m_PlayerCombo = GetComponent<PlayerCombo>();
        m_PlayerAttack = GetComponent<PlayerAttack>();
    }

    void Update()
    {
        HandleMovement();
        HandleAttack();
    }

    /// <summary>
    /// 플레이어의 입력을 받아 움직임을 처리합니다.
    /// </summary>
    private void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;
        m_Rigidbody.linearVelocity = moveDirection * m_MoveSpeed;
    }

    /// <summary>
    /// 플레이어의 공격 입력을 처리합니다.
    /// </summary>
    private void HandleAttack()
    {
        // 스페이스바를 누르고, 콤보가 활성화된 상태(무기를 든 상태)일 때만 공격
        if (Input.GetKeyDown(KeyCode.Space) && m_PlayerCombo.IsComboActive)
        {
            m_PlayerAttack.PerformAttack();
        }
    }
    
    /// <summary>
    /// 아이템과의 충돌을 감지합니다. (프로토타입용 임시 구현)
    /// </summary>
    void OnTriggerEnter2D(Collider2D other)
    {
        // 아이템 태그를 가진 오브젝트와 충돌했는지 확인
        if (other.CompareTag("Item"))
        {
            m_PlayerCombo.AcquireItem(); // PlayerCombo에 아이템 획득 위임
            Destroy(other.gameObject); // 획득한 아이템 파괴
        }
    }
}
