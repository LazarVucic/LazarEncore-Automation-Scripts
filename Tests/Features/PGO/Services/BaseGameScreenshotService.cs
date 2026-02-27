namespace Tests.Features.PGO.Services;



using System.Threading.Tasks;

/// <summary>
/// Handles screenshot capture for base game.
/// </summary>
/// <param name="gameplayOrchestrator">Controller for orchestrating gameplay actions.</param>
/// <param name="screenshotService">Manager for capturing screenshots.</param>
/// <param name="directoryService">Service for building screenshot file paths.</param>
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
    private const int PreScreenshotDelayMs = 2000;

    #endregion

    #region Public Methods

    /// <summary>
    /// Captures a screenshot for the base game after completing a game round.
    /// </summary>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="snippetName">The snippet name for organizing screenshots.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task CaptureAsync(string denominationFolder, string language, string imageName , string snippetName)
    {
        await gameplayOrchestrator.EnsureCreditsAsync();

        await gameplayOrchestrator.StartGameAsync();
        await gameSpeedController.IncreaseSpeedAsync();

        await gameplayOrchestrator.WaitForGameCompletionAsync();
        await gameSpeedController.DecreaseSpeedAsync();

        // Brief delay to ensure screen is fully rendered before capturing
        await Task.Delay(PreScreenshotDelayMs);

        var screenshotPath = directoryService.BuildScreenshotPath(BaseGameType, language, denominationFolder, snippetName);
        var baseFilename = fileNameService.BuildBaseGameFilename(screenshotPath, imageName, language);
        var topperFilename = fileNameService.BuildBaseGameTopperFilename(screenshotPath, imageName, language);

        await screenshotService.CaptureAsync(baseFilename, topperFilename);
    }

    #endregion
}
