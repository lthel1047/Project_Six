namespace ProjectSix.Combat
{

/// <summary>
/// All tunable parameters for one 10-floor tier block.
/// Consumed by FloorManager, EnemySpawner, BossSpawner, and EnemyBase.PickOneDrop.
/// </summary>
[System.Serializable]
public struct FloorConfig
{
    public float MonsterHpMult;     // multiplied against EnemyBase.m_BaseHealth
    public float MonsterSpeedMult;  // multiplied against EnemyBase.m_BaseMoveSpeed

    public float SpawnInterval;     // seconds between TrySpawn calls
    public int   MaxActiveEnemies;  // cap for normal phase
    public int   KillsToSpawnBoss;  // kills required to trigger boss phase

    public WeaponDropEntry[] MonsterDropTable; // weighted list for regular enemy drops
    public WeaponDropEntry[] BossDropTable;    // weighted list for boss drops
}

} // namespace ProjectSix.Combat
