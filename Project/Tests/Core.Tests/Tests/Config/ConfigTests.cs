using BlackholeProject.Utilities.Config;

namespace Core.Tests;

public class ConfigTests
{
    /// <summary>
    /// Tests output from reading the json
    /// </summary>
    [Fact]
    public void ConfigLoading()
    {
        // Set up loader
        ConfigLoader loader = new ConfigLoader("../../../Tests/Config/TestConfigs/TestConfig.json");

        // Get result for c
        Double testSpeedOfLight = loader.GetValue<Double>("Physics.c");

        Assert.Equal(42, testSpeedOfLight);
    }
}
