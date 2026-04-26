using ProjectSix.Core;
using UnityEngine;

namespace ProjectSix.Core
{
    public class MainMenuUI : BaseUI
    {
        public override void Init()
        {
            // Main menu UI init
        }

        public void SetUserInfo(string userName)
        {
            // Set user info
            Debug.Log($"User Info Set: {userName}");
        }
    }
}

