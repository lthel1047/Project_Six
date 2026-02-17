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

        protected virtual void Awake()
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

