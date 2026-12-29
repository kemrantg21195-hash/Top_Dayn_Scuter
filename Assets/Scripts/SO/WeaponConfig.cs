using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace TopDownSample.SO
{
    [CreateAssetMenu(fileName = "WeaponConfig", menuName = "SO/WeaponConfig")]
    public class WeaponConfig : ScriptableObject
    {
        public float AtackDistance => m_atackDsitance;
        public float Cooldown => m_cooldown;
        public float Danage => m_damage;
        public float Speed => m_speed;
        
        
        [SerializeField] [Range(1f, 100f)] 
        private float m_atackDsitance;
        
        [SerializeField] [Range(0.01f, 1.5f)] 
        private float m_cooldown;
        
        [SerializeField] [Range(1f, 100f)] 
        private float m_damage;
        
        [SerializeField] [Range(1f, 100f)] 
        private float m_speed;
        //AttackDistance, Spread. Cooldown, Port.Capacity, ReloadTime. Damage
    }
}