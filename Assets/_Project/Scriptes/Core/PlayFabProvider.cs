using UnityEngine;
using System.Threading.Tasks;
using PlayFab;

namespace ProjectSix.Core
{
    public class PlayFabProvider : INetworkProvider
    {
        public async Task<bool> AuthenticateAsync()
        {
            var tcs = new TaskCompletionSource<bool>();
            // PlayFab login / auth
            var request = new PlayFab.ClientModels.LoginWithCustomIDRequest
            {
                CustomId = SystemInfo.deviceUniqueIdentifier,
                CreateAccount = true
            };

            PlayFabClientAPI.LoginWithCustomID(request, result =>
            {
                Debug.Log("PlayFab login successful");
                tcs.SetResult(true);
            }, error =>
            {
                Debug.LogError($"PlayFab login failed: {error.GenerateErrorReport()}");
                tcs.SetResult(false);
            });

            return await tcs.Task;
        }

        public async Task<T> LoadUserDataAsync<T>(string key)
        {
            await Task.Yield(); // required to satisfy async signature
            return default;

        }
        public async Task<bool> SaveUserDataAsync<T>(string key, T data)
        {
            await Task.Yield(); // required to satisfy async signature
            return true;
        }

    }
}

 