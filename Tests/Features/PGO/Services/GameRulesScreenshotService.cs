namespace Tests.Features.PGO.Services;


using System.Threading.Tasks;

/// <summary>
/// Handles screenshot capture for game rules pages, including payline navigation.
/// </summary>
/// <param name="gameRulesController">Controller for navigating and querying game rules.</param>
/// <param name="gameRulesProvider">Provider for game rules data and page information.</param>
/// <param name="screenshotService">Manager for capturing screenshots.</param>
/// <param name="directoryService">Service for building screenshot file paths.</param>
/// <param name="fileNameService">Service for building screenshot file names.</param>
public class GameRulesScreenshotService(
    GameRulesController gameRulesController,
    GameRulesStatusProvider gameRulesProvider,
    PGOScreenshotService screenshotService,
    PGODirectoryService directoryService,
    PGOScreenshotFileNameService fileNameService)
{
    #region Constants

    // Timing (delays)
    private const int PollingDelayMs = 100;
    private const int PageNavigationDelayMs = 2000;
    private const int PageRenderDelayMs = 5000;
    private const int GameRulesInitDelayMs = 5000;

    // Game rules page requirements
    private const int MinimumGameRulePages = 1;
    private const int FirstPaylinePage = 0;

    // Screenshot type
    private const string GameRulesType = "GameRules";

    #endregion

    #region Public Methods

    /// <summary>
    /// Captures screenshots for all game rules pages, including payline subpages if present.
    /// </summary>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="snippetName">The snippet name for organizing screenshots.</param>
    public async Task CaptureAsync(string denominationFolder, string language, string imageName, string snippetName)
    {
        var numberOfPages = await gameRulesProvider.GetGameRulePagesAsync();
        ValidateGameRulePages(numberOfPages);

        await ResetPaylineInfoAsync(numberOfPages);

        await gameRulesController.EnterGameRulesAsync();
        
        // Wait for game rules UI to fully initialize before capturing
        await Task.Delay(GameRulesInitDelayMs);
        
        await CaptureAllGameRulePagesAsync(numberOfPages, denominationFolder, language, imageName, snippetName);
        await gameRulesController.ExitGameRulesAsync();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Resets payline information by navigating through all game rules pages.
    /// </summary>
    /// <param name="numberOfPages">Total number of game rules pages.</param>
    private async Task ResetPaylineInfoAsync(int numberOfPages)
    {
        await gameRulesController.EnterGameRulesAsync();

        for (var currentPage = 1; currentPage <= numberOfPages; currentPage++)
        {
            await Task.Delay(PollingDelayMs);
            await gameRulesController.NavigateToNextGameRulesPageAsync();
        }

        await gameRulesController.ExitGameRulesAsync();
    }

    /// <summary>
    /// Captures screenshots for each game rules page and handles payline subpages if required.
    /// </summary>
    /// <param name="numberOfPages">Total number of game rules pages.</param>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="snippetName">The snippet name for organizing screenshots.</param>
    private async Task CaptureAllGameRulePagesAsync(
        int numberOfPages,
        string denominationFolder,
        string language,
        string imageName,
        string snippetName)
    {
        var paylineCount = await gameRulesProvider.GetPaylinePageCountAsync();
        var requiresPaylineHandling = await ShouldHandlePaylineSubpagesAsync(paylineCount);

        for (var currentPage = 1; currentPage <= numberOfPages; currentPage++)
        {
            var gameRulesFolderPath = directoryService.BuildScreenshotPath(GameRulesType, language, denominationFolder, snippetName);
            var filename = fileNameService.BuildGameRulesFilename(
                gameRulesFolderPath,
                imageName,
                currentPage,
                null,
                language);

            // Wait for page render before capturing
            await Task.Delay(PageRenderDelayMs);
            await screenshotService.CaptureAsync(filename);

            if (await gameRulesProvider.GetCurrentPaylinePageAsync() == FirstPaylinePage && requiresPaylineHandling)
            {
                await CapturePaylineSubpagesAsync(currentPage, paylineCount, denominationFolder, language, imageName, snippetName);
            }

            if (currentPage < numberOfPages)
            {
                await gameRulesController.NavigateToNextGameRulesPageAsync();
                // Wait for navigation to complete and page to render
                await Task.Delay(PageNavigationDelayMs);
            }
        }
    }

    /// <summary>
    /// Determines if payline subpages should be handled based on payline count.
    /// </summary>
    /// <param name="paylineCount">Total number of payline subpages.</param>
    /// <returns>True if payline subpages should be handled; otherwise, false.</returns>
    private async Task<bool> ShouldHandlePaylineSubpagesAsync(int paylineCount)
    {
        switch (paylineCount)
        {
            case 0:
            case 1:
                return false;
            default:
                await gameRulesController.NavigateToNextPaylinePageAsync();
                return true;
        }
    }

    /// <summary>
    /// Captures screenshots for each payline subpage.
    /// </summary>
    /// <param name="currentPage">The current game rules page index.</param>
    /// <param name="totalSteps">Total number of payline subpages.</param>
    /// <param name="denominationFolder">The folder for the denomination.</param>
    /// <param name="language">The language code.</param>
    /// <param name="imageName">The base name for the image file.</param>
    /// <param name="snippetName">The snippet name for organizing screenshots.</param>
    private async Task CapturePaylineSubpagesAsync(
        int currentPage,
        int totalSteps,
        string denominationFolder,
        string language,
        string imageName,
        string snippetName)
    {
        // Wait for first payline page to render
        await Task.Delay(PageNavigationDelayMs);

        for (var step = 1; step < totalSteps; step++)
        {
            var gameRulesFolderPath = directoryService.BuildScreenshotPath(GameRulesType, language, denominationFolder, snippetName);
            var filename = fileNameService.BuildGameRulesFilename(
                gameRulesFolderPath,
                imageName,
                currentPage,
                step,
                language);

            // Wait for payline page render before capturing
            await Task.Delay(PageRenderDelayMs);
            await screenshotService.CaptureAsync(filename);

            if (step < totalSteps - 1)
            {
                await gameRulesController.NavigateToNextPaylinePageAsync();
                // Wait for payline page navigation to complete
                await Task.Delay(PageNavigationDelayMs);
            }
        }
    }

    /// <summary>
    /// Validates that the number of game rule pages is at least the minimum required.
    /// </summary>
    /// <param name="numberOfPages">Total number of game rules pages.</param>
    /// <exception cref="InvalidOperationException">Thrown if the number of pages is less than the minimum required.</exception>
    private static void ValidateGameRulePages(int numberOfPages)
    {
        if (numberOfPages < MinimumGameRulePages)
        {
            throw new InvalidOperationException(
                $"Expected at least {MinimumGameRulePages} game rule page, but found {numberOfPages}");
        }
    }

    #endregion
}