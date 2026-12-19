using Brutal.Numerics;

namespace BlackholeProject.Core.ProjectLoader
{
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
            stageNum = GetInputLimited(["1", "2", "3", "4", "5"]);
        }

        /// Gets an input with limited value types assigned
        public static String GetInputLimited(String[] validInputs)
        {
            while(true)
            {
                String input = Console.ReadLine();

                // Return if input in list
                for (int i = 0; i < validInputs.Length; i++)
                {
                    if (input == validInputs[i]) return input;
                }

                System.Console.WriteLine("Invalid Input");
            }
        }
    }
}

