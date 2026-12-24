using UnityEngine;

namespace TopDownSample.Pause
{
    public class PauseView : MonoBehaviour
    {
        public void ChangeState(bool isPaused)
        {
            gameObject.SetActive(isPaused);
        }
    }
}