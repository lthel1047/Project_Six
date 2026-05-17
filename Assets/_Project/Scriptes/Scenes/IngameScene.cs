using UnityEngine;
using ProjectSix.Combat;

namespace ProjectSix.Core
{

/// <summary>
/// Entry point for the Ingame scene.
/// Starts the enemy spawner, creates the HUD, and wires up the game-over trigger.
/// </summary>
public class IngameScene : BaseScene
{
    [SerializeField] private EnemySpawner m_EnemySpawner;

    // Cached reference so we can unsubscribe cleanly on Clear().
    private PlayerCombo m_PlayerCombo;

    protected override void Init()
    {
        base.Init();
        CurrentSceneType = SceneType.Game;

        GameManager.Instance.ChangeState(GameManager.GameState.Playing);

        if (m_EnemySpawner != null)
            m_EnemySpawner.enabled = true;
        else
            Debug.LogWarning("IngameScene: EnemySpawner reference missing — spawning disabled.");

        EnsureHUD();
        WireGameOver();
    }

    /// <summary>
    /// Subscribes to PlayerCombo.OnChainExpired so that timer expiry triggers
    /// GameOverHandler.TriggerDeath() — "you have forgotten everything".
    /// </summary>
    private void WireGameOver()
    {
        m_PlayerCombo = FindObjectOfType<PlayerCombo>();
        if (m_PlayerCombo == null)
        {
            Debug.LogWarning("IngameScene: PlayerCombo not found — game-over trigger inactive.");
            return;
        }
        m_PlayerCombo.OnChainExpired += HandleChainExpired;
    }

    private void HandleChainExpired()
    {
        GameOverHandler.Instance?.TriggerDeath();
    }

    /// <summary>
    /// Creates a HUD if none exists in the scene.
    /// Allows Ingame.unity to work without a pre-placed IngameUI component.
    /// </summary>
    private void EnsureHUD()
    {
        var hud = FindObjectOfType<IngameUI>();

        if (hud == null)
        {
            var hudGO = new GameObject("IngameHUD_Auto");
            hud = hudGO.AddComponent<IngameUI>();
#if UNITY_EDITOR
            hudGO.AddComponent<DebugCheats>();
#endif
        }

        // Always call Init — guard inside prevents double-execution.
        hud.Init();
    }

    public override void Clear()
    {
        if (m_EnemySpawner != null)
            m_EnemySpawner.enabled = false;

        // Unsubscribe to avoid duplicate triggers if Clear is called before scene unload.
        if (m_PlayerCombo != null)
            m_PlayerCombo.OnChainExpired -= HandleChainExpired;
    }
}

} // namespace ProjectSix.Core
