namespace Tests;

using BugSweeper.Configuration;
using BugSweeper.EgmConfiguration;
using BugSweeper.TestCaseSources;
using BugSweeper.Tests;
using Builders.PGO;
using Configuration.PGO;
using Constants;
using Controllers.Egm;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using Orchestrators.PGO;
using Services;
using System.IO;
using System.Threading.Tasks;

/// <summary>
/// Test fixture for Program Graphic Object (PGO) capture functionality.
/// </summary>
/// <remarks>
/// Conducts the PGO capture workflow which saves images of base game, bonus game, and game rules
/// for each language and denomination combination.
/// </remarks>
[TestFixture]
internal class PGOCaptureTest : EgmTestBase
{
    #region Constants

    // Configuration section name for PGO settings in appsettings.json
    private const string PgoSettingsSection = "PGOSettings";

    // File search pattern
    private const string XmlFilePattern = "*.xml";

    #endregion

    #region Fields

    private PGOTestOrchestrator? orchestrator;
    private PGOSettings pgoSettings = null!;

    #endregion

    #region Setup

    /// <summary>
    /// Sets up the test environment before each test execution.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        pgoSettings = GetPGOSettings();
    }

    #endregion

    #region Test Methods

    /// <summary>
    /// Configures the EGM with the specified configuration and executes the PGO capture workflow.
    /// </summary>
    /// <param name="config">The EGM configuration to apply.</param>
    /// <remarks>
    /// This test performs the following steps:
    /// <list type="number">
    /// <item>Enters the back office menu</item>
    /// <item>Applies the specified EGM configuration</item>
    /// <item>Exits the back office menu</item>
    /// <item>Executes the PGO capture workflow</item>
    /// </list>
    /// </remarks>
    /// <returns>A task representing the asynchronous operation.</returns>
    [TestCaseSource(nameof(GetEgmConfigurationTestCases))]
    [Category("Egm"), Explicit]
    public async Task ConfigureEgmFromColdBootAndCapturePGO(EgmConfiguration config)
    {
        var languageController = new EgmLanguageController(Egm);
        var configurationController = new EgmConfigurationController(
            this, 
            languageController);

        // Egm MUST be configured before PGOTestOrchestrator is created, 
        // as orchestrator is dependent on an active game
        await configurationController.ConfigureEgmAsync(
            config, 
            [.. pgoSettings.EnabledLanguages], 
            LanguageCodes.AllCodes,
            1000);

        var utpService = new UtpCommandService(Utp);
        var builder = new PGOTestOrchestratorBuilder(utpService, pgoSettings);
        orchestrator = await builder.BuildAsync();

        await ExecutePGOCapture();
    }

    /// <summary>
    /// Tests the PGO capture workflow using the current EGM configuration.
    /// </summary>
    /// <remarks>
    /// This test executes the PGO capture workflow without modifying the EGM configuration.
    /// All XML files in the configured snippet directory will be processed.
    /// </remarks>
    /// <returns>A task representing the asynchronous operation.</returns>
    [Test, Explicit]
    public async Task CapturePGO()
    {
        // Build orchestrator if not already built (for direct test run)
        if (orchestrator == null)
        {
            var utpService = new UtpCommandService(Utp);
            var builder = new PGOTestOrchestratorBuilder(utpService, pgoSettings);
            orchestrator = await builder.BuildAsync();
        }
        await ExecutePGOCapture();
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Tests the PGO capture workflow by processing all XML files in the configured snippet directory.
    /// </summary>
    /// <remarks>
    /// Retrieves the snippet directory from configuration, enumerates all XML files,
    /// and executes the PGO capture workflow for those files.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the PGOSettings:SnippetDirectory configuration is missing or null.
    /// </exception>
    private async Task ExecutePGOCapture()
    {
        if (orchestrator == null)
            throw new InvalidOperationException("PGOTestOrchestrator is not initialized.");

        var snippetDirectory = pgoSettings.SnippetDirectory ??
            throw new InvalidOperationException($"{pgoSettings.SnippetDirectory} configuration is missing or null in appsettings.json.");
        var xmlFiles = Directory.EnumerateFiles(snippetDirectory, XmlFilePattern).ToList();
        await orchestrator.ExecutePGOCaptureAsync(xmlFiles);
    }

    /// <summary>
    /// Retrieves test case data for EGM configurations from the configured file.
    /// </summary>
    /// <returns>An enumerable collection of test case data containing EGM configurations.</returns>
    /// <remarks>
    /// Reads the EGM configuration file path from PGOSettings and generates test cases
    /// using the EgmConfigurationTestCaseSource.
    /// </remarks>
    private static IEnumerable<TestCaseData> GetEgmConfigurationTestCases()
    {
        var pgoSettings = GetPGOSettings();
        return EgmConfigurationTestCaseSource.EgmConfigurationTestCasesFromFile(pgoSettings.EgmConfigurationFilePath);
    }

    /// <summary>
    /// Retrieves the PGO settings from the application configuration.
    /// </summary>
    /// <returns>The PGO settings instance.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when PGOSettings section is not found in the configuration.
    /// </exception>
    private static PGOSettings GetPGOSettings()
    {
        var configuration = AppSettings.GetDefault();
        return configuration.GetSection(PgoSettingsSection).Get<PGOSettings>()
            ?? throw new InvalidOperationException("PGOSettings not found in configuration.");
    }

    #endregion
}
