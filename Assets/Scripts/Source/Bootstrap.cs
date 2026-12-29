using TopDownSample.Input;
using TopDownSample.States;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownSample.Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private InputActionAsset m_inputActionAsset;
        [SerializeField] private Carpet m_carpet;


        private StateMachine m_stateMachine;

        private void Awake()
        {
           m_stateMachine = new StateMachine();
           InputActionMap playerActionMap = m_inputActionAsset.FindActionMap(InputActionName.PlayerActionMap);
           InputActionMap uiActionMap = m_inputActionAsset.FindActionMap(InputActionName.UIActionMap);

           m_stateMachine.Register(new GamePlayState(
               m_carpet.PlayerSpawnPoint,
               playerActionMap, m_carpet.PlayerConfig,
               m_carpet.FollowCamera,
               m_carpet.PlayerDashView, 
               m_stateMachine,m_carpet.PlayerView,
               m_carpet.Camera, 
               m_carpet.WeaponConfig,
               m_carpet.ProjectileView));
           
           m_stateMachine.Register(new PauseState(
               m_carpet.PauseView, uiActionMap, m_stateMachine));
            
           m_stateMachine.ChangeState<GamePlayState>();
        }
        
        private void Update()
        {
            m_stateMachine.Update();
        }
        
    }
}
