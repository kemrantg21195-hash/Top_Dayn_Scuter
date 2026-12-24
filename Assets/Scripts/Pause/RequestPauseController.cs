using System;
using TopDownSample.States.Interfaces;
using UnityEngine.InputSystem;

namespace TopDownSample.Pause
{
    public class RequestPauseController : IController
    {
        private readonly InputAction m_pauseInput;
        private readonly Action m_goPause;

        public RequestPauseController( InputAction pauseInput, Action goPause)
        {
            m_pauseInput = pauseInput;
            m_goPause = goPause;
        }
        public void Enter()
        {
            m_pauseInput.Enable();
            m_pauseInput.performed += PauseInputOnperformed;
        }


        public void Exit()
        {
            m_pauseInput.Disable();
            m_pauseInput.performed -= PauseInputOnperformed;
        }
        private void PauseInputOnperformed(InputAction.CallbackContext obj)
        {
            m_goPause?.Invoke();
        }
    }
}