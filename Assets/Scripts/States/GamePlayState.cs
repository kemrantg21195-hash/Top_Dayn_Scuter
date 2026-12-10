using Movement;
using Player;
using UnityEngine;

namespace States
{
    public class GamePlayState : IGameStates
    {
        private PlayerSpawnController m_playerSpawnController;
        private readonly PlayerMovementController m_playerMovementController;
        private readonly Transform m_spawnPoint;
        public GamePlayState(
            Transform spawnPoint,
            PlayerMovementView playerMovementView)
        {
            m_spawnPoint =  spawnPoint;
            m_playerSpawnController = new PlayerSpawnController(playerMovementView, spawnPoint);
            var playerMovementModel = new PlayerMovementModel();
            
            m_playerMovementController = new PlayerMovementController(playerMovementView, playerMovementModel);
        }

        public void Enter()
        {
            m_playerSpawnController.Enter();
        }

        public void Exit()
        {
            m_playerSpawnController.Exit();
        }
    }
}