using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Spawns monsters from MonsterPool at predefined spawn points.
/// Spawn interval, enemy cap, and kill threshold are driven by FloorManager's current
/// tier config — Inspector fields serve as fallback when FloorManager is absent.
/// Uses Update-based timing so the interval can change dynamically between floors.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Pool References")]
    [SerializeField] private MonsterPool m_MonsterPool;
    [SerializeField] private ItemPool    m_ItemPool;

    [Header("Spawn Settings (fallback — overridden by FloorManager)")]
    [SerializeField] private Transform[] m_SpawnPoints;
    [SerializeField] private float m_SpawnInterval    = 2f;
    [SerializeField] private int   m_MaxActiveEnemies = 10;

    [Header("Boss Phase Settings")]
    [SerializeField] private int   m_KillsToSpawnBoss        = 20;
    [SerializeField] private float m_BossPhaseSpawnInterval  = 6f;
    [SerializeField] private int   m_BossPhaseMaxEnemies     = 3;

    [Header("Player Reference")]
    [SerializeField] private Transform m_PlayerTransform;

    /// <summary>Fired when the kill threshold is reached. BossSpawner subscribes.</summary>
    public event System.Action OnBossPhaseStart;

    public int  TotalKills       => m_TotalKills;
    public int  KillsToSpawnBoss => GetKillsThreshold();
    public bool IsBossPhase      => m_IsBossPhase;

    private int   m_ActiveEnemyCount;
    private int   m_TotalKills;
    private bool  m_IsBossPhase;
    private float m_SpawnTimer;

    private void Start()
    {
        // Subscribe to floor changes so kill count resets on each new floor.
        if (FloorManager.Instance != null)
            FloorManager.Instance.OnFloorChanged += HandleFloorChanged;
    }

    private void OnDestroy()
    {
        if (FloorManager.Instance != null)
            FloorManager.Instance.OnFloorChanged -= HandleFloorChanged;
    }

    private void HandleFloorChanged(int _) => ResetForNewFloor();

    /// <summary>
    /// Clears kill progress and boss-phase state so normal spawning resumes
    /// on the new floor. Called automatically via FloorManager.OnFloorChanged.
    /// </summary>
    public void ResetForNewFloor()
    {
        m_IsBossPhase      = false;
        m_TotalKills       = 0;
        m_ActiveEnemyCount = 0;
        m_SpawnTimer       = 0f;
        Debug.Log("[EnemySpawner] Reset for new floor.");
    }

    private void Update()
    {
        m_SpawnTimer += Time.deltaTime;

        float interval = m_IsBossPhase
            ? m_BossPhaseSpawnInterval
            : (FloorManager.Instance?.CurrentConfig.SpawnInterval ?? m_SpawnInterval);

        if (m_SpawnTimer >= interval)
        {
            m_SpawnTimer = 0f;
            TrySpawn();
        }
    }

    private void TrySpawn()
    {
        int cap = m_IsBossPhase
            ? m_BossPhaseMaxEnemies
            : (FloorManager.Instance?.CurrentConfig.MaxActiveEnemies ?? m_MaxActiveEnemies);

        if (m_ActiveEnemyCount >= cap) return;
        if (m_SpawnPoints == null || m_SpawnPoints.Length == 0) return;

        Transform spawnPoint = m_SpawnPoints[Random.Range(0, m_SpawnPoints.Length)];

        float hpMult    = FloorManager.Instance?.CurrentConfig.MonsterHpMult    ?? 1f;
        float speedMult = FloorManager.Instance?.CurrentConfig.MonsterSpeedMult ?? 1f;

        Monster monster = m_MonsterPool.Get(spawnPoint.position, spawnPoint.rotation);
        monster.Init(m_MonsterPool, m_ItemPool, m_PlayerTransform, hpMult, speedMult);
        monster.OnDied += HandleEnemyDied;

        m_ActiveEnemyCount++;
    }

    private void HandleEnemyDied(EnemyBase enemy)
    {
        enemy.OnDied -= HandleEnemyDied;
        m_ActiveEnemyCount--;
        m_TotalKills++;

        if (!m_IsBossPhase && m_TotalKills >= GetKillsThreshold())
            TriggerBossPhase();
    }

    private int GetKillsThreshold()
        => FloorManager.Instance?.CurrentConfig.KillsToSpawnBoss ?? m_KillsToSpawnBoss;

    private void TriggerBossPhase()
    {
        m_IsBossPhase = true;
        m_SpawnTimer  = 0f;
        Debug.Log($"[EnemySpawner] Boss phase triggered at {m_TotalKills} kills " +
                  $"(floor {FloorManager.Instance?.CurrentFloor ?? 0}).");
        OnBossPhaseStart?.Invoke();
    }

    /// <summary>Debug cheat: immediately trigger boss phase regardless of kill count.</summary>
    public void ForceBossPhase()
    {
        if (m_IsBossPhase) return;
        m_TotalKills = GetKillsThreshold();
        TriggerBossPhase();
    }

    /// <summary>Called by BossSpawner when the boss dies. Resets and resumes normal spawning.</summary>
    public void ExitBossPhase()
    {
        m_IsBossPhase = false;
        m_TotalKills  = 0;
        m_SpawnTimer  = 0f;
        Debug.Log("[EnemySpawner] Boss phase ended. Normal spawning resumed.");
    }
}

} // namespace ProjectSix.Combat
