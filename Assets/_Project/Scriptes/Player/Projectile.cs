using System.Collections;
using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Defines projectile behavior: damages monsters on collision and returns to its pool.
/// Pool reference is injected via Init() by whoever spawns the projectile.
/// No Destroy calls — pool return handles deactivation.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private int   m_Damage   = 1;
    [SerializeField] private float m_Lifetime = 5f;

    private ProjectSix.Core.ObjectPool<Projectile> m_Pool;
    private Coroutine m_LifetimeCoroutine;

    public void Init(ProjectSix.Core.ObjectPool<Projectile> pool)
    {
        m_Pool = pool;
    }

    private void OnEnable()
    {
        m_LifetimeCoroutine = StartCoroutine(LifetimeReturn());
    }

    private void OnDisable()
    {
        if (m_LifetimeCoroutine != null)
        {
            StopCoroutine(m_LifetimeCoroutine);
            m_LifetimeCoroutine = null;
        }
    }

    private IEnumerator LifetimeReturn()
    {
        yield return new WaitForSeconds(m_Lifetime);
        ReturnToPool();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Monster")) return;

        Monster monster = other.GetComponent<Monster>();
        if (monster != null)
            monster.TakeDamage(m_Damage);

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (m_Pool != null)
            m_Pool.Return(this);
        else
            gameObject.SetActive(false);
    }
}

} // namespace ProjectSix.Combat
