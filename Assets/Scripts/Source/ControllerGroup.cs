using System.Collections.Generic;
using NUnit.Framework;
using TopDownSample.States.Interfaces;

namespace TopDownSample.Source
{
    public class ControllerGroup 
    {
        private readonly List<IController> m_controllers = new List<IController>();
        private readonly List<ITickable> m_tickables = new List<ITickable>();

        public void Add(IController controller)
        {
            m_controllers.Add(controller);

            if (controller is ITickable tickable)
            {
                m_tickables.Add(tickable);
            }
        }

        public void Enter()
        {
            if (m_controllers != null)
                foreach (var controller in m_controllers)
                {
                    controller.Enter();
                }
        }
        
        public void Exit()
        {
                foreach (var controller in m_controllers)
                {
                    controller.Exit();
                }
        }
        
        public void Tick()
        {
                foreach (var tickable in m_tickables)
                {
                    tickable.Tick();
                }
        }

    }
}