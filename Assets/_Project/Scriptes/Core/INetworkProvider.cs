using System.Threading.Tasks;

namespace ProjectSix.Core
{
    public interface INetworkProvider
    {
        Task<bool> AuthenticateAsync();               // login / auth
        Task<T>    LoadUserDataAsync<T>(string key);  // data load
        Task<bool> SaveUserDataAsync<T>(string key, T data); // data save
    }
}