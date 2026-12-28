using TopDownSample.Movement;
using TopDownSample.States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace TopDownSample.Aim
{
    public class PlayerAimController : IController, ITickable
    {
        private readonly PlayerMovementView m_movementView;
        private readonly InputAction m_aimaction;

        public PlayerAimController(PlayerMovementView movementView, InputAction aimaction)
        {
            m_movementView = movementView;
            m_aimaction = aimaction;
        }

        public void Enter()
        {
            
        }

        public void Exit()
        {
         
        }

        // ReSharper disable Unity.PerformanceAnalysis
        public void Tick()
        {
            var aim = m_aimaction.ReadValue<Vector2>();
            Debug.Log(aim);
            m_movementView.LookAt(new Vector3(aim.x, 0, aim.y));
        }
    }
}