using Movement;
using States.Interfaces;
using UnityEngine;

namespace Player
{
    public class PlayerSpawnController : IController
    {
        private Transform m_spawnPoint;
        private PlayerMovementView m_playerMovement;
        private PlayerMovementView m_currentPlayerMovement;

        public PlayerSpawnController(PlayerMovementView playerMovementView, Transform spawnPoint)
        {
            m_spawnPoint = spawnPoint;
            m_playerMovement = playerMovementView;
        }
        public void Enter()
        {
            m_currentPlayerMovement = Object.Instantiate(m_playerMovement, m_spawnPoint.position, m_spawnPoint.rotation);
        }

        public void Exit()
        {
            Object.Destroy(m_currentPlayerMovement);  
        }
    }
}