using TopDownSample.SO;

namespace TopDownSample.Dash
{
    public class DashModel
    {
        public float DashDistance => m_playerConfig.DashDistance;
        private readonly PlayerConfig m_playerConfig;

        public  DashModel(PlayerConfig playerConfig)
        {
            m_playerConfig = playerConfig;
        }


    }
}