namespace Tests.Services.PGO;

using Controllers;
using Orchestrators;
using System.Threading.Tasks;
using Facades;

/// <summary>
/// Handles automated screenshot capture for bonus games, including snippet activation, reel validation, and file management.
/// </summary>
/// <param name="gameplayOrchestrator">Orchestrates gameplay actions and snippet activation.</param>
/// <param name="gameSpeedController">Controls game speed for efficient automation.</param>
/// <param name="screenshotService">Captures and saves screenshots.</param>
/// <param name="directoryService">Builds screenshot directory paths.</param>
/// <param name="fileNameService">Generates screenshot file names.</param>
/// <param name="reelWaitService">Service for waiting until reels are stationary.</param>
/// <param name="selfPlayFacade">Controls self-play automation state.</param>
/// <param name="subFeaturesToCapture">
/// Optional set of feature type names (see <see cref="Constants.GGA.FeatureTypes"/>) that should
/// trigger a sub-bonus screenshot when first encountered during game completion. When null, no
/// sub-bonus screenshots are taken.
/// </param>
public class BonusGameScreenshotService(
    GameplayOrchestrator gameplayOrchestrator,
    GameSpeedController gameSpeedController,
    PGOScreenshotService screenshotService,
    PGODirectoryService directoryService,
    PGOScreenshotFileNameService fileNameService,
    ReelWaitService reelWaitService,
    SelfPlayFacade selfPlayFacade,
    IReadOnlySet<string>? subFeaturesToCapture = null)
{

    #region Constants

    private const int SubStatePollingDelayMs = 500;
    private const string BonusGameType = "BonusGame";

    #endregion

    #region Public Methods

    /// <summary>
    /// Captures a screenshot for the bonus game after activating a snippet and validating reels.
    /// </summary>
    /// <param name="snippetName">The name of the snippet to activate and start.</param>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="descriptor">The paytable descriptor to include in the filename.</param>
    /// <param name="screenNumber">The screen number to use for this capture. Defaults to 1.</param>
    /// <returns>The next available screen number after all captures (accounts for sub-bonus screens taken).</returns>
    public async Task<int> CaptureAsync(
        string snippetName,
        string denominationFolder,
        string language,
        string imageName,
        string descriptor,
        int screenNumber = 1)
    {
        await gameplayOrchestrator.EnsureCreditsAsync();
        await gameplayOrchestrator.ActivateAndStartSnippetAsync(snippetName);
        return await WaitForBonusGameAndCaptureAsync(denominationFolder, language, imageName, descriptor, snippetName, screenNumber);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Waits for the bonus game to start, validates reels, and captures the screenshot.
    /// </summary>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="descriptor">The paytable descriptor to include in the filename.</param>
    /// <param name="snippetName">The snippet name for organizing screenshots.</param>
    /// <param name="screenNumber">The screen number to use for the initial bonus capture.</param>
    /// <returns>The next available screen number after all captures in this call.</returns>
    private async Task<int> WaitForBonusGameAndCaptureAsync(
        string denominationFolder,
        string language,
        string imageName,
        string descriptor,
        string snippetName,
        int screenNumber)
    {
        await gameSpeedController.IncreaseSpeedAsync();
        await gameplayOrchestrator.WaitForBonusGameAndStartAsync();
        await reelWaitService.WaitForReelsStationaryAsync();

        var screenshotPath = directoryService.BuildScreenshotPath(BonusGameType, language, denominationFolder, snippetName);
        var bonusFilename = fileNameService.BuildBonusGameFilename(screenshotPath, imageName, descriptor, language, screenNumber);
        var topperFilename = fileNameService.BuildBonusGameTopperFilename(screenshotPath, imageName, descriptor, language, screenNumber);

        await selfPlayFacade.SetSelfPlayAsync(false);

        await gameSpeedController.DecreaseSpeedAsync();
        await screenshotService.CaptureAsync(bonusFilename, topperFilename);
        await gameSpeedController.IncreaseSpeedAsync();

        var subBonusScreenNumber = screenNumber + 1;
        await gameplayOrchestrator.WaitForGameCompletionAsync(
            onFirstSeenFeature: async (_) =>
            {
                subBonusScreenNumber = await CaptureSubBonusAsync(screenshotPath, imageName, descriptor, language, subBonusScreenNumber);
            },
            featuresToCapture: subFeaturesToCapture);
        await gameSpeedController.DecreaseSpeedAsync();
        return subBonusScreenNumber;
    }

    /// <summary>
    /// Captures a sub-bonus screenshot for the given screen number and returns the next screen number.
    /// </summary>
    /// <param name="screenshotPath">The directory path where the screenshot will be saved.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="descriptor">The paytable descriptor to include in the filename.</param>
    /// <param name="language">The language code.</param>
    /// <param name="screenNumber">The screen number to use for this capture.</param>
    /// <returns>The next available screen number after this capture.</returns>
    private async Task<int> CaptureSubBonusAsync(string screenshotPath, string imageName, string descriptor, string language, int screenNumber)
    {
        await Task.Delay(SubStatePollingDelayMs);
        var subBonusFilename = fileNameService.BuildBonusGameFilename(screenshotPath, imageName, descriptor, language, screenNumber);
        var subBonusTopperFilename = fileNameService.BuildBonusGameTopperFilename(screenshotPath, imageName, descriptor, language, screenNumber);

        await gameSpeedController.DecreaseSpeedAsync();
        await screenshotService.CaptureAsync(subBonusFilename, subBonusTopperFilename);
        await gameSpeedController.IncreaseSpeedAsync();

        return screenNumber + 1;
    }

    #endregion
}
