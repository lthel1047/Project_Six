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
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene");
            }
        }

        public override void Clear()
        {

        }
    }
}