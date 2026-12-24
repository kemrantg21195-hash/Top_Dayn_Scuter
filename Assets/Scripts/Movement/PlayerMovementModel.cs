using TopDownSample.SO;
using UnityEngine;

namespace TopDownSample.Movement
{
    public class PlayerMovementModel
    {
        public PlayerMovementView PlayerMovementView => m_playerMovementView;

        private readonly PlayerConfig m_playerConfig;
        private PlayerMovementView m_playerMovementView;

        public PlayerMovementModel(PlayerConfig playerConfig)
        {
            m_playerConfig = playerConfig;
        }

        public void SetPlayer(PlayerMovementView playerMovementView)
        {
            m_playerMovementView = playerMovementView;
        }

        public PlayerMovementView GetPlayer()
        {
            return m_playerMovementView;
        }

        public Vector3 GetOffset(Vector3 direction)
        {

            return direction * (m_playerConfig.Speed * Time.deltaTime);
        }
    }
}