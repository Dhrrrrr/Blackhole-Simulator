using BlackholeProject.Core.Simulation;

namespace BlackholeProject.Stages.Stage1
{
    public class Stage1 : Experiment
    {
        public Stage1 (String configName, String outputName, String experimentNumber) : base(configName, outputName, experimentNumber)
        {
            
        }

        /// <inheritdoc/>
        public override void SetupSimulation()
        {
            System.Console.WriteLine("Simulation being set up!");
        }

        /// <inheritdoc/>
        public override void RunSimulation()
        {
            
        }

        /// <inheritdoc/>
        public override void EndSimulation()
        {
            
        }
    }
}
