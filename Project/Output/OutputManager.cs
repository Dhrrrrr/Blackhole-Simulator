namespace BlackholeProject.Utilities.Output
{
    public class OutputManager
    {
        private StreamWriter writer;
        private List<String> data;
        private String outputName;
        private String path;

        /// <summary>
        /// The ouput manager handles taking inputs from the experiment and pushing them into a .csv for output at the end.
        /// </summary>
        /// <param name="fileName">Name of the file to be created</param>
        /// <param name="stageNum">Number of the stage thats being run</param>
        public OutputManager(String fileName, String stageNum)
        {
            path = "./Stage" + stageNum + "/Output/";
            string outputName = fileName;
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

