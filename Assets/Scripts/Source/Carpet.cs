using TopDownSample.Dash;
using TopDownSample.Pause;
using TopDownSample.Player;
using TopDownSample.Projectile;
using TopDownSample.SO;
using TopDownSample.TopDownCamera;
using UnityEngine;

namespace TopDownSample.Source
{
    public class Carpet : MonoBehaviour
    {
        public Camera Camera => m_camera;
        public Transform PlayerSpawnPoint => m_playerSpawnPoint;
        public PlayerView PlayerView => m_playerView;
        public PlayerConfig PlayerConfig =>  m_playerConfig;
        public FollowCamera FollowCamera => m_followCamera;
        public PauseView PauseView => m_pauseView;
        public DashView PlayerDashView => m_playerDashView;
        public WeaponConfig WeaponConfig => m_weaponConfig;
        public ProjectileView ProjectileView => m_projectileView;
        
        [SerializeField] private Camera m_camera;
        [SerializeField] private Transform m_playerSpawnPoint;
        [SerializeField] private PlayerView m_playerView;
        [SerializeField] private PlayerConfig m_playerConfig;
        [SerializeField] private FollowCamera m_followCamera;
        [SerializeField] private PauseView m_pauseView;
        [SerializeField] private DashView m_playerDashView;
        [SerializeField] private WeaponConfig m_weaponConfig;
        [SerializeField] private ProjectileView m_projectileView;
    }
}