using UnityEngine;

namespace ProjectSix.Core
{
    public class LobbyUI : BaseUI
    {
        public override void Init()
        {
            // Lobby UI init
        }

        public void SetUserInfor(string userName)
        {
            // Set user info
            Debug.Log($"User Info Set: {userName}");
        }
    }
}
