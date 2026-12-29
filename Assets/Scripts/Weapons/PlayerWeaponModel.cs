using TopDownSample.Projectile;
using TopDownSample.SO;
using UnityEngine;

namespace TopDownSample.Weapons
{
    public class PlayerWeaponModel
    {
        public bool CanShoot => m_cooldown <= 0f;
        
        private readonly WeaponConfig m_weaponConfig;
        private float m_cooldown;
        
        public PlayerWeaponModel( WeaponConfig weaponConfig)
        {
            m_weaponConfig = weaponConfig;
        }

        public void Shoot()
        {
            m_cooldown = m_weaponConfig.Cooldown;
        }

        public void InitProjectTile(ProjectileView projectileView)
        {
            projectileView.Init(
                m_weaponConfig.AtackDistance,
                m_weaponConfig.Speed, 
                m_weaponConfig.Damage);
        }

        public void Update()
        {
            if (m_cooldown > 0f)
            {
                m_cooldown -= Time.deltaTime;
            }
        }
    }
}