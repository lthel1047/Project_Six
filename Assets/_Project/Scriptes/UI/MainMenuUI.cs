using ProjectSix.Core;
using UnityEngine;

namespace ProjectSix.Core
{
    public class MainMenuUI : BaseUI
    {
        public override void Init()
        {
            // 메인 메뉴 UI 초기화
        }

        public void SetUserInfo(string userName)
        {
            // 사용자 정보 설정
            Debug.Log($"User Info Set: {userName}");
        }
    }
}

