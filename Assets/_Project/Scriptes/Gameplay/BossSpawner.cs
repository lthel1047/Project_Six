using UnityEngine;

/// <summary>
/// Listens for EnemySpawner.OnBossPhaseStart, then spawns a Boss from the BossPool.
/// When the boss dies, notifies EnemySpawner to restore normal spawning.
/// </summary>
public class BossSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner m_EnemySpawner;
    [SerializeField] private BossPool m_BossPool;
    [SerializeField] private ItemPool m_ItemPool;
    [SerializeField] private Transform m_PlayerTransform;
    [SerializeField] private Transform m_BossSpawnPoint;

    private void Start()
    {
        m_EnemySpawner.OnBossPhaseStart += HandleBossPhaseStart;
    }

    private void OnDestroy()
    {
        m_EnemySpawner.OnBossPhaseStart -= HandleBossPhaseStart;
    }

    private void HandleBossPhaseStart()
    {
        SpawnBoss();
    }

    private void SpawnBoss()
    {
        Vector3 spawnPos = m_BossSpawnPoint != null
            ? m_BossSpawnPoint.position
            : m_PlayerTransform.position + Vector3.forward * 10f;

        Boss boss = m_BossPool.Get(spawnPos, Quaternion.identity);
        boss.Init(m_BossPool, m_ItemPool, m_PlayerTransform);
        boss.OnDied += HandleBossDied;

        Debug.Log("[BossSpawner] Boss spawned.");
    }

    private void HandleBossDied(Boss boss)
    {
        boss.OnDied -= HandleBossDied;
        m_EnemySpawner.ExitBossPhase();
    }
}
