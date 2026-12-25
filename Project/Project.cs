using Brutal.Numerics;
using BlackholeProject.Utilities.Config;
using BlackholeProject.Utilities.Output;
using BlackholeProject.Stages.Stage1;
using System.IO;
using System.Linq;


namespace BlackholeProject.Core.ProjectLoader
{
    /// <summary>
    /// Handles loading the experiment
    /// This handles the basic console command inputs, and holds some extra method for taking information if needed
    /// </summary>
    public static class Loader
    {
        static void Main(string[] args)
        { 
            String stageNum;
            String configName;
            String outputName;

            // Get the stage number
            Console.WriteLine("Welcome to the Blackhole project");
            Console.WriteLine("Please choose a stage to run! (1-5)");
            stageNum = GetInputLimited(["1", "2", "3", "4", "5"], "Invalid Stage Number");

            // Get the config name
            String configPath = "./Stage" + stageNum + "/LocalConfig/";
            String files = "Current Files: ";
            String[] configFiles = GetFilesInFolder(configPath, "Failed to locate config file");;

            foreach (var name in configFiles)
            {
                files += name + " ";
            }
        
            Console.WriteLine("Put in the name of an existing config");
            System.Console.WriteLine(files);
            stageNum = GetInputLimited(configFiles, "File does not exist");

            // Set output name
        }

        /// Gets an input with limited value types assigned
        public static String GetInputLimited(String[] validInputs, String errorMessage)
        {
            while(true)
            {
                String input = Console.ReadLine();

                // Return if input in list
                for (int i = 0; i < validInputs.Length; i++)
                {
                    if (input == validInputs[i]) return input;
                }

                System.Console.WriteLine(errorMessage);
            }
        }

        /// <summary>
        /// Gets all the files in a certain folder
        /// </summary>
        /// <param name="path">Path to the file</param>
        /// <returns>Array of all the folder names</returns>
        public static String[] GetFilesInFolder(String path, String errorMessage)
        {          
            // Try to handle a failed location of the path
            try
            {
                // Gets all the files names as a enumerable
                IEnumerable<string> fileNames = Directory.EnumerateFiles(path).Select(Path.GetFileName)!;
                return fileNames.ToArray<String>();
            }
            catch (System.Exception)
            {
                System.Console.Error.WriteLine(errorMessage);
                throw;
            }   
        }
    }
}

