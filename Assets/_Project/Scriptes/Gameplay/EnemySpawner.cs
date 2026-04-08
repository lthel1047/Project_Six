using UnityEngine;

/// <summary>
/// Periodically spawns monsters from the MonsterPool at predefined spawn points.
/// Tracks total kills — fires OnBossPhaseStart when the kill threshold is reached.
/// During boss phase, spawn interval and max enemy cap are reduced.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Pool References")]
    [SerializeField] private MonsterPool m_MonsterPool;
    [SerializeField] private ItemPool m_ItemPool;

    [Header("Spawn Settings")]
    [SerializeField] private Transform[] m_SpawnPoints;
    [SerializeField] private float m_SpawnInterval = 2f;
    [SerializeField] private int m_MaxActiveEnemies = 10;

    [Header("Boss Phase Settings")]
    [SerializeField] private int m_KillsToSpawnBoss = 20;        // Kills required to trigger boss
    [SerializeField] private float m_BossPhaseSpawnInterval = 6f; // Slower spawns during boss fight
    [SerializeField] private int m_BossPhaseMaxEnemies = 3;       // Fewer enemies during boss fight

    [Header("Player Reference")]
    [SerializeField] private Transform m_PlayerTransform;

    /// <summary>Fired when the kill threshold is reached. BossSpawner subscribes.</summary>
    public event System.Action OnBossPhaseStart;

    public int TotalKills      => m_TotalKills;
    public int KillsToSpawnBoss => m_KillsToSpawnBoss;
    public bool IsBossPhase    => m_IsBossPhase;

    private int m_ActiveEnemyCount = 0;
    private int m_TotalKills = 0;
    private bool m_IsBossPhase = false;

    private void Start()
    {
        InvokeRepeating(nameof(TrySpawn), 0f, m_SpawnInterval);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(TrySpawn));
    }

    /// <summary>
    /// Attempts to spawn a monster if the active count is below the cap.
    /// Fetches from the pool and injects dependencies before activation.
    /// </summary>
    private void TrySpawn()
    {
        int cap = m_IsBossPhase ? m_BossPhaseMaxEnemies : m_MaxActiveEnemies;
        if (m_ActiveEnemyCount >= cap) return;
        if (m_SpawnPoints == null || m_SpawnPoints.Length == 0) return;

        int index = Random.Range(0, m_SpawnPoints.Length);
        Transform spawnPoint = m_SpawnPoints[index];

        Monster monster = m_MonsterPool.Get(spawnPoint.position, spawnPoint.rotation);
        monster.Init(m_MonsterPool, m_ItemPool, m_PlayerTransform);
        monster.OnDied += HandleEnemyDied;

        m_ActiveEnemyCount++;
    }

    /// <summary>
    /// Called when any enemy dies. Tracks total kills and triggers boss phase if threshold is met.
    /// Accepts EnemyBase so this handler works for all current and future monster types.
    /// </summary>
    private void HandleEnemyDied(EnemyBase enemy)
    {
        enemy.OnDied -= HandleEnemyDied;
        m_ActiveEnemyCount--;
        m_TotalKills++;

        if (!m_IsBossPhase && m_TotalKills >= m_KillsToSpawnBoss)
            TriggerBossPhase();
    }

    private void TriggerBossPhase()
    {
        m_IsBossPhase = true;

        // Restart InvokeRepeating with the slower boss-phase interval
        CancelInvoke(nameof(TrySpawn));
        InvokeRepeating(nameof(TrySpawn), 0f, m_BossPhaseSpawnInterval);

        Debug.Log($"[EnemySpawner] Boss phase triggered at {m_TotalKills} kills.");
        OnBossPhaseStart?.Invoke();
    }

    /// <summary>
    /// Called by BossSpawner when the boss dies. Resets kill count and restores normal spawning.
    /// </summary>
    public void ExitBossPhase()
    {
        m_IsBossPhase = false;
        m_TotalKills = 0;

        CancelInvoke(nameof(TrySpawn));
        InvokeRepeating(nameof(TrySpawn), 0f, m_SpawnInterval);

        Debug.Log("[EnemySpawner] Boss phase ended. Normal spawning resumed.");
    }
}
