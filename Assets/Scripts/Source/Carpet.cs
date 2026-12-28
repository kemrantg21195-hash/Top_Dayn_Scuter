using TopDownSample.Camera;
using TopDownSample.Dash;
using TopDownSample.Pause;
using TopDownSample.Player;
using TopDownSample.SO;
using UnityEngine;

namespace TopDownSample.Source
{
    public class Carpet : MonoBehaviour
    {
        public Transform PlayerSpawnPoint => m_playerSpawnPoint;
        public PlayerView PlayerView => m_playerView;
        public PlayerConfig PlayerConfig =>  m_playerConfig;
        public FollowCamera FollowCamera => m_followCamera;
        public PauseView PauseView => m_pauseView;
        public DashView PlayerDashView => m_playerDashView;
        
       
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerView m_playerView;
        [SerializeField] private PlayerConfig m_playerConfig;
        [SerializeField] private FollowCamera m_followCamera;
        [SerializeField] private PauseView m_pauseView;
        [SerializeField] private DashView m_playerDashView;
    }
}