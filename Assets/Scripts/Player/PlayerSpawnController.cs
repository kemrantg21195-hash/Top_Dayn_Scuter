using TopDownSample.Movement;
using TopDownSample.States.Interfaces;
using UnityEngine;
using UnityEngine.AI;

namespace TopDownSample.Player
{
    public class PlayerSpawnController : IController
    {
        private readonly Transform m_spawnPoint;
        private readonly PlayerMovementView m_playerMovement;
        private readonly PlayerMovementModel m_playerMovementModel;

        private PlayerMovementView m_currentPlayerMovement;

        public PlayerSpawnController(
            Transform spawnPoint, 
            PlayerMovementView playerMovement,
            PlayerMovementModel playerMovementModel)
        {
            m_spawnPoint = spawnPoint;
            m_playerMovement = playerMovement;
            m_playerMovementModel = playerMovementModel;
        }

        public void Enter()
        {
            if(NavMesh.SamplePosition(m_spawnPoint.position, out NavMeshHit hit, 1000f, UnityEngine.AI.NavMesh.AllAreas))
            {
                m_currentPlayerMovement = Object.Instantiate(m_playerMovement, hit.position, Quaternion.identity);
                m_playerMovementModel.SetPlayer(m_currentPlayerMovement);
            }
            else
            {
                Debug.LogError("No player spawn point");
            }
        }

        public void Exit()
        {
            Object.Destroy(m_currentPlayerMovement.gameObject);
            m_currentPlayerMovement = null;
        }
    }
}