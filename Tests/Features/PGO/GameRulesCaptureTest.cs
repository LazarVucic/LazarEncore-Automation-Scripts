namespace Tests.Features.PGO;

using Shared.Controllers.Game;
using Shared.Facades;
using Shared.Providers.StatusDatabase;
using BugSweeper.Tests;
using BugSweeper.Configuration;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Collections.Generic;
using NUnit.Framework;
using Features.PGO.Configuration;
using EgmClientsLite.Interfaces;

/// <summary>
/// Simple test fixture for capturing game rules screenshots.
/// Captures all pages of game rules for each enabled language.
/// </summary>
/// Instructions: 
/// 1. Configure appsettings.json file: 
///     a) "ScreenshotsDirectory" with appropriate path where you want your screenshots to be saved.
///     b) "PaylinePageNumbers" with the exact page number in gamerules that contains paylines pages (you do not have to fill how many pages there are and if there are 2 payline pages like in Fever Spins put for example :[15,25])
///     c) "ScreenshotBaseName" with appropriate BASE name and let script add number of pages. 
/// 2. Put Highest possible delay for Attract since it can appear during capture.
/// 3. Pick Desired Language on EGM and run script, the script will take screenshots of game rules on selected language.
[TestFixture]
internal class GameRulesCaptureTest : EgmTestBase
{
    #region Constants

    private const string PgoSettingsSection = "PGOSettings";
    private const string OutputSeparator = "========================================";

    #endregion

    #region Fields

    private PGOSettings pgoSettings = null!;

    #endregion

    #region Setup

    /// <summary>
    /// Initializes test environment before execution.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        pgoSettings = GetPGOSettings();
        LogConfiguration();
    }

    #endregion

    #region Test Methods

    /// <summary>
    /// Simple diagnostic test to verify screenshot methods work.
    /// </summary>
    [Test, Explicit]
    public async Task TestScreenshotMethods()
    {
        LogTestStart("TestScreenshotMethods", "Test if screenshot methods work");

        try
        {
            LogInfo("Test 1: Direct EGM API screenshot (Egm.Api.GetScreenEgmImage)");
            try
            {
                var image1 = GetScreenImageWithFallback();
                if (image1 != null && image1.MainScreen != null)
                {
                    LogSuccess("✓ GetScreenImageWithFallback() works - image has data");
                    var testPath1 = Path.Combine(pgoSettings.ScreenshotsDirectory, "test_egm_api.jpg");
                    Directory.CreateDirectory(pgoSettings.ScreenshotsDirectory);
                    image1.MainScreen.Save(testPath1);
                    LogSuccess($"  Saved to: {testPath1}");
                    image1.MainScreen.Dispose();
                }
                else
                {
                    LogError("✗ GetScreenImageWithFallback() returned null");
                }
            }
            catch (Exception ex)
            {
                LogError($"✗ Egm.Api.GetScreenEgmImage() failed: {ex.GetType().Name}: {ex.Message}");
                LogError($"  Stack trace: {ex.StackTrace}");
            }

            LogInfo("");
            LogInfo("Test 2: ScreenshotFacade.GetScreenshotsAsync() without opening game rules");
            try
            {
                var utpService = new UtpCommandService(Utp);
                var screenshotFacade = new ScreenshotFacade(utpService);
                var images = await screenshotFacade.GetScreenshotsAsync();
                if (images != null && images.Length > 0)
                {
                    LogSuccess($"✓ ScreenshotFacade works - got {images.Length} image(s)");
                    var testPath2 = Path.Combine(pgoSettings.ScreenshotsDirectory, "test_facade.jpg");
                    Directory.CreateDirectory(pgoSettings.ScreenshotsDirectory);
                    images[0].Save(testPath2);
                    LogSuccess($"  Saved to: {testPath2}");
                    foreach (var img in images)
                        img.Dispose();
                }
                else
                {
                    LogError("✗ ScreenshotFacade returned empty image array");
                }
            }
            catch (Exception ex)
            {
                LogError($"✗ ScreenshotFacade failed: {ex.GetType().Name}: {ex.Message}");
                LogError($"  Stack trace: {ex.StackTrace}");
            }

            LogInfo("");
            LogInfo("Test 3: Open game rules, then screenshot");
            try
            {
                var utpService = new UtpCommandService(Utp);
                var gameRulesFacade = new GameRulesFacade(utpService);
                var screenshotFacade = new ScreenshotFacade(utpService);

                LogInfo("Opening game rules...");
                await gameRulesFacade.OpenAsync();
                await Task.Delay(5000);

                LogInfo("Attempting screenshot...");
                var images = await screenshotFacade.GetScreenshotsAsync();
                
                if (images != null && images.Length > 0)
                {
                    LogSuccess($"✓ Game rules screenshot works - got {images.Length} image(s)");
                    var testPath3 = Path.Combine(pgoSettings.ScreenshotsDirectory, "test_gamerules.jpg");
                    Directory.CreateDirectory(pgoSettings.ScreenshotsDirectory);
                    images[0].Save(testPath3);
                    LogSuccess($"  Saved to: {testPath3}");
                    foreach (var img in images)
                        img.Dispose();
                }
                else
                {
                    LogError("✗ Game rules screenshot returned empty image array");
                }

                await gameRulesFacade.CloseAsync();
            }
            catch (Exception ex)
            {
                LogError($"✗ Game rules test failed: {ex.GetType().Name}: {ex.Message}");
                LogError($"  Stack trace: {ex.StackTrace}");
            }

            LogSuccess("Diagnostic tests completed");
        }
        catch (Exception ex)
        {
            LogError($"Test failed: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Captures all game rules pages for each enabled language.
    /// </summary>
    [Test, Explicit]
    public async Task CaptureGameRulesSingleLanguage()
    {
        LogTestStart("CaptureGameRulesSingleLanguage", "Capture game rules pages for a single language");

        try
        {
            // Get enabled languages
            var enabledLanguages = pgoSettings.EnabledLanguages ?? [];
            if (enabledLanguages.Length == 0)
            {
                throw new InvalidOperationException("EnabledLanguages not configured in appsettings.json");
            }

            // Capture for first enabled language only
            var language = enabledLanguages[0];
            LogInfo($"Capturing game rules for language: {language}");
            try
            {
                await CaptureGameRulesForLanguageAsync(language);
            }
            catch (Exception ex) when (IsUtpModuleUnavailable(ex))
            {
                var message = BuildUtpModuleUnavailableMessage(ex);
                LogWarning(message);
                Assert.Ignore(message);
            }
            catch (Exception ex) when (ex.InnerException?.GetType().Name == "TimeoutRejectedException" || 
                                       ex.GetType().Name == "TimeoutRejectedException")
            {
                LogError($"UTP connection timeout - ensure EGM is running and responsive");
                throw;
            }

            LogSuccess($"Game rules capture completed successfully for {language}");
        }
        catch (IgnoreException)
        {
            throw;
        }
        catch (Exception ex)
        {
            LogError($"Game rules capture failed: {ex.Message}");
            throw;
        }
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Gets a screenshot with crop fallback (no retries for speed).
    /// Tries cropping first, then falls back to no-crop mode if that fails.
    /// </summary>
    private IEgmImage? GetScreenImageWithFallback()
    {
        try
        {
            // Try with cropping enabled first
            return Egm.Api.GetScreenEgmImage(crop: true);
        }
        catch (Exception)
        {
            try
            {
                // Fallback: try without cropping
                return Egm.Api.GetScreenEgmImage(crop: false);
            }
            catch (Exception noCropEx)
            {
                LogError($"  Screenshot capture failed: {noCropEx.GetType().Name}");
                return null;
            }
        }
    }

    /// <summary>
    /// Captures all game rules pages for a single language.
    /// </summary>
    private async Task CaptureGameRulesForLanguageAsync(string language)
    {
        // Create language-specific folder
        var languageFolderName = language.Replace("-", "_").ToUpper();
        var languagePath = Path.Combine(pgoSettings.ScreenshotsDirectory, languageFolderName);
        Directory.CreateDirectory(languagePath);

        LogInfo($"Output folder: {languagePath}");

        // Create UTP service and facades
        var utpService = new UtpCommandService(Utp);
        var gameRulesFacade = new GameRulesFacade(utpService);
        var buttonsFacade = new ButtonsFacade(utpService);
        var statusDatabaseFacade = new StatusDatabaseFacade(utpService);
        
        // Create controllers/providers
        var gameRulesController = new GameRulesController(gameRulesFacade, buttonsFacade);
        var gameRulesProvider = new GameRulesStatusProvider(statusDatabaseFacade);

        // Enter game rules with retry logic for connection issues
        LogInfo("Entering game rules...");
        int enterAttempts = 0;
        const int maxEnterAttempts = 3;
        while (enterAttempts < maxEnterAttempts)
        {
            try
            {
                await gameRulesController.EnterGameRulesAsync();
                break; // Success
            }
            catch (Exception ex) when (IsUtpModuleUnavailable(ex))
            {
                throw;
            }
            catch (Exception ex) when (ex.InnerException?.GetType().Name == "TimeoutRejectedException" ||
                                       ex.GetType().Name == "TimeoutRejectedException")
            {
                enterAttempts++;
                if (enterAttempts < maxEnterAttempts)
                {
                    LogWarning($"Failed to enter game rules (attempt {enterAttempts}/{maxEnterAttempts}), retrying in 5 seconds...");
                    await Task.Delay(5000);
                }
                else
                {
                    LogError($"Failed to enter game rules after {maxEnterAttempts} attempts - UTP connection timeout");
                    throw;
                }
            }
        }

        await Task.Delay(5000); // Wait longer for initial rules page to fully render

        // Get total number of pages
        var totalPages = await gameRulesProvider.GetGameRulePagesAsync();
        LogInfo($"Found {totalPages} game rules pages");

        // Capture each page
        for (int pageNum = 1; pageNum <= totalPages; pageNum++)
        {
            try
            {
                // Check if this page is a designated payline page
                var isPaylinePage = pgoSettings.PaylinePageNumbers != null && pgoSettings.PaylinePageNumbers.Contains(pageNum);

                // Skip main page capture if this is a payline page; only capture payline subpages
                if (isPaylinePage)
                {
                    LogInfo($"Reached paylines page {pageNum}. Capturing payline subpages only...");
                    await CapturePaylineSubpagesForPageAsync(
                        pageNum,
                        languagePath,
                        gameRulesController,
                        gameRulesProvider);
                }
                else
                {
                    // Capture main page screenshot for non-payline pages
                    var screenImage = GetScreenImageWithFallback();
                    if (screenImage != null && screenImage.MainScreen != null)
                    {
                        var fileName = BuildScreenFileName(pageNum);
                        var filePath = Path.Combine(languagePath, $"{fileName}.jpg");
                        screenImage.MainScreen.Save(filePath);
                        LogInfo($"Captured page {pageNum}/{totalPages}: {filePath}");
                        screenImage.MainScreen.Dispose();
                    }
                    else
                    {
                        LogWarning($"Skipping page {pageNum}: Screenshot capture failed. Continuing with next page...");
                    }
                }

                // Navigate to next page if not last page
                if (pageNum < totalPages)
                {
                    await gameRulesController.NavigateToNextGameRulesPageAsync();
                    await Task.Delay(3000); // Wait for next page to fully render
                }
            }
            catch (Exception ex)
            {
                if (IsUtpModuleUnavailable(ex))
                {
                    throw;
                }

                LogWarning($"Page {pageNum} processing failed: {ex.Message}. Continuing with next page...");
            }
        }

        // Exit game rules
        await gameRulesController.ExitGameRulesAsync();
        LogSuccess($"Captured {totalPages} pages for {language}");
    }

    /// <summary>
    /// Captures payline subpages for a given game rules page.
    /// </summary>
    private async Task CapturePaylineSubpagesForPageAsync(
        int pageNum,
        string languagePath,
        GameRulesController gameRulesController,
        GameRulesStatusProvider gameRulesProvider)
    {
        // Check if this page has payline subpages
        var paylinePageCount = await gameRulesProvider.GetPaylinePageCountAsync();
        
        if (paylinePageCount <= 1)
        {
            LogInfo($"  No payline subpages for page {pageNum}");
            return;
        }

        LogInfo($"  Found {paylinePageCount} payline subpage(s) for page {pageNum}");

        // Give the payline tab a moment to render before the first capture
        await Task.Delay(3000);

        // Capture each payline subpage
        for (int paylineNum = 1; paylineNum <= paylinePageCount; paylineNum++)
        {
            // Capture screenshot using Egm.Api with crop fallback
            var screenImage = GetScreenImageWithFallback();
            if (screenImage != null && screenImage.MainScreen != null)
            {
                var fileName = BuildPaylineFileName(pageNum, paylineNum);
                var filePath = Path.Combine(languagePath, $"{fileName}.jpg");
                screenImage.MainScreen.Save(filePath);
                LogInfo($"    Captured payline subpage {paylineNum}/{paylinePageCount}: {filePath}");
                screenImage.MainScreen.Dispose();
            }
            else
            {
                LogWarning($"    Skipping payline subpage {paylineNum}: Screenshot capture failed");
            }

            // Navigate to next payline subpage if not last
            if (paylineNum < paylinePageCount)
            {
                int? previousStep = null;
                try
                {
                    previousStep = await gameRulesProvider.GetCurrentPaylinePageAsync();
                }
                catch (Exception ex)
                {
                    LogInfo($"    Unable to read current payline step before navigation: {ex.GetType().Name}: {ex.Message}");
                }

                await gameRulesController.NavigateToNextPaylinePageAsync();

                // Wait for the payline step to change (or fall back to a fixed delay)
                var changed = await WaitForPaylineStepChangeAsync(gameRulesProvider, previousStep);
                if (!changed)
                {
                    await Task.Delay(2000); // Fallback wait for payline page to render
                }
            }
        }

        LogSuccess($"  Captured {paylinePageCount} payline subpage(s) for page {pageNum}");
    }

    /// <summary>
    /// Waits for the current payline step to change from the previous value.
    /// Returns false if it cannot be read or does not change within the timeout.
    /// </summary>
    private async Task<bool> WaitForPaylineStepChangeAsync(
        GameRulesStatusProvider gameRulesProvider,
        int? previousStep,
        int timeoutMs = 5000,
        int pollMs = 250)
    {
        if (!previousStep.HasValue)
        {
            return false;
        }

        var elapsed = 0;
        while (elapsed < timeoutMs)
        {
            try
            {
                var currentStep = await gameRulesProvider.GetCurrentPaylinePageAsync();
                if (currentStep != previousStep.Value)
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }

            await Task.Delay(pollMs);
            elapsed += pollMs;
        }

        return false;
    }

    /// <summary>
    /// Determines whether an exception indicates missing or disabled UTP modules.
    /// </summary>
    private static bool IsUtpModuleUnavailable(Exception exception)
    {
        var current = exception;
        while (current != null)
        {
            var text = $"{current.GetType().Name}: {current.Message}";
            if (text.Contains("ModuleDisabled", StringComparison.OrdinalIgnoreCase) ||
                text.Contains("ModuleNotFound", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            current = current.InnerException;
        }

        return false;
    }

    /// <summary>
    /// Builds a clear diagnostic message for module-unavailable errors.
    /// </summary>
    private static string BuildUtpModuleUnavailableMessage(Exception exception)
    {
        return $"UTP module unavailable (ModuleDisabled/ModuleNotFound). This is an EGM environment issue, not a script issue. Verify the target game build has required UTP modules enabled. Details: {GetModuleUnavailableDetails(exception)}";
    }

    /// <summary>
    /// Extracts the deepest module-unavailable error detail to avoid duplicated wrapper text.
    /// </summary>
    private static string GetModuleUnavailableDetails(Exception exception)
    {
        var current = exception;
        var fallback = exception.Message;

        while (current != null)
        {
            var message = current.Message;
            if (!string.IsNullOrWhiteSpace(message))
            {
                fallback = message;
            }

            if (message.Contains("ModuleDisabled", StringComparison.OrdinalIgnoreCase) ||
                message.Contains("ModuleNotFound", StringComparison.OrdinalIgnoreCase))
            {
                return message;
            }

            current = current.InnerException;
        }

        return fallback;
    }

    /// <summary>
    /// Builds the screenshot filename for a game rules page using the configured base name and screen number.
    /// </summary>
    private string BuildScreenFileName(int pageNumber)
    {
        // Use configured base name if provided, otherwise default to "GameRules_Page"
        var baseName = !string.IsNullOrWhiteSpace(pgoSettings.ScreenshotBaseName)
            ? pgoSettings.ScreenshotBaseName
            : "GameRules_Page";

        return $"{baseName}-Screen{pageNumber:00}";
    }

    /// <summary>
    /// Builds the screenshot filename for a payline subpage using the screen number and payline letter (A, B, C, etc.).
    /// </summary>
    private string BuildPaylineFileName(int screenNumber, int paylineNumber)
    {
        // Use configured base name if provided, otherwise default to "GameRules_Page"
        var baseName = !string.IsNullOrWhiteSpace(pgoSettings.ScreenshotBaseName)
            ? pgoSettings.ScreenshotBaseName
            : "GameRules_Page";

        // Convert payline number to letter: 1=A, 2=B, 3=C, etc.
        var paylineLetter = Convert.ToChar('A' + (paylineNumber - 1));

        return $"{baseName}-Screen{screenNumber:00}-{paylineLetter}";
    }

    /// <summary>
    /// Logs the test configuration for diagnostics.
    /// </summary>
    private void LogConfiguration()
    {
        Console.WriteLine(OutputSeparator);
        Console.WriteLine("PGO TEST CONFIGURATION");
        Console.WriteLine(OutputSeparator);
        Console.WriteLine($"Screenshots Directory: {pgoSettings.ScreenshotsDirectory}");
        Console.WriteLine($"Game Type: {pgoSettings.GameType}");
        Console.WriteLine($"Enabled Languages: {string.Join(", ", pgoSettings.EnabledLanguages)}");
        if (pgoSettings.PaylinePageNumbers != null && pgoSettings.PaylinePageNumbers.Length > 0)
        {
            Console.WriteLine($"Payline Pages: {string.Join(", ", pgoSettings.PaylinePageNumbers)}");
        }
        else
        {
            Console.WriteLine("Payline Pages: None configured");
        }
        Console.WriteLine(OutputSeparator);
    }

    /// <summary>
    /// Logs test start information.
    /// </summary>
    private void LogTestStart(string testName, string description)
    {
        Console.WriteLine();
        Console.WriteLine(OutputSeparator);
        Console.WriteLine($"TEST: {testName}");
        Console.WriteLine($"DESCRIPTION: {description}");
        Console.WriteLine($"START TIME: {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}");
        Console.WriteLine(OutputSeparator);
    }

    /// <summary>
    /// Logs informational messages.
    /// </summary>
    private void LogInfo(string message)
    {
        Console.WriteLine($"[INFO] {DateTime.Now:HH:mm:ss} - {message}");
    }

    /// <summary>
    /// Logs success messages.
    /// </summary>
    private void LogSuccess(string message)
    {
        Console.WriteLine($"[SUCCESS] {DateTime.Now:HH:mm:ss} - {message}");
    }

    /// <summary>
    /// Logs error messages.
    /// </summary>
    private void LogError(string message)
    {
        Console.WriteLine($"[ERROR] {DateTime.Now:HH:mm:ss} - {message}");
    }

    /// <summary>
    /// Logs warning messages.
    /// </summary>
    private void LogWarning(string message)
    {
        Console.WriteLine($"[WARN] {DateTime.Now:HH:mm:ss} - {message}");
    }

    /// <summary>
    /// Retrieves PGO settings from application configuration.
    /// </summary>
    private static PGOSettings GetPGOSettings()
    {
        var configuration = AppSettings.GetDefault();
        return configuration.GetSection(PgoSettingsSection).Get<PGOSettings>()
            ?? throw new InvalidOperationException(
                $"PGOSettings section not found in appsettings.json. " +
                $"Ensure all required PGO configuration is present.");
    }

    #endregion
}
