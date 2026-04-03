namespace Tests;

using BugSweeper.Tests;
using Configuration.PGO;
using Controllers;
using Facades;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using Providers.StatusDatabase;
using Services;
using System.Drawing;
using System.Runtime.Versioning;

/// <summary>
/// Copied MysticRise-style game rules capture test, adapted to this project's namespaces.
/// </summary>
[TestFixture]
[SupportedOSPlatform("windows")]
internal class GameRulesCaptureTest : EgmTestBase
{
    private const string OutputSeparator = "========================================";
    private const string PgoSettingsSection = "PGOSettings";

    private PGOSettings pgoSettings = null!;

    [SetUp]
    public void SetUp()
    {
        pgoSettings = GetPGOSettingsFromAppSettings();
        LogConfiguration();
    }

    [Test, Explicit]
    public async Task TestScreenshotMethods()
    {
        LogTestStart("TestScreenshotMethods", "Diagnostic checks for screenshot APIs");

        try
        {
            LogInfo("Test 1: Egm.Api.GetScreenEgmImage fallback capture");
            using (var image = GetScreenBitmapWithFallback())
            {
                if (image != null)
                {
                    Directory.CreateDirectory(pgoSettings.ScreenshotsDirectory);
                    var testPath = Path.Combine(pgoSettings.ScreenshotsDirectory, "test_egm_api.jpg");
                    image.Save(testPath);
                    LogSuccess($"Saved diagnostic screenshot: {testPath}");
                }
                else
                {
                    LogWarning("Fallback capture returned null image");
                }
            }

            LogInfo("Test 2: ScreenshotFacade.GetScreenshotsAsync");
            var utpService = new UtpCommandService(Utp);
            var screenshotFacade = new ScreenshotFacade(utpService);
            var images = await screenshotFacade.GetScreenshotsAsync();
            if (images.Length > 0)
            {
                Directory.CreateDirectory(pgoSettings.ScreenshotsDirectory);
                var testPath = Path.Combine(pgoSettings.ScreenshotsDirectory, "test_facade.jpg");
                images[0].Save(testPath);
                LogSuccess($"Saved facade screenshot: {testPath}");
            }
            else
            {
                LogWarning("ScreenshotFacade returned an empty image array");
            }

            foreach (var img in images)
                img.Dispose();

            LogSuccess("Diagnostic screenshot tests completed");
        }
        catch (Exception ex)
        {
            LogError($"Diagnostic screenshot tests failed: {ex.Message}");
            throw;
        }
    }

    [Test, Explicit]
    public async Task CaptureGameRulesSingleLanguage()
    {
        LogTestStart("CaptureGameRulesSingleLanguage", "Capture game rules pages for one configured language");

        try
        {
            var enabledLanguages = pgoSettings.EnabledLanguages ?? [];
            if (enabledLanguages.Length == 0)
                throw new InvalidOperationException("EnabledLanguages is not configured in appsettings.json");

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
                LogError("UTP connection timeout. Ensure EGM is running and responsive.");
                throw;
            }

            LogSuccess($"Game rules capture completed for {language}");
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

    private async Task CaptureGameRulesForLanguageAsync(string language)
    {
        var languageFolderName = language.Replace("-", "_").ToUpperInvariant();
        var languagePath = Path.Combine(pgoSettings.ScreenshotsDirectory, languageFolderName);
        Directory.CreateDirectory(languagePath);

        var utpService = new UtpCommandService(Utp);
        var gameRulesFacade = new GameRulesFacade(utpService);
        var buttonsFacade = new ButtonsFacade(utpService);
        var statusDatabaseFacade = new StatusDatabaseFacade(utpService);

        var gameRulesController = new GameRulesController(gameRulesFacade, buttonsFacade);
        var gameRulesProvider = new GameRulesStatusProvider(statusDatabaseFacade);

        LogInfo("Entering game rules...");
        var enterAttempts = 0;
        const int maxEnterAttempts = 3;
        while (enterAttempts < maxEnterAttempts)
        {
            try
            {
                await gameRulesController.EnterGameRulesAsync();
                break;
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

        await Task.Delay(5000);

        var totalPages = await gameRulesProvider.GetGameRulePagesAsync();
        LogInfo($"Found {totalPages} game rules page(s)");

        for (var pageNum = 1; pageNum <= totalPages; pageNum++)
        {
            try
            {
                var isPaylinePage = pgoSettings.PaylinePageNumbers?.Contains(pageNum) == true;

                if (isPaylinePage)
                {
                    LogInfo($"Page {pageNum} configured as payline page, capturing subpages...");
                    await CapturePaylineSubpagesForPageAsync(pageNum, languagePath, gameRulesController, gameRulesProvider);
                }
                else
                {
                    using var bitmap = GetScreenBitmapWithFallback();
                    if (bitmap != null)
                    {
                        var filePath = Path.Combine(languagePath, $"{BuildScreenFileName(pageNum)}.jpg");
                        bitmap.Save(filePath);
                        LogInfo($"Captured page {pageNum}/{totalPages}: {filePath}");
                    }
                    else
                    {
                        LogWarning($"Skipping page {pageNum}: screenshot capture returned no image");
                    }
                }

                if (pageNum < totalPages)
                {
                    await gameRulesController.NavigateToNextGameRulesPageAsync();
                    await Task.Delay(3000);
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

        await gameRulesController.ExitGameRulesAsync();
        LogSuccess($"Captured {totalPages} pages for {language}");
    }

    private async Task CapturePaylineSubpagesForPageAsync(
        int pageNum,
        string languagePath,
        GameRulesController gameRulesController,
        GameRulesStatusProvider gameRulesProvider)
    {
        var paylinePageCount = await gameRulesProvider.GetPaylinePageCountAsync();
        if (paylinePageCount <= 1)
        {
            LogInfo($"No payline subpages detected for page {pageNum}");
            return;
        }

        LogInfo($"Found {paylinePageCount} payline subpage(s) for page {pageNum}");
        await Task.Delay(3000);

        for (var paylineNum = 1; paylineNum <= paylinePageCount; paylineNum++)
        {
            using var bitmap = GetScreenBitmapWithFallback();
            if (bitmap != null)
            {
                var filePath = Path.Combine(languagePath, $"{BuildPaylineFileName(pageNum, paylineNum)}.jpg");
                bitmap.Save(filePath);
                LogInfo($"Captured payline {paylineNum}/{paylinePageCount}: {filePath}");
            }
            else
            {
                LogWarning($"Skipping payline {paylineNum}: screenshot capture returned no image");
            }

            if (paylineNum < paylinePageCount)
            {
                int? previousStep = null;
                try
                {
                    previousStep = await gameRulesProvider.GetCurrentPaylinePageAsync();
                }
                catch (Exception ex)
                {
                    LogInfo($"Unable to read current payline step before navigation: {ex.GetType().Name}: {ex.Message}");
                }

                await gameRulesController.NavigateToNextPaylinePageAsync();

                var changed = await WaitForPaylineStepChangeAsync(gameRulesProvider, previousStep);
                if (!changed)
                    await Task.Delay(2000);
            }
        }
    }

    private Bitmap? GetScreenBitmapWithFallback()
    {
        try
        {
            return (Bitmap)Egm.Api.GetScreenEgmImage(crop: true).MainScreen;
        }
        catch
        {
            try
            {
                return (Bitmap)Egm.Api.GetScreenEgmImage(crop: false).MainScreen;
            }
            catch (Exception ex)
            {
                LogError($"Screenshot capture failed: {ex.GetType().Name}: {ex.Message}");
                return null;
            }
        }
    }

    private static async Task<bool> WaitForPaylineStepChangeAsync(
        GameRulesStatusProvider gameRulesProvider,
        int? previousStep,
        int timeoutMs = 5000,
        int pollMs = 250)
    {
        if (!previousStep.HasValue)
            return false;

        var elapsed = 0;
        while (elapsed < timeoutMs)
        {
            try
            {
                var currentStep = await gameRulesProvider.GetCurrentPaylinePageAsync();
                if (currentStep != previousStep.Value)
                    return true;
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

    private static string BuildUtpModuleUnavailableMessage(Exception exception)
    {
        return "UTP module unavailable (ModuleDisabled/ModuleNotFound). This is an EGM environment issue, not a script issue. " +
               $"Verify the target game build has required UTP modules enabled. Details: {GetModuleUnavailableDetails(exception)}";
    }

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

    private string BuildScreenFileName(int pageNumber)
    {
        var baseName = string.IsNullOrWhiteSpace(pgoSettings.ScreenshotBaseName)
            ? "GameRules_Page"
            : pgoSettings.ScreenshotBaseName;

        return $"{baseName}-Screen{pageNumber:00}";
    }

    private string BuildPaylineFileName(int screenNumber, int paylineNumber)
    {
        var baseName = string.IsNullOrWhiteSpace(pgoSettings.ScreenshotBaseName)
            ? "GameRules_Page"
            : pgoSettings.ScreenshotBaseName;

        var paylineLetter = Convert.ToChar('A' + (paylineNumber - 1));
        return $"{baseName}-Screen{screenNumber:00}-{paylineLetter}";
    }

    private static PGOSettings GetPGOSettingsFromAppSettings()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        return configuration.GetSection(PgoSettingsSection).Get<PGOSettings>()
            ?? throw new InvalidOperationException("Failed to load PGOSettings section from appsettings.json");
    }

    private void LogConfiguration()
    {
        Console.WriteLine(OutputSeparator);
        Console.WriteLine("MYSTIC RISE GAME RULES CAPTURE - CONFIGURATION");
        Console.WriteLine(OutputSeparator);
        Console.WriteLine($"Screenshots Directory : {pgoSettings.ScreenshotsDirectory}");
        Console.WriteLine($"Game Type             : {pgoSettings.GameType}");
        Console.WriteLine($"Enabled Languages     : {string.Join(", ", pgoSettings.EnabledLanguages)}");
        Console.WriteLine($"Screenshot Base Name  : {pgoSettings.ScreenshotBaseName ?? "(default)"}");
        Console.WriteLine($"Payline Pages         : {string.Join(", ", pgoSettings.PaylinePageNumbers ?? [])}");
        Console.WriteLine(OutputSeparator);
    }

    private void LogTestStart(string testName, string description)
    {
        Console.WriteLine();
        Console.WriteLine(OutputSeparator);
        Console.WriteLine($"TEST      : {testName}");
        Console.WriteLine($"DESC      : {description}");
        Console.WriteLine($"STARTED   : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine(OutputSeparator);
    }

    private void LogInfo(string message) =>
        Console.WriteLine($"[INFO]    {DateTime.Now:HH:mm:ss}  {message}");

    private void LogSuccess(string message) =>
        Console.WriteLine($"[OK]      {DateTime.Now:HH:mm:ss}  {message}");

    private void LogWarning(string message) =>
        Console.WriteLine($"[WARN]    {DateTime.Now:HH:mm:ss}  {message}");

    private void LogError(string message) =>
        Console.WriteLine($"[ERROR]   {DateTime.Now:HH:mm:ss}  {message}");
}
