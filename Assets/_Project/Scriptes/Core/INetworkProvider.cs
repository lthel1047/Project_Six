using System.Threading.Tasks;

namespace ProjectSix.Core
{
    public interface INetworkProvider
    {
        Task<bool> AuthenticateAsync(); // 로그인/인증
        Task<T> LoadUserDataAsync<T>(string key); // 데이터 로드
        Task<bool> SaveUserDataAsync<T>(string key, T data); // 데이터 저장
    }
}