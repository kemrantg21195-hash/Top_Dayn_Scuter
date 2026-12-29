using System.Collections.Generic;
using NUnit.Framework;
using TopDownSample.Aim;
using TopDownSample.Projectile;
using TopDownSample.SO;
using TopDownSample.States.Interfaces;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TopDownSample.Weapons
{
    public class PlayerWeaponsController : IController, ITickable
    {
        private readonly InputAction m_fireAction;
        private readonly PlayerWeaponModel m_playerWeaponModel;
        private readonly ProjectileView m_projectileView;
        private readonly Transform m_muzzleTransform;
        private readonly PlayerWeaponView m_playerWeaponView;
        private readonly PlayerAimModel m_playerAimModel;

        private List<ProjectileView> m_projectiles;
        public PlayerWeaponsController(
            InputAction fireAction,
            PlayerWeaponModel playerWeaponModel,
            ProjectileView projectileView,
            Transform muzzleTransform,
            PlayerAimModel playerAimModel)
        {
            m_fireAction = fireAction;
            m_playerWeaponModel = playerWeaponModel;
            m_projectileView = projectileView;
            m_muzzleTransform = muzzleTransform;
            m_playerAimModel = playerAimModel;
        }

        public void Enter()
        {
            m_projectiles = new List<ProjectileView>(256);
        }


        public void Exit()
        {
            ClearProjectiles();
        }

        public void Tick()
        {
            if (m_fireAction.IsPressed())
            {
                if (TryShoot())
                {
                    CreateAndInitProjectile();
                }
            }
            

            m_playerWeaponModel.Update();

            MoveProjctile();
        }

        

        private void CreateAndInitProjectile()
        {
            var projectile = Object.Instantiate(m_projectileView, m_muzzleTransform.position, 
                Quaternion.LookRotation(m_playerAimModel.Direction)); 
            m_playerWeaponModel.InitProjectTile(projectile);
            m_projectiles.Add(projectile);
        }

        private bool TryShoot()
        {
            if (!m_playerWeaponModel.CanShoot)
            {
                return false;
            }
            m_playerWeaponModel.Shoot();
            return true;
        }
        private void MoveProjctile()
        {
            for(int i = 0; i  < m_projectiles.Count; i++) 
            {
                var projectileView = m_projectiles[i];
                var delta = projectileView.ProjectileSpeed * Time.deltaTime;
                
                if (projectileView.IsFinished)
                {
                    Object.Destroy(projectileView.gameObject);
                    m_projectiles.RemoveAt(i);
                }
                
                projectileView.Move(delta);
            }
        }
        
        public void ClearProjectiles()
        {
            for (int i = 0; i < m_projectiles.Count; i++)
            {
                Object.Destroy(m_projectiles[i].gameObject);
                m_projectiles.RemoveAt(i);
            }
            
            m_projectiles.Clear();
        }
    }
}
