using UnityEngine;

namespace ProjectSix.Core
{public class LoadingScene : BaseScene
    {
        protected override void Init()
        {
            base.Init();
            
            GameManager.Instance.ChangeState(GameManager.GameState.Loading);

            StartCoroutine(LoadResources());
        }

        private System.Collections.IEnumerator LoadResources()
        {
            // 리소스 로딩 작업을 여기에 추가하세요.
            // 예: AssetBundle 로딩, 씬 전환 준비 등
            // 예시: 2초 동안 로딩 시뮬레이션
            yield return new WaitForSeconds(2f);
            // 로딩이 완료되면 다음 씬으로 전환
            GameManager.Instance.ChangeState(GameManager.GameState.MainMenu);
        }

        public override void Clear()
        {
        }
    }
}