using SO;
using Dash;
using Pause;
using States;
using Camera;
using Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private InputActionAsset m_inputActionAsset;
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerMovementView m_playerMovement;
        [SerializeField] private PlayerConfig m_playerConfig;
        [SerializeField] private FollowCamera m_followCamera;
        [SerializeField] private PauseView m_pauseView;
        [SerializeField] private DashView m_playerDashView;


        private StateMachine m_stateMachine;

        private void Awake()
        {
           m_stateMachine = new StateMachine();
           InputActionMap playerActionMap = m_inputActionAsset.FindActionMap("Player");
            InputActionMap uiActionMap = m_inputActionAsset.FindActionMap("UI");

           m_stateMachine.Register(new GamePlayState(m_playerSpawnPoint, m_playerMovement, playerActionMap, m_playerConfig,
                m_followCamera, m_playerDashView));
            m_stateMachine.Register(new PauseState(m_pauseView, uiActionMap, m_stateMachine));
           m_stateMachine.ChangeState<GamePlayState>();
        }

        private void Start()
        {
            Application.focusChanged += GoPause;
        }

        private void OnDestroy()
        {
            Application.focusChanged -= GoPause;
        }

        private void Update()
        {
            m_stateMachine.Update();
        }

        private void GoPause(bool isFocused)
        {
            if(!isFocused)
            {
                m_stateMachine.PushState<PauseState>();
            }
        }
    }
}
