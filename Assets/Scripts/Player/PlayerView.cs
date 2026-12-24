using TopDownSample.Movement;
using UnityEngine;

namespace TopDownSample.Player
{
    public class PlayerView : MonoBehaviour
    {
        public PlayerMovementView playerMovementView => m_playerMovementView;
        
        [SerializeField] private PlayerMovementView m_playerMovementView;
    }
}