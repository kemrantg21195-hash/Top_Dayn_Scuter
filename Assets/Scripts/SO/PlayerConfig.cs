using UnityEngine;

namespace TopDownSample.SO
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "SO/PlayerConfig")]
    public class PlayerConfig : ScriptableObject
    {
        [Range(0f, 100f)]
        public float Speed = 50f;

        [Range(0f, 20f)]
        public float DashDistance = 10f;

        [Range(0.1f, 5f)]
        public float Cooldown = 2f;
    }
}