using TopDownSample.Movement;
using TopDownSample.States.Interfaces;
using UnityEngine.InputSystem;

namespace TopDownSample.Dash
{
    public class DashController : IController
    {
        private readonly DashModel m_model;
        private readonly DashView m_view;
        private readonly InputAction m_dashInput;
        private PlayerMovementView m_playerMovementView;

        public DashController(
            DashModel model, 
            DashView view, 
            InputAction dashInput)
        {
            m_model = model;
            m_view = view;
            m_dashInput = dashInput;
        }

        public void Enter()
        {
            m_dashInput.Enable();
            m_dashInput.performed += OnDashPerformed;
        }

        public void Exit()
        {
            m_dashInput.Disable();
            m_dashInput.performed -= OnDashPerformed;
        }

        public void SetTarget(PlayerMovementView playerMovementView)
        {
            m_playerMovementView = playerMovementView;
        }

        private void OnDashPerformed(InputAction.CallbackContext obj)
        {
            var test = DashTargetHelper.FindEnd(m_playerMovementView.transform.position, m_playerMovementView.transform.forward, m_model.DashDistance);
            m_playerMovementView.Wrap(test);
        }
    }
}