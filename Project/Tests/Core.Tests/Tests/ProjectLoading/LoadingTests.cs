namespace Core.Tests;
using BlackholeProject.Core.ProjectLoader;

public class LoadingTests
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
        string result = Loader.GetInputLimited(validInputs);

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
        string result = Loader.GetInputLimited(validInputs);

        // Assert
        Assert.Equal("1", result);
    }
}
