using UnityEngine;

namespace ProjectSix.Core
{
    public class LobbyUI : BaseUI
    {
        public override void Init()
        {
            // 로비 UI 초기화
        }

        public void SetUserInfor(string userName)
        {
            // 사용자 정보 설정
            Debug.Log($"User Info Set: {userName}");
        }
    }
}
