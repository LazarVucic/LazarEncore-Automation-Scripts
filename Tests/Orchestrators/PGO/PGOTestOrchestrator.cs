namespace Tests.Orchestrators.PGO;

using Controllers;
using Models;
using Providers;
using Providers.StatusDatabase;
using Services.PGO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Utilities;

#region Orchestrator

/// <summary>
/// High-level orchestrator for the PGO screenshot capture workflow.
/// Coordinates language selection, denomination verification, and delegates to specialized services.
/// </summary>
/// <param name="imageName">The base image name for screenshots.</param>
/// <param name="themeName">The theme name for the test run.</param>
/// <param name="languageMenuController">Controller for language selection and queries.</param>
/// <param name="denomController">Controller for denomination selection and paytable verification.</param>
/// <param name="gameplayOrchestrator">Orchestrator for gameplay workflows including snippet operations.</param>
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
    GameplayOrchestrator gameplayOrchestrator,
    ConfigurationStatusProvider configurationStatusProvider,
    PaytableProvider paytableProvider,
    GameRulesScreenshotService gameRulesService,
    BaseGameScreenshotService baseGameService,
    BonusGameScreenshotService bonusGameService,
    IReadOnlyDictionary<string, string> paytableDescriptors)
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

    #endregion

    #region Private Methods

    /// <summary>
    /// Processes a single snippet file for a given language, capturing all required screenshots.
    /// </summary>
    /// <param name="snippetFile">The XML snippet file to process.</param>
    /// <param name="language">The language code to use for capture.</param>
    private async Task ProcessSnippetAsync(string snippetFile, string language)
    {
        var snippetData = SnippetXmlParser.LoadSnippetData(snippetFile);

        await denomController.SelectEnabledDenomByPaytableAsync(snippetData.Avvs[0]);
        var denominationFolder = await BuildDenominationFolderAsync();

        await CaptureAllScreenshotsAsync(snippetFile, denominationFolder, language, snippetData);
    }

    /// <summary>
    /// Captures all screenshots for each snippet in the provided snippet data, including game rules, base game, and bonus game.
    /// </summary>
    /// <param name="snippetFile">The XML snippet file path used for uploading snippets.</param>
    /// <param name="denominationFolder">The folder name representing the current denomination and theme.</param>
    /// <param name="language">The language code for the current capture session.</param>
    /// <param name="snippetData">The snippet data containing all snippets to process for screenshot capture.</param>
    private async Task CaptureAllScreenshotsAsync(
        string snippetFile, 
        string denominationFolder, 
        string language,
        SnippetData snippetData)
    {
        // Upload the XML file once (contains all snippets)
        await gameplayOrchestrator.UploadSnippetAsync(snippetFile);

        // Select the AVV (paytable identifier) for this snippet file.
        // Use the first AVV listed, matching denom selection logic.
        var avv = snippetData.Avvs.FirstOrDefault()
            ?? throw new InvalidOperationException($"No AVV found in snippet file '{snippetFile}'.");
            
        // Retrieve the paytable descriptor for the selected AVV.
        // Throws if the current snippet file is not configured in PaytableDescriptors (PgoSettings.json).
        var descriptor = paytableDescriptors.TryGetValue(avv, out var desc)
            ? desc
            : throw new InvalidOperationException(
                $"No descriptor configured for paytable '{avv}' in PaytableDescriptors. " +
                $"Add an entry for '{avv}' to PaytableDescriptors in PgoSettings.json before running the test.");

        // Capture game rules and base game once per snippet file using the first snippet
        var firstSnippet = snippetData.Snippets.First();

        await gameRulesService.CaptureAsync(denominationFolder, language, imageName, descriptor, firstSnippet);

        await baseGameService.CaptureAsync(denominationFolder, language, imageName, descriptor, firstSnippet);

        // Capture bonus game for each snippet in the file
        var bonusScreenshotCounter = 1;
        foreach (var snippet in snippetData.Snippets)
        {
            bonusScreenshotCounter = await bonusGameService.CaptureAsync(snippet, denominationFolder, language, imageName, descriptor, bonusScreenshotCounter);
        }
    }

    /// <summary>
    /// Builds the denomination folder name using the current theme and active paytable.
    /// </summary>
    /// <returns>The denomination folder name.</returns>
    private async Task<string> BuildDenominationFolderAsync()
    {
        var activePaytable = await paytableProvider.GetActivePaytableAsync();
        return PGODirectoryService.BuildDenominationFolder(themeName, activePaytable);
    }

    #endregion
}

#endregion
