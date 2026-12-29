using TopDownSample.Aim;
using TopDownSample.Dash;
using TopDownSample.Input;
using TopDownSample.Movement;
using TopDownSample.Pause;
using TopDownSample.Player;
using TopDownSample.Projectile;
using TopDownSample.SO;
using TopDownSample.Source;
using TopDownSample.States.Interfaces;
using TopDownSample.TopDownCamera;
using TopDownSample.Weapons;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownSample.States
{
    public class GamePlayState : IGameState, IActivate, IUpdatable
    {
        
        private readonly InputActionMap m_actionMap;
        private readonly StateMachine m_stateMachine;
        private readonly ControllerGroup m_controllerGroup;
        
        private  PlayerView m_playerView;


        public GamePlayState(
            Transform spawnPoint,
            InputActionMap actionMap, 
            PlayerConfig playerConfig,
            FollowCamera followCamera,
            DashView playerDashView,
            StateMachine stateMachine,
            PlayerView playerView,
            Camera camera,
            WeaponConfig weaponConfig,
            ProjectileView projectileView)
        {
            m_actionMap = actionMap;
            m_stateMachine = stateMachine;
            m_controllerGroup = new ControllerGroup();

            m_playerView = Object.Instantiate(playerView,spawnPoint);
            followCamera.SetTarget(m_playerView.transform);
            DashModel dashModel = new DashModel(playerConfig);
            InputAction dashInput = actionMap.FindAction(InputActionName.Dash);
            InputAction goPause = actionMap.FindAction(InputActionName.Pause);
            InputAction aim = actionMap.FindAction(InputActionName.Aim);
            InputAction fire = actionMap.FindAction(InputActionName.Fire);


            PlayerMovementView playerMovementView = m_playerView.playerMovementView;
            PlayerAimModel playerAimModel = new PlayerAimModel();
            PlayerMovementModel playerMovementModel =  new PlayerMovementModel(playerConfig);
            PlayerWeaponModel playerWeaponModel = new PlayerWeaponModel( weaponConfig);
            
            m_controllerGroup.Add(new DashController(dashModel, playerDashView, dashInput, playerMovementView));
            m_controllerGroup.Add(new PlayerSampleController(spawnPoint, m_playerView));
            m_controllerGroup.Add(new PlayerMovementController(playerMovementModel,playerMovementView, m_actionMap));
            m_controllerGroup.Add(new RequestPauseController(goPause, GoPause));
            m_controllerGroup.Add(new PlayerAimController(camera,playerMovementView, aim, playerAimModel));
            m_controllerGroup.Add(new PlayerWeaponsController(fire, playerWeaponModel, projectileView,
                m_playerView.Muzzle,
                playerAimModel));
            
        }

        public void Enter()
        {
            m_controllerGroup.Enter();
        }

        public void Exit()
        {
           m_controllerGroup.Exit();
            
            //Object.Destroy(m_playerView);
            //m_playerView = null;
        }
        
        public void Activate()
        {
            m_actionMap.Enable();
            //Application.focusChanged += ApplicationOnfocusChanged;
        }


        public void Deactivate()
        {
            m_actionMap.Disable();
            //Application.focusChanged -= ApplicationOnfocusChanged;
        }

        public void Update()
        {
            m_controllerGroup.Tick();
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
