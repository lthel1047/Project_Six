using UnityEngine;

/// <summary>
/// 플레이어의 공격 로직(발사체 생성 등)을 담당합니다.
/// </summary>
public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject m_ProjectilePrefab;
    [SerializeField] private Transform m_FirePoint;
    [SerializeField] private float m_ProjectileSpeed = 10f;

    /// <summary>
    /// 공격을 수행합니다. (프로토타입용 발사체 생성)
    /// </summary>
    public void PerformAttack()
    {
        if (m_ProjectilePrefab == null)
        {
            Debug.LogWarning("공격에 사용할 Projectile Prefab이 설정되지 않았습니다.");
            return;
        }

        // 발사 위치가 지정되지 않았다면 플레이어 위치에서 발사
        Transform spawnPoint = m_FirePoint != null ? m_FirePoint : transform;

        GameObject projectile = Instantiate(m_ProjectilePrefab, spawnPoint.position, spawnPoint.rotation);
        
        // 간단하게 오른쪽으로 발사하는 로직
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = transform.right * m_ProjectileSpeed;
        }
    }
}