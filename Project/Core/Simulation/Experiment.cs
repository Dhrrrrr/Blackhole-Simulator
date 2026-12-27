using BlackholeProject.Utilities.Config;
using BlackholeProject.Utilities.Output;

namespace BlackholeProject.Core.Simulation
{
    public abstract class Experiment
    {
        public ConfigLoader configLoader;
        public OutputManager outputManager;

        /// <summary>
        /// Superclass for the stages. Holds basic virtual methods to be implemented and tools for simulation running
        /// </summary>
        /// <param name="configName">Name of the config to be loaded</param>
        /// <param name="outputName">Name of the output to be loaded</param>
        public Experiment(String configName, String outputName, String experimentNumber)
        {
            // Create the config loader
            String configPath = "./Stage" + experimentNumber + "/LocalConfig/" + configName;
            configLoader = new ConfigLoader(configPath);

            // Create output manager
            String outputPath = "./Stage" + experimentNumber + "/Output/" + outputName + ".csv";
            outputManager = new OutputManager(outputPath);
        }

        /// <summary>
        /// Methods sets up the simulation and all the parts that may be need
        /// </summary>
        public abstract void SetupSimulation();

        /// <summary>
        /// This method goes and actively runs the simulation
        /// </summary>
        public abstract void RunSimulation();

        /// <summary>
        /// This method will end the simulation, either by the simulation reaching its end or some kind of failure being encountered
        /// </summary>
        public abstract void EndSimulation();

    }


}
