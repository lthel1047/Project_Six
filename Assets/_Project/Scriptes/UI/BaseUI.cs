using UnityEngine;

namespace ProjectSix.Core
{
    // Base class for all UI panels — inherit to implement open/close/data-bind logic.
    public abstract class BaseUI : MonoBehaviour
    {
        public abstract void Init();
        public virtual void Clear()
        {
            Destroy(gameObject);
        }
    }
}
