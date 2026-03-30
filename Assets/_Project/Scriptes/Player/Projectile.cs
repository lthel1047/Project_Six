using System.Collections;
using UnityEngine;

/// <summary>
/// Defines projectile behavior: damages monsters on collision and returns to its pool.
/// Pool reference is injected via Init() by whoever spawns the projectile.
/// No Destroy calls — pool return handles deactivation.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private int m_Damage = 1;
    [SerializeField] private float m_Lifetime = 5f;

    private ObjectPool<Projectile> m_Pool;
    private Coroutine m_LifetimeCoroutine;

    /// <summary>
    /// Called by the spawner after fetching this projectile from the pool.
    /// </summary>
    public void Init(ObjectPool<Projectile> pool)
    {
        m_Pool = pool;
    }

    private void OnEnable()
    {
        // Start the lifetime countdown whenever this projectile is activated from the pool
        m_LifetimeCoroutine = StartCoroutine(LifetimeReturn());
    }

    private void OnDisable()
    {
        // Cancel the coroutine when returned to pool early (e.g., via collision)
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
            gameObject.SetActive(false); // Fallback if pool ref is missing
    }
}
