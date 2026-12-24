using TopDownSample.Camera;
using TopDownSample.Dash;
using TopDownSample.Input;
using TopDownSample.Movement;
using TopDownSample.Pause;
using TopDownSample.Player;
using TopDownSample.SO;
using TopDownSample.States;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownSample.Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private InputActionAsset m_inputActionAsset;
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerView m_playerView;
        [SerializeField] private PlayerConfig m_playerConfig;
        [SerializeField] private FollowCamera m_followCamera;
        [SerializeField] private PauseView m_pauseView;
        [SerializeField] private DashView m_playerDashView;


        private StateMachine m_stateMachine;

        private void Awake()
        {
           m_stateMachine = new StateMachine();
           InputActionMap playerActionMap = m_inputActionAsset.FindActionMap(InputActionName.PlayerActionMap);
            InputActionMap uiActionMap = m_inputActionAsset.FindActionMap(InputActionName.UIActionMap);

           m_stateMachine.Register(new GamePlayState(m_playerSpawnPoint, playerActionMap, m_playerConfig,
                m_followCamera, m_playerDashView, m_stateMachine,m_playerView));
            m_stateMachine.Register(new PauseState(m_pauseView, uiActionMap, m_stateMachine));
           m_stateMachine.ChangeState<GamePlayState>();
        }
        
        private void Update()
        {
            m_stateMachine.Update();
        }
        
    }
}
