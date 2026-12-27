namespace BlackholeProject.Utilities.Output
{
    public class OutputManager
    {
        private List<String> data;
        private String outputPath;

        /// <summary>
        /// The ouput manager handles taking inputs from the experiment and pushing them into a .csv for output at the end.
        /// </summary>
        /// <param name="fileName">Name of the file to be created</param>
        /// <param name="stageNum">Number of the stage thats being run</param>
        public OutputManager(String filePath)
        {
            outputPath = filePath;
            data = new List<string>();
        }

        /// <summary>
        /// Adds a new line of data to the csv. Does not check for validity
        /// </summary>
        /// <param name="newData">Data to be added</param>
        public void AddData(String newData)
        {
            data.Add(newData);
        }

        /// <summary>
        /// Outputs all the current data into a csv
        /// </summary>
        public void OutputToCSV()
        {
            try
            {
                // Write out all the data to output path                
                File.WriteAllLines(outputPath, data);
            }
            catch (System.Exception)
            {
                System.Console.Error.WriteLine("Failed to write to csv");
                throw;
            }
        }
        
    }
}

