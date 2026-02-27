namespace Tests.Features.PGO.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

/// <summary>
/// Handles screenshot capture for bonus game, including snippet seeding and reel validation.
/// </summary>
/// <param name="gameplayOrchestrator">Controller for orchestrating gameplay actions.</param>
/// <param name="gameSpeedController">Controller for adjusting game speed.</param>
/// <param name="freeGameProvider">Provider for Free Game information.</param>
/// <param name="reelsValidator">Controller for validating reel stop positions.</param>
/// <param name="screenshotService">Manager for capturing screenshots.</param>
/// <param name="directoryService">Service for screenshot file paths.</param>
/// <param name="fileNameService">Service for screenshot file names.</param>
public class BonusGameScreenshotService(
    GameplayOrchestrator gameplayOrchestrator,
    GameSpeedController gameSpeedController,
    FreeGameStatusProvider freeGameProvider,
    ReelsValidator reelsValidator,
    PGOScreenshotService screenshotService,
    PGODirectoryService directoryService,
    PGOScreenshotFileNameService fileNameService)
{

    #region Constants

    private const int PollingDelayMs = 100;
    private const int PreScreenshotDelayMs = 2000;
    private const string BonusGameType = "BonusGame";

    #endregion

    #region Public Methods

    /// <summary>
    /// Captures a screenshot for the bonus game after seeding a snippet and validating reels.
    /// </summary>
    /// <param name="snippetFilePath">Path to the snippet XML file.</param>
    /// <param name="bonusReels">Expected bonus reel stop positions.</param>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="snippetName">The snippet name for organizing screenshots.</param>
    public async Task CaptureAsync(
        string snippetFilePath, 
        List<int> bonusReels,
        string denominationFolder, 
        string language,
        string imageName,
        string snippetName)
    {
        if (bonusReels == null || bonusReels.Count == 0)
        {
            throw new InvalidOperationException($"No bonus reels found in snippet file: {snippetFilePath}");
        }

        await gameplayOrchestrator.EnsureCreditsAsync();
        await gameplayOrchestrator.SeedSnippetAndStartGameAsync(snippetFilePath);
        await WaitForBonusGameAndCaptureAsync(bonusReels, denominationFolder, language, imageName, snippetName);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Waits for the bonus game to start, validates reels, and captures the screenshot.
    /// </summary>
    /// <param name="bonusReels">Expected bonus reel stop positions.</param>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    private async Task WaitForBonusGameAndCaptureAsync(
        List<int> bonusReels, 
        string denominationFolder, 
        string language,
        string imageName,
        string snippetName)
    {
        await gameSpeedController.IncreaseSpeedAsync();
        await gameplayOrchestrator.WaitForBonusGameAndStartAsync();

        /// The reel validation includes polling to ensure the reels match the expected bonus positions.
        /// This is necessary because the game state may transition to a bonus state before the bonus reels
        /// are fully visible and playable, as some bonus games take longer to transition than others.
        var currentReels = await reelsValidator.ValidateReelsAsync(bonusReels);
        while (!currentReels)
        {
            await Task.Delay(PollingDelayMs);
            currentReels = await reelsValidator.ValidateReelsAsync(bonusReels);
        }

        // If bonus game includes free games, let first game complete to capture screenshot
        if (await freeGameProvider.GetNumSpinsAsync() > 0)
        {
            while (await freeGameProvider.GetSpinCounterAsync() < 1)
            {
                await Task.Delay(PollingDelayMs);
            }
        }
    
        await gameSpeedController.DecreaseSpeedAsync();

        // Brief delay to ensure bonus game screen is fully rendered before capturing
        await Task.Delay(PreScreenshotDelayMs);

        var screenshotPath = directoryService.BuildScreenshotPath(BonusGameType, language, denominationFolder, snippetName);
        var bonusFilename = fileNameService.BuildBonusGameFilename(screenshotPath, imageName, language);
        var topperFilename = fileNameService.BuildBonusGameTopperFilename(screenshotPath, imageName, language);

        await screenshotService.CaptureAsync(bonusFilename, topperFilename);

        await gameSpeedController.IncreaseSpeedAsync();
        await gameplayOrchestrator.WaitForGameCompletionAsync();
        await gameSpeedController.DecreaseSpeedAsync();
    }

    #endregion
}
