namespace BugSweeper.Tests.Utilities;

using BugSweeper.EgmConfiguration;
using EgmClientsLite.Interfaces;

/// <summary>
///     Contains utility tests for generating various EGM configuration files.
///     These tests are marked as Explicit and will only run when specifically
///     selected, not as part of a "Run All" command.
/// </summary>
[TestFixture]
[Category("Utilities")]
public class EgmConfigurationUtilities : EgmTestBase
{
    #region Fields

    private EgmConfigurationService egmConfigurationService = null!;
    private const string OutputDirectory = "GeneratedConfigs";

    #endregion

    #region Methods

    [SetUp]
    public void TestSetup()
    {
        Directory.CreateDirectory(OutputDirectory);

        egmConfigurationService = new EgmConfigurationService(
            new EgmConfigurationWriter(),
            Egm);
    }

    /// <summary>
    ///     Generates a configuration file containing all available themes, games,
    ///     and denominations.
    /// </summary>
    [Test]
    [Explicit("Run this test manually to generate the 'All Configuration' file.")]
    public void GenerateAllConfigurationFile()
    {
        var filePath = Path.Combine(
            OutputDirectory,
            "all_configuration.yml");
        egmConfigurationService.GenerateAllConfigurationToFile(filePath);
    }

    /// <summary>
    ///     Generates a configuration file containing only enabled themes, games,
    ///     and denominations.
    /// </summary>
    [Test]
    [Explicit("Run this test manually to generate the 'Enabled Configuration' file.")]
    public void GenerateEnabledConfigurationFile()
    {
        var filePath = Path.Combine(
            OutputDirectory,
            "enabled_configuration.yml");
        egmConfigurationService.GenerateEnabledConfigurationToFile(filePath);
    }

    /// <summary>
    ///     Generates a configuration file in which every paytable
    ///     listed within a theme uses a single unique denomination. If multiple
    ///     paytables overlap and cannot be enabled at the same time within a theme,
    ///     then an additional theme entry is created within the configuration.
    /// </summary>
    [Test]
    [Explicit("Run this test manually to generate the 'Grouped Configuration' file.")]
    public void GenerateGroupedConfigurationFile()
    {
        // Max number of paytables grouped under a theme entry
        var maxEnabledPaytablesPerTheme = 5;
        var filePath = Path.Combine(
            OutputDirectory,
            "grouped_configuration_default.yml");

        egmConfigurationService.GenerateGroupedConfigurationToFile(
            filePath,
            maxEnabledPaytablesPerTheme);
    }

    /// <summary>
    ///     Generates a configuration file based on the specified criteria for the 
    ///     themes, games, and denominations on the EGM.
    /// </summary>
    [Test]
    [Explicit("Run this test manually to generate the 'Custom Configuration' file.")]
    public void GenerateCustomConfigurationFile()
    {
        var filePath = Path.Combine(OutputDirectory, "custom_configuration.yml");

        // filter out themes with "Bonus" in their name
        Func<ITheme, bool> themeFilter = t => !t.Name.Contains("Bonus");

        // filter only enabled games
        Func<IGameVariation, bool> gameFilter = g => g.IsEnabled;

        // filter out denominations that are not in the range of 1 to 100
        Func<int, bool> denomFilter = d => d > 1 || d < 100;

        egmConfigurationService.GenerateCustomConfigurationToFile(
            filePath,
            themeFilter,
            gameFilter,
            denomFilter);
    }

    #endregion
}
