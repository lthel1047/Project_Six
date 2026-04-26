using UnityEngine;

namespace ProjectSix.Core
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        // Domain Reload off: reset static each play session (RULE-01)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

        private Canvas _rootCanvas;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                _rootCanvas = GetComponent<Canvas>();
            }
            else
            {
                Destroy(gameObject);
            }

            DontDestroyOnLoad(gameObject);
        }

        public T ShowUI<T>(string resourcePath) where T : BaseUI
        {
            var prefab = Resources.Load<T>(resourcePath);
            if (prefab == null)
            {
                Debug.LogError($"UI prefab not found: {resourcePath}");
                return null;
            }

            if(_rootCanvas == null)
            {
                _rootCanvas = FindObjectOfType<Canvas>();
                if(_rootCanvas == null)
                {
                    Debug.LogError("No root canvas found!");
                    return null;
                }
            }

            GameObject uiObject = Instantiate(prefab.gameObject, _rootCanvas.transform);
            T uiComponent = uiObject.GetComponent<T>();
            uiComponent.Init();
            
            return uiComponent;
        }
    }
}


