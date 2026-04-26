using UnityEngine;

namespace ProjectSix.Combat
{

/// <summary>
/// Periodically spawns a low-tier item near the player when the player has no active weapon.
/// Ensures the player always has a way to restart the 3-second combo cycle.
/// Runs from game start to end — never stops.
/// </summary>
public class ItemDropper : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ItemPool    m_ItemPool;
    [SerializeField] private PlayerCombo m_PlayerCombo;

    [Header("Drop Settings")]
    [SerializeField] private float m_DropInterval = 3f;
    [SerializeField] private float m_SpawnRadius  = 4f;

    private float m_Timer = 0f;

    /// <summary>Seconds until the next automatic drop. -1 when combo is active (no drop scheduled).</summary>
    public float NextDropIn => (m_PlayerCombo != null && !m_PlayerCombo.IsComboActive)
        ? Mathf.Max(0f, m_DropInterval - m_Timer)
        : -1f;

    // ItemDropper only supplies low-tier weapons — keeps early game pressure alive
    private static readonly WeaponType[] k_DropTable = { WeaponType.Dagger, WeaponType.Sword };

    private void Update()
    {
        m_Timer += Time.deltaTime;

        if (m_Timer >= m_DropInterval)
        {
            m_Timer = 0f;

            if (!m_PlayerCombo.IsComboActive)
                SpawnItemNearPlayer();
        }
    }

    private void SpawnItemNearPlayer()
    {
        if (m_ItemPool == null || m_PlayerCombo == null) return;

        Vector2 randomCircle  = Random.insideUnitCircle * m_SpawnRadius;
        Vector3 spawnPosition = m_PlayerCombo.transform.position
                                + new Vector3(randomCircle.x, 0f, randomCircle.y);

        WeaponType drop = k_DropTable[Random.Range(0, k_DropTable.Length)];
        Item item = m_ItemPool.Get(spawnPosition, Quaternion.identity);
        item.Init(m_ItemPool, drop);
    }
}

} // namespace ProjectSix.Combat
