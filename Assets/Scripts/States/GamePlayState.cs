using UnityEngine;
using UnityEngine.InputSystem;
using States.Interfaces;
using Movement;
using SO;
using Camera;
using Dash;

namespace States
{
    public class GamePlayState : IGameState, IActivate, IUpdatable
    {
        private readonly PlayerSpawnController m_playerSpawnController;
        private readonly PlayerMovementController m_playerMovementController;
        private readonly InputActionMap m_actionMap;
        private readonly FollowCamera m_followCamera;
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly DashController m_playerDashController;


        public GamePlayState(
            Transform spawnPoint,
            PlayerMovementView playerMovement,
            InputActionMap actionMap, 
            PlayerConfig playerConfig,
            FollowCamera followCamera,
            DashView playerDashView)
        {
            m_actionMap = actionMap;
            m_followCamera = followCamera;

            DashModel dashModel = new DashModel(playerConfig);
            InputAction dashInput = actionMap.FindAction("Dash");
            m_playerDashController = new DashController(dashModel, playerDashView, dashInput);


            m_playerMovementModel = new PlayerMovementModel(playerConfig);
            m_playerSpawnController = new PlayerSpawnController(spawnPoint, playerMovement, m_playerMovementModel);
            m_playerMovementController = new PlayerMovementController(m_playerMovementModel, m_actionMap);
        }

        public void Enter()
        {
            m_playerSpawnController.Enter();
            m_playerMovementController.Enter();
            m_playerDashController.Enter();

            m_followCamera.SetTarget(m_playerMovementModel.PlayerMovementView.transform);
            m_playerDashController.SetTarget(m_playerMovementModel.PlayerMovementView);
        }

        public void Exit()
        {
            m_playerSpawnController.Exit();
            m_playerMovementController.Exit();
            m_playerDashController.Exit();
        }
        
        public void Activate()
        {
            m_actionMap.Enable();
        }

        public void Deactivate()
        {
            m_actionMap.Disable();
        }

        public void Update()
        {
            m_playerMovementController.Update();
        }
    }
}
