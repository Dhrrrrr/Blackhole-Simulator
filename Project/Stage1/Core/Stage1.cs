using BlackholeProject.Core.Simulation;

namespace BlackholeProject.Stages.Stage1
{
    public class Stage1 : Experiment
    {
        public Stage1 (String configName, String outputName, String experimentNumber) : base(configName, outputName, experimentNumber)
        {
            SetupSimulation();
        }

        /// <inheritdoc/>
        public override void SetupSimulation()
        {
            System.Console.WriteLine("Simulation being set up!");
            outputManager.AddData("1,2,3");
            outputManager.AddData("4,5,6");
            outputManager.AddData("67,67,67,67");

            outputManager.OutputToCSV();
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
