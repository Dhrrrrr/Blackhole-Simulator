namespace Core.Tests;

public class MetaTest
{
    /// <summary>
    /// Basic test to ensure unit tests are functioning
    /// </summary>
    [Fact]
    public void BasicAdditionTest()
    {
        int a = 5;
        int b = 10;

        int result = a + b;

        Assert.Equal(15, result);
    }
}
