using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Tracks the current floor and exposes the matching FloorConfig tier.
/// Tiers group every 10 floors (floor 1-10 = Tier 0, 11-20 = Tier 1, …, 91-100 = Tier 9).
///
/// Place one instance in the Ingame scene, or let IngameScene.Init create it automatically.
/// All other systems (EnemySpawner, BossSpawner, EnemyBase) null-check Instance so the game
/// still runs without FloorManager during isolated scene testing.
/// </summary>
public class FloorManager : MonoBehaviour
{
    public static FloorManager Instance { get; private set; }

    // Domain Reload off: reset static each play session (RULE-01)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => Instance = null;

    public int CurrentFloor { get; private set; } = 1;
    public int CurrentTier  => Mathf.Clamp((CurrentFloor - 1) / 10, 0, k_TierConfigs.Length - 1);
    public FloorConfig CurrentConfig => k_TierConfigs[CurrentTier];

    /// <summary>Fired after CurrentFloor increments. Arg = new floor number.</summary>
    public event System.Action<int> OnFloorChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>Call when the player reaches the stairs and enters the next floor.</summary>
    public void AdvanceFloor()
    {
        CurrentFloor++;
        Debug.Log($"[FloorManager] Floor {CurrentFloor}  (Tier {CurrentTier + 1}/10)");
        OnFloorChanged?.Invoke(CurrentFloor);
    }

    /// <summary>
    /// Resets the floor counter back to 1.
    /// Called by GameOverHandler before reloading the Ingame scene.
    /// </summary>
    public void ResetToFloor1()
    {
        CurrentFloor = 1;
        Debug.Log("[FloorManager] Floor reset to 1 — memory wiped.");
        OnFloorChanged?.Invoke(CurrentFloor);
    }

    // ── Drop Pickers ───────────────────────────────────────────────────────────

    public (WeaponType type, ElementType element) PickMonsterDrop()
        => PickFromTable(CurrentConfig.MonsterDropTable);

    public (WeaponType type, ElementType element) PickBossDrop()
        => PickFromTable(CurrentConfig.BossDropTable);

    private static (WeaponType, ElementType) PickFromTable(WeaponDropEntry[] table)
    {
        if (table == null || table.Length == 0)
            return (WeaponType.Dagger, ElementType.None);

        int total = 0;
        foreach (var e in table) total += e.Weight;

        int roll = Random.Range(0, total);
        int acc  = 0;
        foreach (var e in table)
        {
            acc += e.Weight;
            if (roll < acc) return (e.Type, e.Element);
        }
        var last = table[table.Length - 1];
        return (last.Type, last.Element);
    }

    // ── Tier Config Table ──────────────────────────────────────────────────────

    private static readonly FloorConfig[] k_TierConfigs = BuildTierConfigs();

    private static FloorConfig[] BuildTierConfigs() => new FloorConfig[]
    {
        // ── Tier 0 · Floors  1-10 ─ Intro, Dagger/Sword only, no elements ────
        new FloorConfig
        {
            MonsterHpMult = 1.0f, MonsterSpeedMult = 1.0f,
            SpawnInterval = 2.0f, MaxActiveEnemies = 8, KillsToSpawnBoss = 15,
            MonsterDropTable = new[] {
                E(WeaponType.Dagger, ElementType.None, 50),
                E(WeaponType.Sword,  ElementType.None, 50),
            },
            BossDropTable = new[] {
                E(WeaponType.Sword,  ElementType.None, 50),
                E(WeaponType.Spear,  ElementType.None, 50),
            },
        },
        // ── Tier 1 · Floors 11-20 ─ Spear unlocks ────────────────────────────
        new FloorConfig
        {
            MonsterHpMult = 1.3f, MonsterSpeedMult = 1.1f,
            SpawnInterval = 1.8f, MaxActiveEnemies = 10, KillsToSpawnBoss = 18,
            MonsterDropTable = new[] {
                E(WeaponType.Dagger, ElementType.None, 40),
                E(WeaponType.Sword,  ElementType.None, 40),
                E(WeaponType.Spear,  ElementType.None, 20),
            },
            BossDropTable = new[] {
                E(WeaponType.Sword,  ElementType.None, 40),
                E(WeaponType.Spear,  ElementType.None, 60),
            },
        },
        // ── Tier 2 · Floors 21-30 ─ Fire unlocks ─────────────────────────────
        new FloorConfig
        {
            MonsterHpMult = 1.7f, MonsterSpeedMult = 1.2f,
            SpawnInterval = 1.6f, MaxActiveEnemies = 12, KillsToSpawnBoss = 20,
            MonsterDropTable = new[] {
                E(WeaponType.Dagger, ElementType.None, 30),
                E(WeaponType.Sword,  ElementType.None, 30),
                E(WeaponType.Spear,  ElementType.None, 20),
                E(WeaponType.Dagger, ElementType.Fire, 10),
                E(WeaponType.Sword,  ElementType.Fire, 10),
            },
            BossDropTable = new[] {
                E(WeaponType.Sword,  ElementType.None, 25),
                E(WeaponType.Spear,  ElementType.None, 25),
                E(WeaponType.Magic,  ElementType.None, 25),
                E(WeaponType.Sword,  ElementType.Fire, 15),
                E(WeaponType.Spear,  ElementType.Fire, 10),
            },
        },
        // ── Tier 3 · Floors 31-40 ─ Magic drops for monsters, Fire expands ───
        new FloorConfig
        {
            MonsterHpMult = 2.2f, MonsterSpeedMult = 1.3f,
            SpawnInterval = 1.5f, MaxActiveEnemies = 14, KillsToSpawnBoss = 22,
            MonsterDropTable = new[] {
                E(WeaponType.Dagger, ElementType.None, 20),
                E(WeaponType.Sword,  ElementType.None, 20),
                E(WeaponType.Spear,  ElementType.None, 15),
                E(WeaponType.Magic,  ElementType.None, 10),
                E(WeaponType.Dagger, ElementType.Fire, 15),
                E(WeaponType.Sword,  ElementType.Fire, 12),
                E(WeaponType.Spear,  ElementType.Fire,  8),
            },
            BossDropTable = new[] {
                E(WeaponType.Sword,  ElementType.None, 15),
                E(WeaponType.Spear,  ElementType.None, 15),
                E(WeaponType.Magic,  ElementType.None, 20),
                E(WeaponType.Sword,  ElementType.Fire, 20),
                E(WeaponType.Spear,  ElementType.Fire, 15),
                E(WeaponType.Magic,  ElementType.Fire, 15),
            },
        },
        // ── Tier 4 · Floors 41-50 ─ Lightning unlocks ────────────────────────
        new FloorConfig
        {
            MonsterHpMult = 2.8f, MonsterSpeedMult = 1.5f,
            SpawnInterval = 1.4f, MaxActiveEnemies = 15, KillsToSpawnBoss = 25,
            MonsterDropTable = new[] {
                E(WeaponType.Dagger, ElementType.None,       15),
                E(WeaponType.Sword,  ElementType.None,       15),
                E(WeaponType.Spear,  ElementType.None,       10),
                E(WeaponType.Magic,  ElementType.None,       10),
                E(WeaponType.Dagger, ElementType.Fire,       12),
                E(WeaponType.Sword,  ElementType.Fire,       12),
                E(WeaponType.Dagger, ElementType.Lightning,   8),
                E(WeaponType.Sword,  ElementType.Lightning,  10),
                E(WeaponType.Spear,  ElementType.Lightning,   8),
            },
            BossDropTable = new[] {
                E(WeaponType.Spear,  ElementType.None,       10),
                E(WeaponType.Magic,  ElementType.None,       15),
                E(WeaponType.Sword,  ElementType.Fire,       15),
                E(WeaponType.Spear,  ElementType.Fire,       15),
                E(WeaponType.Magic,  ElementType.Fire,       15),
                E(WeaponType.Sword,  ElementType.Lightning,  15),
                E(WeaponType.Spear,  ElementType.Lightning,  15),
            },
        },
        // ── Tier 5 · Floors 51-60 ─ Lightning prominent ──────────────────────
        new FloorConfig
        {
            MonsterHpMult = 3.5f, MonsterSpeedMult = 1.6f,
            SpawnInterval = 1.3f, MaxActiveEnemies = 16, KillsToSpawnBoss = 25,
            MonsterDropTable = new[] {
                E(WeaponType.Sword,  ElementType.None,       10),
                E(WeaponType.Spear,  ElementType.None,       10),
                E(WeaponType.Magic,  ElementType.None,       10),
                E(WeaponType.Sword,  ElementType.Fire,       12),
                E(WeaponType.Spear,  ElementType.Fire,       12),
                E(WeaponType.Sword,  ElementType.Lightning,  15),
                E(WeaponType.Spear,  ElementType.Lightning,  15),
                E(WeaponType.Magic,  ElementType.Lightning,  16),
            },
            BossDropTable = new[] {
                E(WeaponType.Magic,  ElementType.None,       10),
                E(WeaponType.Spear,  ElementType.Fire,       15),
                E(WeaponType.Magic,  ElementType.Fire,       15),
                E(WeaponType.Sword,  ElementType.Lightning,  20),
                E(WeaponType.Spear,  ElementType.Lightning,  20),
                E(WeaponType.Magic,  ElementType.Lightning,  20),
            },
        },
        // ── Tier 6 · Floors 61-70 ─ Ice unlocks ──────────────────────────────
        new FloorConfig
        {
            MonsterHpMult = 4.5f, MonsterSpeedMult = 1.8f,
            SpawnInterval = 1.2f, MaxActiveEnemies = 18, KillsToSpawnBoss = 28,
            MonsterDropTable = new[] {
                E(WeaponType.Sword,  ElementType.Fire,       12),
                E(WeaponType.Spear,  ElementType.Fire,       12),
                E(WeaponType.Sword,  ElementType.Lightning,  12),
                E(WeaponType.Spear,  ElementType.Lightning,  12),
                E(WeaponType.Magic,  ElementType.Lightning,  12),
                E(WeaponType.Sword,  ElementType.Ice,        13),
                E(WeaponType.Spear,  ElementType.Ice,        13),
                E(WeaponType.Magic,  ElementType.Ice,        14),
            },
            BossDropTable = new[] {
                E(WeaponType.Magic,  ElementType.Fire,       15),
                E(WeaponType.Spear,  ElementType.Lightning,  15),
                E(WeaponType.Magic,  ElementType.Lightning,  20),
                E(WeaponType.Sword,  ElementType.Ice,        15),
                E(WeaponType.Spear,  ElementType.Ice,        15),
                E(WeaponType.Magic,  ElementType.Ice,        20),
            },
        },
        // ── Tier 7 · Floors 71-80 ─ All elements, balanced ───────────────────
        new FloorConfig
        {
            MonsterHpMult = 6.0f, MonsterSpeedMult = 2.0f,
            SpawnInterval = 1.1f, MaxActiveEnemies = 20, KillsToSpawnBoss = 30,
            MonsterDropTable = new[] {
                E(WeaponType.Sword,  ElementType.Fire,       12),
                E(WeaponType.Spear,  ElementType.Fire,       13),
                E(WeaponType.Magic,  ElementType.Fire,       13),
                E(WeaponType.Sword,  ElementType.Lightning,  12),
                E(WeaponType.Magic,  ElementType.Lightning,  13),
                E(WeaponType.Sword,  ElementType.Ice,        12),
                E(WeaponType.Spear,  ElementType.Ice,        13),
                E(WeaponType.Magic,  ElementType.Ice,        12),
            },
            BossDropTable = new[] {
                E(WeaponType.Magic,  ElementType.Fire,       25),
                E(WeaponType.Magic,  ElementType.Lightning,  25),
                E(WeaponType.Magic,  ElementType.Ice,        25),
                E(WeaponType.Spear,  ElementType.Ice,        25),
            },
        },
        // ── Tier 8 · Floors 81-90 ─ High element probability, Magic heavy ─────
        new FloorConfig
        {
            MonsterHpMult = 8.0f, MonsterSpeedMult = 2.2f,
            SpawnInterval = 1.0f, MaxActiveEnemies = 22, KillsToSpawnBoss = 30,
            MonsterDropTable = new[] {
                E(WeaponType.Spear,  ElementType.Fire,       10),
                E(WeaponType.Magic,  ElementType.Fire,       15),
                E(WeaponType.Spear,  ElementType.Lightning,  10),
                E(WeaponType.Magic,  ElementType.Lightning,  20),
                E(WeaponType.Spear,  ElementType.Ice,        10),
                E(WeaponType.Magic,  ElementType.Ice,        20),
                E(WeaponType.Magic,  ElementType.None,       15),
            },
            BossDropTable = new[] {
                E(WeaponType.Magic,  ElementType.Fire,       30),
                E(WeaponType.Magic,  ElementType.Lightning,  35),
                E(WeaponType.Magic,  ElementType.Ice,        35),
            },
        },
        // ── Tier 9 · Floors 91-100 ─ Max difficulty, pure high-tier ──────────
        new FloorConfig
        {
            MonsterHpMult = 10.0f, MonsterSpeedMult = 2.5f,
            SpawnInterval =  0.8f, MaxActiveEnemies = 25, KillsToSpawnBoss = 35,
            MonsterDropTable = new[] {
                E(WeaponType.Spear,  ElementType.Fire,        8),
                E(WeaponType.Magic,  ElementType.Fire,       18),
                E(WeaponType.Spear,  ElementType.Lightning,   8),
                E(WeaponType.Magic,  ElementType.Lightning,  22),
                E(WeaponType.Spear,  ElementType.Ice,         8),
                E(WeaponType.Magic,  ElementType.Ice,        22),
                E(WeaponType.Magic,  ElementType.None,       14),
            },
            BossDropTable = new[] {
                E(WeaponType.Magic,  ElementType.Fire,       30),
                E(WeaponType.Magic,  ElementType.Lightning,  35),
                E(WeaponType.Magic,  ElementType.Ice,        35),
            },
        },
    };

    private static WeaponDropEntry E(WeaponType t, ElementType e, int w)
        => new WeaponDropEntry { Type = t, Element = e, Weight = w };
}

} // namespace ProjectSix.Combat
