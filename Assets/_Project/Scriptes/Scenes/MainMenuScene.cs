using PlayFab.MultiplayerModels;
using UnityEngine;


namespace ProjectSix.Core
{
    public class MainMenuScene : BaseScene
    {
        protected override void Init()
        {
            base.Init();
            var mainMenuUI = UIManager.Instance.ShowUI<MainMenuUI>("UI/MainMenuUI");
            mainMenuUI.SetUserInfo("Project Six - Player");
            GameManager.Instance.ChangeState(GameManager.GameState.MainMenu);
        }

        public override void Clear()
        {
        }
    }

}
