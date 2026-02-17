using UnityEngine;

namespace ProjectSix.Core
{
    public class LoadingUI : BaseUI
    {
        private TMPro.TextMeshProUGUI _messageText;
        public override void Init()
        {
            _messageText = GetComponentInChildren<TMPro.TextMeshProUGUI>();
        }

        public void SetMessage(string message)
        {
            if(_messageText != null)
            {
                _messageText.text = message;
            }
        }
    }
}

