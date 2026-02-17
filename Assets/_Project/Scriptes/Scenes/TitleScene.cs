using UnityEngine;

namespace ProjectSix.Core
{public class TitleScene : BaseScene
    {
        protected override void Init()
        {
            base.Init();
            CurrentSceneType = SceneType.Title;
        }

        private void Update()
        {
            if(Input.anyKeyDown)
            {
                // 예: 게임 시작 씬으로 전환
                // SceneManager.LoadScene("GameScene");
            }
        }

        public override void Clear()
        {
            // TitleScene에서 필요한 정리 작업을 여기에 추가하세요.
            // 예: UI 요소 제거, 이벤트 리스너 해제 등
        }
    }
}