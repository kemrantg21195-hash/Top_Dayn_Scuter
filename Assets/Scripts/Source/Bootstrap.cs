using System;
using Movement;
using States;
using UnityEngine;

namespace Source
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerMovementView m_playerMovementView;
        
        private StateMachine m_stateMachine;

        private void Awake()
        {
            m_stateMachine = new StateMachine();
            
            m_stateMachine.RegisterState(new GamePlayState(m_playerSpawnPoint,m_playerMovementView));
            
            m_stateMachine.ChangeState<GamePlayState>();
        }
    }
}