using UnityEngine;
using ProjectSix.Combat;

namespace ProjectSix.Core
{

/// <summary>
/// Entry point for the Ingame scene.
/// Starts the enemy spawner and creates the HUD if one isn't already in the scene.
/// </summary>
public class IngameScene : BaseScene
{
    [SerializeField] private EnemySpawner m_EnemySpawner;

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
    }

    /// <summary>
    /// Creates a HUD if none exists in the scene.
    /// Allows Ingame.unity to work without a pre-placed IngameUI component.
    /// </summary>
    private void EnsureHUD()
    {
        if (FindObjectOfType<IngameUI>() != null) return;

        var hudGO = new GameObject("IngameHUD_Auto");
        var hud   = hudGO.AddComponent<IngameUI>();
        hud.Init();
    }

    public override void Clear()
    {
        if (m_EnemySpawner != null)
            m_EnemySpawner.enabled = false;
    }
}

} // namespace ProjectSix.Core
