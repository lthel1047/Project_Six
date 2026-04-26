using UnityEngine;

namespace ProjectSix.Core
{
    public abstract class BaseScene : MonoBehaviour
    {
        public enum SceneType
        {
            None,
            Title,
            Lobby,
            Game,
        }

        public SceneType CurrentSceneType { get; protected set; } = SceneType.None;

        // Start() runs after ALL Awake() calls complete — guarantees GameManager.Instance is set.
        protected virtual void Start()
        {
            Init();
        }

        protected virtual void Init()
        {
            if( GameManager.Instance == null )
            {
                Debug.LogError("GameManager instance not found in the scene.");
                return;
            }
        }

        public abstract void Clear();
    }
}

