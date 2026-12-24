using TopDownSample.Camera;
using TopDownSample.Dash;
using TopDownSample.Input;
using TopDownSample.Movement;
using TopDownSample.Pause;
using TopDownSample.Player;
using TopDownSample.SO;
using TopDownSample.States.Interfaces;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownSample.States
{
    public class GamePlayState : IGameState, IActivate, IUpdatable
    {
        private readonly PlayerSpawnController m_playerSpawnController;
        private readonly PlayerMovementController m_playerMovementController;
        private readonly InputActionMap m_actionMap;
        private readonly FollowCamera m_followCamera;
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly DashController m_playerDashController;
        private readonly StateMachine m_stateMachine;
        private readonly RequestPauseController m_requestPauseController;


        public GamePlayState(
            Transform spawnPoint,
            PlayerMovementView playerMovement,
            InputActionMap actionMap, 
            PlayerConfig playerConfig,
            FollowCamera followCamera,
            DashView playerDashView,
            StateMachine stateMachine)
        {
            m_actionMap = actionMap;
            m_followCamera = followCamera;
            m_stateMachine = stateMachine;
            

            DashModel dashModel = new DashModel(playerConfig);
            InputAction dashInput = actionMap.FindAction(InputActionName.Dash);
            InputAction goPause = actionMap.FindAction(InputActionName.Pause);
            m_playerDashController = new DashController(dashModel, playerDashView, dashInput);


            m_playerMovementModel = new PlayerMovementModel(playerConfig);
            m_playerSpawnController = new PlayerSpawnController(spawnPoint, playerMovement, m_playerMovementModel);
            m_playerMovementController = new PlayerMovementController(m_playerMovementModel, m_actionMap);
            m_requestPauseController = new RequestPauseController(goPause, GoPause);
        }

        public void Enter()
        {
            m_playerSpawnController.Enter();
            m_playerMovementController.Enter();
            m_playerDashController.Enter();
            m_requestPauseController.Enter();

            m_followCamera.SetTarget(m_playerMovementModel.PlayerMovementView.transform);
            m_playerDashController.SetTarget(m_playerMovementModel.PlayerMovementView);
        }

        public void Exit()
        {
            m_playerSpawnController.Exit();
            m_playerMovementController.Exit();
            m_playerDashController.Exit();
            m_requestPauseController.Exit();
        }
        
        public void Activate()
        {
            m_actionMap.Enable();
            Application.focusChanged += ApplicationOnfocusChanged;
        }


        public void Deactivate()
        {
            m_actionMap.Disable();
            Application.focusChanged -= ApplicationOnfocusChanged;
        }

        public void Update()
        {
            m_playerMovementController.Update();
        }
        private void ApplicationOnfocusChanged(bool isFocused)
        {
            if (!isFocused)
            {
                GoPause();
            }
        }

        private void GoPause()
        { 
            m_stateMachine.PushState<PauseState>();
        }
    }
}
