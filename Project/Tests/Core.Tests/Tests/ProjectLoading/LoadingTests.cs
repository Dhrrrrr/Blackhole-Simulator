namespace Core.Tests;
using BlackholeProject.Core.ProjectLoader;

public class LoadingTests : IDisposable
{
    private readonly TextReader _originalIn;
    private readonly TextWriter _originalOut;

    public LoadingTests()
    {
        // Save original console streams before each test
        _originalIn = Console.In;
        _originalOut = Console.Out;
    }

    public void Dispose()
    {
        // Restore original console streams after each test
        Console.SetIn(_originalIn);
        Console.SetOut(_originalOut);
    }

    /// <summary>
    /// Tests in the valid input is sucessfully allowing results through
    /// </summary>
    [Fact]
    public void ValidInputCheckTest()
    {
        // Setup
        string[] validInputs = { "1", "2" };
        Console.SetIn(new StringReader("1\n"));
        Console.SetOut(new StringWriter());

        // Get the input
        string result = Loader.GetInputLimited(validInputs, "Failed Input");

        // Finish test
        Assert.Equal("1", result);
    }

    /// <summary>
    /// Tests in the valid input is sucessfully blocking invalid results
    /// Does so by writing a bad line then a good one 
    /// </summary>
    [Fact]
    public void InvalidInputCheckTest()
    {
        // Arrange
        string[] validInputs = { "1", "2", "3" };

        // Simulate typing "bad", pressing Enter, then typing "2"
        Console.SetIn(new StringReader("test1\n1\n"));
        Console.SetOut(new StringWriter());

        // Get the input
        string result = Loader.GetInputLimited(validInputs, "Failed Input");

        // Assert
        Assert.Equal("1", result);
    }

    /// <summary>
    /// This locates a group a files held in ProjectLoading tests
    /// </summary>
    [Fact]
    public void FileLocatingCheck()
    {
        // Set up
        String path = "../../../Tests/ProjectLoading/TestFiles/";

        // Get output from test
        String[] files = Loader.GetFilesInFolder(path, "Error finding files");
        String output = "";
        
        foreach (var file in files)
        {
            output += file;
        }

        // Assert
        Assert.Equal("TestFile1.txtTestFile2.txt", output);
    }

    /// <summary>
    /// This attempts to locate a file that doesn't exist, which should end in a try-catch error
    /// </summary>
    [Fact]
    public void FileFailLocatingCheck()
    {
        // Set up
        String path = "./Nothing";

        // Get output from test
        String[] files;

        // Assert
        Assert.Throws<DirectoryNotFoundException>(() => files = Loader.GetFilesInFolder(path, "Error finding files"));
    }

    /// <summary>
    /// This attempts to find a file and get its output checked
    /// </summary>
    [Fact]
    public void FindingAFile()
    {
        // Set up
        String path = "../../../Tests/ProjectLoading/TestFiles/";

        // Get output from test
        String[] files = Loader.GetFilesInFolder(path, "Error finding files");

        // Now attempt to get the file TestFile1.txt
        Console.SetIn(new StringReader("TestFile1.txt"));
        Console.SetOut(new StringWriter());

        string result = Loader.GetInputLimited(files, "Failed Input");

        // Assert
        Assert.Equal("TestFile1.txt", result);
    }
}
