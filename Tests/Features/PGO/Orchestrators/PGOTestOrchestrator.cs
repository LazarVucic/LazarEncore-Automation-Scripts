namespace Tests.Features.PGO.Orchestrators;

using Features.PGO.Services;


using System.Collections.Generic;
using System.Threading.Tasks;

/// <summary>
/// High-level orchestrator for the PGO screenshot capture workflow.
/// Coordinates language selection, denomination verification, and delegates to specialized services.
/// </summary>
/// <param name="imageName">The base image name for screenshots.</param>
/// <param name="themeName">The theme name for the test run.</param>
/// <param name="languageMenuController">Controller for language selection and queries.</param>
/// <param name="denomController">Controller for denomination selection and paytable verification.</param>
/// <param name="configurationStatusProvider">Provider for games configuration.</param>
/// <param name="paytableProvider">Provider for paytable data and operations.</param>
/// <param name="gameRulesService">Service for capturing game rules screenshots.</param>
/// <param name="baseGameService">Service for capturing base game screenshots.</param>
/// <param name="bonusGameService">Service for capturing bonus game screenshots.</param>
public class PGOTestOrchestrator(
    string imageName,
    string themeName,
    LanguageMenuController languageMenuController,
    DenomController denomController,
    ConfigurationStatusProvider configurationStatusProvider,
    PaytableProvider paytableProvider,
    GameRulesScreenshotService gameRulesService,
    BaseGameScreenshotService baseGameService,
    BonusGameScreenshotService bonusGameService)
{
    #region Public Methods

    /// <summary>
    /// Executes the full PGO capture workflow: iterates through all enabled languages and denominations,
    /// capturing screenshots for game rules, base game, and bonus game.
    /// </summary>
    /// <param name="snippetFiles">List of XML snippet files to process.</param>
    public async Task ExecutePGOCaptureAsync(List<string> snippetFiles)
    {
        var enabledLanguages = await configurationStatusProvider.GetEnabledLanguagesAsync();
        
        foreach (var language in enabledLanguages)
        {
            await languageMenuController.SelectLanguageAsync(language);
            
            foreach (var snippetFile in snippetFiles)
            {
                await ProcessSnippetAsync(snippetFile, language);
            }
        }
    }

    /// <summary>
    /// Captures game rules screenshots for a single language without snippet execution.
    /// Selects the first enabled denomination and captures all game rules pages.
    /// </summary>
    /// <param name="language">The language code to capture game rules for.</param>
    public async Task CaptureGameRulesForLanguageAsync(string language)
    {
        await languageMenuController.SelectLanguageAsync(language);
        
        // Select first enabled denomination
        var enabledPaytables = await configurationStatusProvider.GetEnabledPaytablesAsync();
        if (enabledPaytables.Count > 0)
        {
            await denomController.SelectEnabledDenomByPaytableAsync(enabledPaytables[0]);
        }
        
        var denominationFolder = await BuildDenominationFolderAsync();
        await gameRulesService.CaptureAsync(denominationFolder, language, imageName, "GameRules");
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Processes a single snippet file for a given language, capturing all required screenshots.
    /// </summary>
    /// <param name="snippetFile">The XML snippet file to process.</param>
    /// <param name="language">The language code to use for capture.</param>
    private async Task ProcessSnippetAsync(string snippetFile, string language)
    {
        var (snippetData, bonusReels) = LoadSnippetInformation(snippetFile);
        
        await denomController.SelectEnabledDenomByPaytableAsync(snippetData.Avvs[0]);
        var denominationFolder = await BuildDenominationFolderAsync();

        await CaptureAllScreenshotsAsync(snippetFile, bonusReels, denominationFolder, language, snippetData);
    }

    /// <summary>
    /// Loads snippet data and bonus reel information from the XML file.
    /// </summary>
    /// <param name="snippetFile">The XML snippet file to process.</param>
    /// <returns>A tuple containing the loaded snippet data and bonus reels.</returns>
    private static (SnippetData snippetData, List<int> bonusReels) LoadSnippetInformation(string snippetFile)
    {
        var snippetData = SnippetXmlParser.LoadSnippetData(snippetFile);
        var bonusReels = SnippetXmlParser.GetBonusReelsFromXml(snippetFile);
        return (snippetData!, bonusReels!);
    }

    /// <summary>
    /// Captures all screenshots for each snippet in the provided snippet data, including game rules, base game, and bonus game.
    /// </summary>
    /// <param name="snippetFile">The XML snippet file path used for bonus game screenshot capture.</param>
    /// <param name="bonusReels">The list of bonus reel stop positions for the bonus game.</param>
    /// <param name="denominationFolder">The folder name representing the current denomination and theme.</param>
    /// <param name="language">The language code for the current capture session.</param>
    /// <param name="snippetData">The snippet data containing all snippets to process for screenshot capture.</param>
    private async Task CaptureAllScreenshotsAsync(
        string snippetFile, 
        List<int> bonusReels, 
        string denominationFolder, 
        string language,
        SnippetData snippetData)
    {
        foreach(var snippet in snippetData.Snippets)
        {
            await gameRulesService.CaptureAsync(denominationFolder, language, imageName, snippet);
            await baseGameService.CaptureAsync(denominationFolder, language, imageName, snippet);
            await bonusGameService.CaptureAsync(snippetFile, bonusReels, denominationFolder, language, imageName, snippet);
        }
    }

    /// <summary>
    /// Builds the denomination folder name using the current theme and active paytable.
    /// </summary>
    /// <returns>The denomination folder name.</returns>
    private async Task<string> BuildDenominationFolderAsync()
    {
        var activePaytable = await paytableProvider.GetActivePaytableAsync();
        return $"{themeName}_{activePaytable}";
    }

    #endregion
}