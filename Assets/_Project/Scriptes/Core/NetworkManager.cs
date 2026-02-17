using UnityEngine;
using System.Threading.Tasks;

namespace ProjectSix.Core
{
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }
        private INetworkProvider _networkProvider;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 네트워크 제공자 초기화 (예: PlayFabProvider)
            _networkProvider = GetComponent<INetworkProvider>();
            if (_networkProvider == null)
            {
                Debug.LogError("네트워크 제공자가 없습니다!");
            }

            _networkProvider = new PlayFabProvider(); // 예시로 PlayFabProvider를 사용, 필요에 따라 다른 제공자로 교체 가능
        }

        public async Task<bool> Login()
        {
            return await _networkProvider.AuthenticateAsync();
        }
    }

}
