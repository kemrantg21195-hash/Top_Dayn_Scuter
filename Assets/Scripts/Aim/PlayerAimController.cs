using TopDownSample.Movement;
using TopDownSample.States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace TopDownSample.Aim
{
    public class PlayerAimController : IController, ITickable
    {
        private readonly Camera m_camera;
        private readonly PlayerMovementView m_movementView;
        private readonly InputAction m_aimAtion;
        private readonly PlayerAimModel m_playerAimModel;

        public PlayerAimController(
            Camera camera,
            PlayerMovementView movementView, 
            InputAction aimAtion,
            PlayerAimModel playerAimModel)
        {
            m_camera = camera;
            m_movementView = movementView;
            m_aimAtion = aimAtion;
            m_playerAimModel = playerAimModel;
        }

        public void Enter()
        {
            m_aimAtion.performed += ApplicationOnperformed;
        }
        
        public void Exit()
        {
            m_aimAtion.performed -= ApplicationOnperformed;
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void Tick()
        {
            m_movementView.LookAt(m_playerAimModel.Direction);
        }
        private void ApplicationOnperformed(InputAction.CallbackContext context)
        {
            Vector3 cursorPoint = GetCursotPoint(context.ReadValue<Vector2>());
            m_playerAimModel.SetOffSet(cursorPoint - m_movementView.Position);
        }

        private Vector3 GetCursotPoint(Vector2 position)
        {
            Ray ray = m_camera.ScreenPointToRay(position);
            float distance = (m_movementView.transform.position.y - ray.origin.y + ray.direction.y) / ray.direction.y;
            return ray.GetPoint(distance);
        }
    }
}