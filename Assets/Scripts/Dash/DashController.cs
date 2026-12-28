using TopDownSample.Movement;
using TopDownSample.States.Interfaces;
using UnityEngine;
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
            InputAction dashInput,
            PlayerMovementView playerMovementView)
        {
            m_model = model;
            m_view = view;
            m_dashInput = dashInput;
            m_playerMovementView = playerMovementView;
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

        private void OnDashPerformed(InputAction.CallbackContext obj)
        {
            Vector3 fingEnd = DashTargetHelper.FindEnd(m_playerMovementView.transform.position, 
                m_playerMovementView.transform.forward, m_model.DashDistance);
            m_playerMovementView.Wrap(fingEnd);
        }
    }
}