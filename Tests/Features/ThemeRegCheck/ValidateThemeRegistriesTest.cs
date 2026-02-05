namespace Tests.Features.ThemeRegCheck;

using BugSweeper.Configuration;
using BugSweeper.Tests;
using Features.ThemeRegCheck.Orchestrators;
using Features.ThemeRegCheck.Providers;
using Features.ThemeRegCheck.Services;
using Configuration;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using System.Threading.Tasks;

/// <summary>
/// Test fixture for validating theme registration compliance for a game.
/// This test ensures that all game theme IDs are unique, localization theme names are consistent with SBX descriptions,
/// and that all theme names are properly registered and validated against Matrix requirements.
/// </summary>
/// <remarks>
/// Runs the full ThemeReg validation workflow, including duplicate ID detection, localization file validation, and Matrix compliance checks.
/// Throws <see cref="InvalidOperationException"/> if any compliance rule is violated.
/// </remarks>
[TestFixture]
internal class ValidateThemeRegistriesTest : EgmTestBase
{
    
    #region Constants

    private const string GameBuildSettingsName = "GameBuildSettings";
    private const string TestName = "ValidateThemeRegistriesTest";

    #endregion

    #region Fields

    private ThemeRegCheckOrchestrator orchestrator;
    private GameBuildSettings gameBuildSettings;
    private ThemeRegDataProvider themeRegDataProvider;
    private ThemeLocalizationDataProvider localizationDataProvider;
    private ThemeRegValidationContextService themeRegContextService;

    #endregion

    #region Setup

    /// <summary>
    /// Initializes all dependencies following the repository's Provider/Service/Orchestrator pattern.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        gameBuildSettings = GetThemeRegCheckSettings();

        themeRegDataProvider = new ThemeRegDataProvider();

        localizationDataProvider = new ThemeLocalizationDataProvider();

        themeRegContextService = new ThemeRegValidationContextService(
            gameBuildSettings.Directory,
            themeRegDataProvider,
            localizationDataProvider);
            
        orchestrator = new ThemeRegCheckOrchestrator(themeRegContextService);
    }

    #endregion

    #region Test Methods

    /// <summary>
    /// Executes the theme registration check workflow and collects ALL validation errors.
    /// Provides a comprehensive report of all issues found during the validation process.
    /// This test continues validation even when errors are found, allowing you to see all problems at once.
    /// </summary>
    [Test]
    public async Task ThemeRegCheck()
    {
        // Execute the validation and collect all errors
        var result = await orchestrator.ExecuteThemeRegCheckWithReportAsync();

        // Output the formatted report
        TestContext.Out.WriteLine(result.GetFormattedReport(TestName));

        // Assert that the validation passed (this will fail if any errors were found)
        Assert.That(result.IsSuccess, Is.True, 
            $"{TestName} failed with {result.ErrorCount} error(s). See test output for details.");
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Retrieves the ThemeRegCheckSettings section from the application configuration.
    /// </summary>
    /// <returns>The ThemeRegCheckSettings loaded from configuration.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the ThemeRegCheckSettings section is not found in the configuration.
    /// </exception>
    private static GameBuildSettings GetThemeRegCheckSettings()
    {
        var configuration = AppSettings.GetDefault();

        return configuration.GetSection(GameBuildSettingsName).Get<GameBuildSettings>()
            ?? throw new InvalidOperationException($"{GameBuildSettingsName} not found in configuration.");
    }

    #endregion
}
