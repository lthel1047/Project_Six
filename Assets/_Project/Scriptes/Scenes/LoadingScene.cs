using UnityEngine;
using System.Threading.Tasks;

namespace ProjectSix.Core
{
    public class LoadingScene : BaseScene
    {
        protected override void Init()
        {
            base.Init();
            
            GameManager.Instance.ChangeState(GameManager.GameState.Loading);

            StartCoroutine(LoadProcess());
        }

        private System.Collections.IEnumerator LoadProcess()
        {
            var LoadingUI = UIManager.Instance.ShowUI<LoadingUI>("UI/LoadingUI");
            LoadingUI.SetMessage("서버에 연결 중...");

            // 서버 인증
            var loginTask = NetworkManager.Instance.Login();

            while(!loginTask.IsCompleted)
            {
                yield return null; // 로그인 완료까지 대기
            }

            yield return new WaitUntil(() => loginTask.IsCompleted);

            if(loginTask.Result)
            {
                Debug.Log("로그인 성공, 다음 씬으로 이동");
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
            }
            else
            {
                Debug.LogError("로그인 실패, 재시도 또는 오류 처리 필요");
                // 로그인 실패 시 처리 로직 (예: 재시도, 오류 메시지 표시 등)
            }
            
                
            yield break;
        }

        public override void Clear()
        {
        }
    }
}