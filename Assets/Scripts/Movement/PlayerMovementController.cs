using TopDownSample.Input;
using TopDownSample.States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownSample.Movement
{
    public class PlayerMovementController : IController, ITickable
    {
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly InputAction m_moveAction;

        private readonly PlayerMovementView m_playerMovementView;

        public PlayerMovementController(
            PlayerMovementModel playerMovementModel,
            PlayerMovementView  playerMovementView,
            InputActionMap inputActionMap)
        {
            m_playerMovementModel = playerMovementModel;
            m_playerMovementView  = playerMovementView;
            
            m_moveAction = inputActionMap.FindAction(InputActionName.Move);
        }

        public void Enter()
        {
        }

        private void PlayerMove()
        {
            Vector2 move = m_moveAction.ReadValue<Vector2>();

            if(move == Vector2.zero)
            {
                return;
            }

            Debug.Log(move);
            Vector3 movement = m_playerMovementModel.GetOffset(new Vector3(move.x, 0, move.y));
            m_playerMovementView.Move(movement);
        }

        public void Exit()
        {
        }

    
        // ReSharper disable Unity.PerformanceAnalysis
        public void Tick()
        {
            PlayerMove();
        }
    }
}