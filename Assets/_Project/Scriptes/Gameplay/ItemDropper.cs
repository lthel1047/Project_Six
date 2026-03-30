using UnityEngine;

/// <summary>
/// Periodically spawns a low-tier item near the player when the player has no active weapon.
/// Ensures the player always has a way to restart the 3-second combo cycle.
/// Runs from game start to end — never stops.
/// </summary>
public class ItemDropper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ItemPool m_ItemPool;
    [SerializeField] private PlayerCombo m_PlayerCombo;

    [Header("Drop Settings")]
    [SerializeField] private float m_DropInterval = 3f;   // Seconds between drop attempts
    [SerializeField] private float m_SpawnRadius = 4f;    // Max distance from player to spawn item

    private float m_Timer = 0f;

    private void Update()
    {
        m_Timer += Time.deltaTime;

        if (m_Timer >= m_DropInterval)
        {
            m_Timer = 0f;

            // Only drop when the player has no active weapon
            if (!m_PlayerCombo.IsComboActive)
                SpawnItemNearPlayer();
        }
    }

    /// <summary>
    /// Spawns one item from the pool at a random position near the player.
    /// </summary>
    // ItemDropper only supplies low-tier weapons — keeps early game pressure alive
    private static readonly WeaponType[] k_DropTable = { WeaponType.Dagger, WeaponType.Sword };

    private void SpawnItemNearPlayer()
    {
        if (m_ItemPool == null || m_PlayerCombo == null) return;

        Vector2 randomCircle = Random.insideUnitCircle * m_SpawnRadius;
        Vector3 spawnPosition = m_PlayerCombo.transform.position
                                + new Vector3(randomCircle.x, 0f, randomCircle.y);

        WeaponType drop = k_DropTable[Random.Range(0, k_DropTable.Length)];
        Item item = m_ItemPool.Get(spawnPosition, Quaternion.identity);
        item.Init(m_ItemPool, drop);
    }
}
