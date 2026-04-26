using UnityEngine;
using System.Threading.Tasks;

namespace ProjectSix.Core
{
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instance = null;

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

            // Initialize network provider (defaults to PlayFabProvider; swap as needed)
            _networkProvider = GetComponent<INetworkProvider>();
            if (_networkProvider == null)
            {
                Debug.LogError("No INetworkProvider component found!");
            }

            _networkProvider = new PlayFabProvider();
        }

        public async Task<bool> Login()
        {
            return await _networkProvider.AuthenticateAsync();
        }
    }

}
