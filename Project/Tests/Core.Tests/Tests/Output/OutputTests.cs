using BlackholeProject.Utilities.Config;
using BlackholeProject.Utilities.Output;

namespace Core.Tests;

public class OutputTests
{
    /// <summary>
    /// Tests output from reading the json
    /// </summary>
    [Fact]
    public void csvCreation()
    {
        // Set up loader
        String path = "../../../Tests/Output/testCSV/Test.csv";
        OutputManager loader = new OutputManager(path);

        // Create csv
        loader.AddData("1,2,3");
        loader.OutputToCSV();

        // Test the csv
        StreamReader reader = new StreamReader(path);
        String? line = reader.ReadLine();

        // Delete the old file 
        File.Delete(path);

        // Assert
        Assert.Equal("1,2,3", line);
    }
}
