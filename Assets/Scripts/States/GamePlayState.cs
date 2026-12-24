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
        private readonly PlayerSampleController m_playerSampleController;
        private readonly PlayerMovementController m_playerMovementController;
        private readonly InputActionMap m_actionMap;
        private readonly FollowCamera m_followCamera;
        private readonly PlayerMovementModel m_playerMovementModel;
        private readonly DashController m_playerDashController;
        private readonly StateMachine m_stateMachine;
        private readonly RequestPauseController m_requestPauseController;
        private  PlayerView m_playerView;


        public GamePlayState(
            Transform spawnPoint,
            InputActionMap actionMap, 
            PlayerConfig playerConfig,
            FollowCamera followCamera,
            DashView playerDashView,
            StateMachine stateMachine,
            PlayerView playerView)
        {
            m_actionMap = actionMap;
            m_followCamera = followCamera;
            m_stateMachine = stateMachine;

            m_playerView = Object.Instantiate(playerView,spawnPoint);
            DashModel dashModel = new DashModel(playerConfig);
            InputAction dashInput = actionMap.FindAction(InputActionName.Dash);
            InputAction goPause = actionMap.FindAction(InputActionName.Pause);
            m_playerDashController = new DashController(dashModel, playerDashView, dashInput);


            m_playerMovementModel = new PlayerMovementModel(playerConfig);
            m_playerSampleController = new PlayerSampleController(spawnPoint, m_playerView);
            m_playerMovementController = new PlayerMovementController(m_playerMovementModel,m_playerView.playerMovementView, m_actionMap);
            m_requestPauseController = new RequestPauseController(goPause, GoPause);
        }

        public void Enter()
        {
            m_playerSampleController.Enter();
            m_playerMovementController.Enter();
            m_playerDashController.Enter();
            m_requestPauseController.Enter();
        }

        public void Exit()
        {
            m_playerSampleController.Exit();
            m_playerMovementController.Exit();
            m_playerDashController.Exit();
            m_requestPauseController.Exit();
            
            //Object.Destroy(m_playerView);
            //m_playerView = null;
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
