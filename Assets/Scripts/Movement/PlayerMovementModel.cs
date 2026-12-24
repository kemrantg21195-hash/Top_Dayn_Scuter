using TopDownSample.SO;
using UnityEngine;

namespace TopDownSample.Movement
{
    public class PlayerMovementModel
    {
        private readonly PlayerConfig m_playerConfig;

        public PlayerMovementModel(PlayerConfig playerConfig)
        {
            m_playerConfig = playerConfig;
        }
        
        public Vector3 GetOffset(Vector3 direction)
        {

            return direction * (m_playerConfig.Speed * Time.deltaTime);
        }
    }
}