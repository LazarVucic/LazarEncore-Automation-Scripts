namespace Tests.Services.PGO;

using Controllers;
using Orchestrators;
using System.Threading.Tasks;

/// <summary>
/// Handles screenshot capture for base game.
/// </summary>
/// <param name="gameplayOrchestrator">Orchestrator for managing gameplay actions.</param>
/// <param name="gameSpeedController">Controller for adjusting game speed during capture.</param>
/// <param name="screenshotService">Service for capturing and saving screenshots.</param>
/// <param name="directoryService">Service for building screenshot directory paths.</param>
/// <param name="fileNameService">Service for building screenshot file names.</param>
public class BaseGameScreenshotService(
    GameplayOrchestrator gameplayOrchestrator,
    GameSpeedController gameSpeedController,
    PGOScreenshotService screenshotService,
    PGODirectoryService directoryService,
    PGOScreenshotFileNameService fileNameService)
{
    #region Constants

    private const string BaseGameType = "BaseGame";

    #endregion

    #region Public Methods

    /// <summary>
    /// Captures a screenshot for the base game after completing a game round.
    /// </summary>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="descriptor">The paytable descriptor to include in the filename.</param>
    /// <param name="snippetName">The snippet name for organizing screenshots.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task CaptureAsync(string denominationFolder, string language, string imageName, string descriptor, string snippetName)
    {
        await gameplayOrchestrator.EnsureCreditsAsync();

        await gameplayOrchestrator.StartGameAsync();
        await gameSpeedController.IncreaseSpeedAsync();

        await gameplayOrchestrator.WaitForGameCompletionAsync();
        await gameSpeedController.DecreaseSpeedAsync();

        var screenshotPath = directoryService.BuildScreenshotPath(BaseGameType, language, denominationFolder, snippetName);
        var baseFilename = fileNameService.BuildBaseGameFilename(screenshotPath, imageName, descriptor, language);
        var topperFilename = fileNameService.BuildBaseGameTopperFilename(screenshotPath, imageName, descriptor, language);

        await screenshotService.CaptureAsync(baseFilename, topperFilename);
    }

    #endregion
}
