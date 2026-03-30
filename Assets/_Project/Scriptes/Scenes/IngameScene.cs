using UnityEngine;

namespace ProjectSix.Core
{
    /// <summary>
    /// Entry point for the Ingame scene.
    /// Transitions the game state to Playing and activates the enemy spawner.
    /// Follows the BaseScene pattern established by LoadingScene and MainMenuScene.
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
                Debug.LogError("IngameScene: EnemySpawner reference is missing.");
        }

        public override void Clear()
        {
            if (m_EnemySpawner != null)
                m_EnemySpawner.enabled = false;
        }
    }
}
