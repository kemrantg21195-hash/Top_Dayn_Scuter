using UnityEngine;

namespace TopDownSample.Aim
{
    public class PlayerAimModel
    {
        public Vector3 Direction => m_offset;
        
        private Vector3 m_offset;
        
        public void SetOffSet(Vector3 value)
        {
            if (value == Vector3.zero)
            {
                return;
            }
            m_offset =  value;
            m_offset.y = 0f;
        }
    }
}