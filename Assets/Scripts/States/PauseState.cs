using TopDownSample.Input;
using TopDownSample.Pause;
using TopDownSample.States.Interfaces;
using UnityEngine.InputSystem;

namespace TopDownSample.States
{
    public class PauseState : IGameState, IActivate
    {
        private readonly PauseView m_pauseView;
        private readonly InputActionMap m_inputActionMap;
        private readonly StateMachine m_stateMachine;

        private readonly InputAction m_goBackAction;

        public PauseState(PauseView pauseView, InputActionMap inputActionMap, StateMachine stateMachine)
        {
            m_goBackAction = inputActionMap.FindAction(InputActionName.Back);
            m_pauseView = pauseView;
            m_inputActionMap = inputActionMap;
            m_stateMachine = stateMachine;
        }

        public void Enter()
        {
            m_pauseView.ChangeState(true);
        }

        public void Exit()
        {
            m_pauseView.ChangeState(false);
        } 
        
        public void Activate()
        {
            m_inputActionMap.Enable();
            m_goBackAction.performed += OnGoBack;
        }

        public void Deactivate()
        {
            m_inputActionMap.Disable();
            m_goBackAction.performed -= OnGoBack;
        }

        private void OnGoBack(InputAction.CallbackContext obj)
        {
            m_stateMachine.PopState();
        }
    }
}
