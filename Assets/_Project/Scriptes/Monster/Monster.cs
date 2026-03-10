using UnityEngine;

/// <summary>
/// 몬스터의 체력 및 죽음 처리를 담당하는 클래스입니다.
/// 체력이 0이 되면 아이템을 드랍하고 사라집니다.
/// </summary>
public class Monster : MonoBehaviour
{
    [SerializeField] private int m_Health = 1;
    [SerializeField] private GameObject m_ItemPrefab;

    /// <summary>
    /// 몬스터에게 데미지를 입힙니다.
    /// </summary>
    /// <param name="damage">입힐 데미지 양</param>
    public void TakeDamage(int damage)
    {
        m_Health -= damage;

        if (m_Health <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// 몬스터가 죽었을 때 아이템을 드랍하고 자신을 파괴합니다.
    /// </summary>
    private void Die()
    {
        if (m_ItemPrefab != null)
            Instantiate(m_ItemPrefab, transform.position, Quaternion.identity);
        
        Destroy(gameObject);
    }
}