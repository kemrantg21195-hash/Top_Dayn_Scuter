using TopDownSample.SO;
using TopDownSample.States.Interfaces;
using Unity.VisualScripting;
using UnityEngine.InputSystem;

namespace TopDownSample.Weapons
{
    public class PlayerWeaponsController : IController, ITickable
    {
        private readonly InputAction m_fireAction;
        private readonly PlayerWeaponModel m_playerWeaponModel;


        public PlayerWeaponsController(
            InputAction fireAction,
            PlayerWeaponModel playerWeaponModel)
        {
            m_fireAction = fireAction;
            m_playerWeaponModel = playerWeaponModel;
        }

        public void Enter()
        {
           
        }


        public void Exit()
        {
            
        }

        public void Tick()
        {
            if (m_fireAction.IsPressed())
            {
                TryShoot();
            }

            m_playerWeaponModel.Update();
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
    }
}
