namespace BlackholeProject.Utilities.Output
{
    public class OutputManager
    {
        private StreamWriter writer;
        private List<String> data;
        private String outputPath;
        private String path;

        /// <summary>
        /// The ouput manager handles taking inputs from the experiment and pushing them into a .csv for output at the end.
        /// </summary>
        /// <param name="fileName">Name of the file to be created</param>
        /// <param name="stageNum">Number of the stage thats being run</param>
        public OutputManager(String filePath)
        {
            string outputPath = filePath;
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
            
        }
        
    }
}

