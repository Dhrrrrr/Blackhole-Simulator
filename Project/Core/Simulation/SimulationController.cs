using BlackholeProject.Core.Objects;
using BlackholeProject.Core.Math;
using BlackholeProject.Core.Physics;
using BlackholeProject.Utilities.Config;

namespace BlackholeProject.Core.Simulation
{
    public class SimulationController
    {
        private List<Objects.Object> SimObjects;
        private IntegratorSystem integrator;

        /// <summary>
        /// The simulation controller handles operating the simulation itself from a high level.
        /// This acts as the interface between the physical project and math-based backend
        /// </summary>
        /// <param name="physics">Physics engine that this controller will use</param>
        public SimulationController(PhysicsEngine physics, ConfigLoader configLoader)
        {
            float stepSize = configLoader.GetValue<float>("Simulation.stepSize");
            float integratorCutoff = configLoader.GetValue<float>("Simulation.stepCutoff");
            bool dynamicSteps = configLoader.GetValue<bool>("Simulation.dynamicSteps");


            SimObjects = new List<Objects.Object>();
            integrator = new IntegratorSystem(stepSize, integratorCutoff, physics, dynamicSteps);
        }

        /// <summary>
        /// Adds a new simulation object to the controller
        /// </summary>
        /// <param name="newObj">The new object to be added</param>
        public void AddObject(Objects.Object newObj)
        {
            SimObjects.Add(newObj);
        }
        
        /// <summary>
        /// Run a tick of the simulation
        /// </summary>
        public void Tick()
        {
            
        }
    }
}
