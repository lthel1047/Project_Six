using UnityEngine;

/// <summary>
/// 발사체의 행동을 정의합니다. 몬스터와 충돌 시 데미지를 입히고 사라집니다.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private int m_Damage = 1;
    [SerializeField] private float m_Lifetime = 5f; // 메모리 누수 방지를 위한 생존 시간

    void Start()
    {
        // 일정 시간 후 자동으로 파괴되도록 설정하여 메모리 효율을 높입니다.
        Destroy(gameObject, m_Lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // "Monster" 태그를 가진 객체와 충돌했는지 확인
        if (other.CompareTag("Monster"))
        {
            Monster monster = other.GetComponent<Monster>();
            if (monster != null)
            {
                monster.TakeDamage(m_Damage);
            }
            
            Destroy(gameObject);
        }
    }
}