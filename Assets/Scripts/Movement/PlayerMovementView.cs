using UnityEngine;
using UnityEngine.AI;

namespace TopDownSample.Movement
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlayerMovementView : MonoBehaviour
    {
        [SerializeField] private NavMeshAgent m_agent;

        public void Move(Vector3 movement)
        {
            m_agent.Move(movement);
        }

        public void Wrap(Vector3 movement)
        {
            m_agent.Warp(movement);
        }
    }
}