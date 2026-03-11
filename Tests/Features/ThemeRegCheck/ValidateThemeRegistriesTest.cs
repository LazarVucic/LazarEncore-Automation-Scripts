namespace Tests.Features.ThemeRegCheck;

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BugSweeper.Configuration;
using BugSweeper.Tests;
using Features.ThemeRegCheck.Orchestrators;
using Features.ThemeRegCheck.Providers;
using Features.ThemeRegCheck.Services;
using Configuration;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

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

    private ThemeRegCheckOrchestrator orchestrator = null!;
    private GameBuildSettings gameBuildSettings = null!;
    private ThemeRegDataProvider themeRegDataProvider = null!;
    private ThemeLocalizationDataProvider localizationDataProvider = null!;
    private ThemeRegValidationContextService themeRegContextService = null!;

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
        // 1) Execute ThemeReg + localization + Matrix validation
        var result = await orchestrator.ExecuteThemeRegCheckWithReportAsync();

        // Output the formatted report from orchestrator
        TestContext.Out.WriteLine(result.GetFormattedReport(TestName));

        // 2) NEW: Validate localized media files exist in LocalizedThemeContent
        // gameBuildSettings.Directory is the root folder of the game build
        ValidateLocalizedThemeContentFiles(gameBuildSettings.Directory);

        // 3) Assert that ThemeReg validation passed
        Assert.That(
            result.IsSuccess,
            Is.True,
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

    /// <summary>
    /// Validates that all localized media files exist under:
    ///   EGMResources\LocalizedThemeContent\<GameName>\en-US
    ///   EGMResources\LocalizedThemeContent\<GameName>\es-ES
    /// and that each language folder contains .bik, .mp4, .png and .xlocalization files.
    /// Opens each .bik, .mp4, .png file in the default system application for manual visual verification.
    /// </summary>
    private void ValidateLocalizedThemeContentFiles(string gameRootDirectory)
    {
        // 1) Build expected LocalizedThemeContent root
        var ltcRoot = Path.Combine(gameRootDirectory, "EGMResources", "LocalizedThemeContent");
        Assert.That(
            Directory.Exists(ltcRoot),
            $"LocalizedThemeContent folder not found at: {ltcRoot}");

        // 2) There is usually one game subfolder under LocalizedThemeContent (e.g. GameOfTheGodsZeus)
        var gameContentDirs = Directory.GetDirectories(ltcRoot);
        Assert.That(
            gameContentDirs.Length,
            Is.GreaterThan(0),
            $"No game folders found under: {ltcRoot}");

        // If multiple game folders exist, you can loop them; for now we just take the first.
        var gameContentDir = gameContentDirs[0];
        TestContext.Out.WriteLine($"Using localized content folder: {gameContentDir}");

        // 3) Language folders: en-US and es-ES
        var languages = new[] { "en-US", "es-ES" };
        var requiredExtensions = new[] { ".bik", ".mp4", ".png", ".xlocalization" };
        var openableExtensions  = new[] { ".bik", ".mp4", ".png" };

        foreach (var lang in languages)
        {
            var langDir = Path.Combine(gameContentDir, lang);
            Assert.That(
                Directory.Exists(langDir),
                $"Language folder not found: {langDir}");

            var files = Directory.GetFiles(langDir, "*.*", SearchOption.TopDirectoryOnly);

            if (files.Length == 0)
            {
                Assert.Fail($"No files found in language folder: {langDir}");
            }

            var byExt = files
                .GroupBy(f => Path.GetExtension(f).ToLowerInvariant())
                .ToDictionary(g => g.Key, g => g.ToList());

            TestContext.Out.WriteLine($"--- {lang} content in {langDir} ---");
            foreach (var ext in requiredExtensions)
            {
                byExt.TryGetValue(ext, out var list);
                var count = list?.Count ?? 0;
                TestContext.Out.WriteLine($"  {ext}: {count} file(s)");
            }

            // Open each media file in the default system application for manual verification
            TestContext.Out.WriteLine($"Opening media files in {langDir} for manual verification...");
            foreach (var ext in openableExtensions)
            {
                if (!byExt.TryGetValue(ext, out var mediaFiles))
                    continue;

                foreach (var filePath in mediaFiles)
                {
                    TestContext.Out.WriteLine($"  Opening: {filePath}");
                    try
                    {
                        Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                    }
                    catch (Exception ex)
                    {
                        TestContext.Out.WriteLine($"  ⚠ Could not open '{filePath}': {ex.Message}");
                    }
                }
            }

            var missing = requiredExtensions
                .Where(ext => !byExt.ContainsKey(ext) || byExt[ext].Count == 0)
                .ToList();

            if (missing.Any())
            {
                TestContext.Out.WriteLine(
                    $"❌ Missing in {langDir}: {string.Join(", ", missing)}");

                Assert.Fail(
                    $"Language '{lang}' is missing required file types: {string.Join(", ", missing)}");
            }

            TestContext.Out.WriteLine(
                $"✓ All required file types present for language: {lang}");
        }

        TestContext.Out.WriteLine(
            "✓ LocalizedThemeContent media validation completed successfully.");
    }

    #endregion
}