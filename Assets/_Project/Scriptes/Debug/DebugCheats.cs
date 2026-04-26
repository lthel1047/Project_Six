using UnityEngine;
using ProjectSix.Combat;

namespace ProjectSix.Core
{

/// <summary>
/// In-game cheat shortcuts for prototype testing.
/// Auto-binds to scene objects via FindObjectOfType.
/// Attach to any GameObject in Ingame.unity (IngameScene.EnsureHUD creates it automatically).
///
///   F1  — Kill all active enemies
///   F2  — Force boss phase immediately
///   F3  — Add ×5 combo chain
///   F4  — Drop random weapon near player
///   F5  — Advance to next floor (FloorManager)
///   F6  — Toggle God Mode (timer frozen at 3s)
///   F7  — Equip Magic weapon instantly
/// </summary>
public class DebugCheats : MonoBehaviour
{
    private PlayerCombo  m_Combo;
    private PlayerAttack m_Attack;
    private EnemySpawner m_Spawner;
    private ItemPool     m_ItemPool;

    private void Start()
    {
        m_Combo    = FindObjectOfType<PlayerCombo>();
        m_Attack   = FindObjectOfType<PlayerAttack>();
        m_Spawner  = FindObjectOfType<EnemySpawner>();
        m_ItemPool = FindObjectOfType<ItemPool>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1)) CheatKillAll();
        if (Input.GetKeyDown(KeyCode.F2)) CheatForceBoss();
        if (Input.GetKeyDown(KeyCode.F3)) CheatAddCombo();
        if (Input.GetKeyDown(KeyCode.F4)) CheatDropItem();
        if (Input.GetKeyDown(KeyCode.F5)) CheatNextFloor();
        if (Input.GetKeyDown(KeyCode.F6)) CheatToggleGodMode();
        if (Input.GetKeyDown(KeyCode.F7)) CheatMaxWeapon();
    }

    // ── Cheat Implementations ──────────────────────────────────────────────────

    /// <summary>F1 — Instantly kill every active enemy in the scene.</summary>
    private void CheatKillAll()
    {
        var enemies = FindObjectsOfType<EnemyBase>();
        foreach (var e in enemies)
            e.TakeDamage(99999);
        Debug.Log($"[Cheat] Killed {enemies.Length} enemies.");
    }

    /// <summary>F2 — Jump straight to boss phase.</summary>
    private void CheatForceBoss()
    {
        if (m_Spawner == null) { Debug.LogWarning("[Cheat] EnemySpawner not found."); return; }
        m_Spawner.ForceBossPhase();
        Debug.Log("[Cheat] Boss phase forced.");
    }

    /// <summary>F3 — Grant 5 chain stacks.</summary>
    private void CheatAddCombo()
    {
        if (m_Combo == null) { Debug.LogWarning("[Cheat] PlayerCombo not found."); return; }
        for (int i = 0; i < 5; i++) m_Combo.AcquireChain();
        Debug.Log("[Cheat] +5 chain added.");
    }

    /// <summary>F4 — Spawn a random weapon item next to the player.</summary>
    private void CheatDropItem()
    {
        if (m_ItemPool == null || m_Combo == null)
        {
            Debug.LogWarning("[Cheat] ItemPool or PlayerCombo not found.");
            return;
        }

        Vector3 spawnPos = m_Combo.transform.position + new Vector3(1.5f, 0f, 0f);

        // Pick from current floor table or fall back to Sword
        (WeaponType type, ElementType element) = FloorManager.Instance != null
            ? FloorManager.Instance.PickMonsterDrop()
            : (WeaponType.Sword, ElementType.None);

        Item item = m_ItemPool.Get(spawnPos, Quaternion.identity);
        item.Init(m_ItemPool, type, element);
        Debug.Log($"[Cheat] Dropped {type} / {element}.");
    }

    /// <summary>F5 — Advance one floor in FloorManager.</summary>
    private void CheatNextFloor()
    {
        if (FloorManager.Instance == null) { Debug.LogWarning("[Cheat] FloorManager not found."); return; }
        FloorManager.Instance.AdvanceFloor();
        Debug.Log($"[Cheat] Advanced to floor {FloorManager.Instance.CurrentFloor}.");
    }

    /// <summary>F6 — Toggle God Mode (timer stays at 3s).</summary>
    private void CheatToggleGodMode()
    {
        if (m_Combo == null) { Debug.LogWarning("[Cheat] PlayerCombo not found."); return; }
        m_Combo.GodMode = !m_Combo.GodMode;
        Debug.Log($"[Cheat] God Mode {(m_Combo.GodMode ? "ON" : "OFF")}.");
    }

    /// <summary>F7 — Instantly equip Magic weapon at ×2 stats.</summary>
    private void CheatMaxWeapon()
    {
        if (m_Attack == null) { Debug.LogWarning("[Cheat] PlayerAttack not found."); return; }
        if (m_Combo  != null && !m_Combo.IsComboActive) m_Combo.AcquireChain();
        m_Attack.EquipWeapon(WeaponType.Magic, damageMult: 2f, radiusMult: 2f, rateMult: 2f);
        Debug.Log("[Cheat] Magic ×2 equipped.");
    }
}

} // namespace ProjectSix.Core
