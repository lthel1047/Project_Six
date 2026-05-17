using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Listens for EnemySpawner.OnBossPhaseStart, then spawns a boss from BossPool.
/// When the boss dies, notifies EnemySpawner to restore normal spawning.
/// To support multiple boss types, add additional pool fields and select one per phase.
/// </summary>
public class BossSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemySpawner m_EnemySpawner;
    [SerializeField] private BossPool     m_BossPool;
    [SerializeField] private ItemPool     m_ItemPool;
    [SerializeField] private Transform    m_PlayerTransform;
    [SerializeField] private Transform    m_BossSpawnPoint;

    [Header("Stair Settings")]
    [Tooltip("Where the staircase spawns after the boss dies. Leave null = boss death position.")]
    [SerializeField] private Transform m_StairSpawnPoint;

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

        float hpMult    = FloorManager.Instance?.CurrentConfig.MonsterHpMult    ?? 1f;
        float speedMult = FloorManager.Instance?.CurrentConfig.MonsterSpeedMult ?? 1f;

        ChaseBoss boss = m_BossPool.Get(spawnPos, Quaternion.identity);
        boss.Init(m_BossPool, m_ItemPool, m_PlayerTransform, hpMult, speedMult);
        boss.OnDied += HandleBossDied;

        Debug.Log($"[BossSpawner] Boss spawned (×{hpMult:F1} HP / ×{speedMult:F1} speed).");
    }

    private void HandleBossDied(EnemyBase boss)
    {
        boss.OnDied -= HandleBossDied;
        m_EnemySpawner.ExitBossPhase();
        SpawnStaircase(boss.transform.position);
    }

    private void SpawnStaircase(Vector3 bossDeathPos)
    {
        Vector3 spawnPos = m_StairSpawnPoint != null
            ? m_StairSpawnPoint.position
            : bossDeathPos + Vector3.forward * 2f;

        StairController.Spawn(spawnPos);
        Debug.Log($"[BossSpawner] Staircase spawned at {spawnPos}.");
    }
}

} // namespace ProjectSix.Combat
