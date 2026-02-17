using UnityEngine;

namespace ProjectSix.Core
{
    // 모든 UI는 BaseUI를 상속받아 구현
    // 열기, 닫기, 데이터 추가 등 UI 관련 공통 기능을 여기에 구현
    public abstract class BaseUI : MonoBehaviour
    {
        public abstract void Init();
        public virtual void Clear()
        {
            Destroy(gameObject);
        }
    }
}
