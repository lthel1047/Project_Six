using UnityEngine;

namespace ProjectSix.Core
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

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
                Debug.LogError($"UI 프리팹을 찾을 수 없습니다: {resourcePath}");
                return null;
            }

            if(_rootCanvas == null)
            {
                _rootCanvas = FindObjectOfType<Canvas>();
                if(_rootCanvas == null)
                {
                    Debug.LogError("루트 캔버스가 없습니다!");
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


