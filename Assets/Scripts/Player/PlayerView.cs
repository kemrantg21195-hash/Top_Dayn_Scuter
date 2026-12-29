using TopDownSample.Movement;
using UnityEngine;

namespace TopDownSample.Player
{
    public class PlayerView : MonoBehaviour
    {
        public PlayerMovementView playerMovementView => m_playerMovementView;
        public Transform Muzzle => m_muzzle;
        
        [SerializeField] private Transform m_muzzle;
        [SerializeField] private PlayerMovementView m_playerMovementView;
    }
}