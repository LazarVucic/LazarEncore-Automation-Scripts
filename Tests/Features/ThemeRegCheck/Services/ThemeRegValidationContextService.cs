namespace Tests.Features.ThemeRegCheck.Services;

using Features.ThemeRegCheck.Providers;
using Features.ThemeRegCheck.Builders;
using Features.ThemeRegCheck.Models;

/// <summary>
/// Builds a comprehensive validation context for theme registration by aggregating data from local files and the Matrix API.
/// Coordinates file data providers and Matrix services, and manages resource cleanup for temporary directories.
/// </summary>
/// <param name="gameDirectory">The path to the game directory.</param>
/// <param name="ThemeRegDataProvider">Aggregates and provides access to local theme registration file data.</param>
/// <param name="localizationDataProvider">Aggregates and provides access to local theme localization data.</param>
public class ThemeRegValidationContextService(
    string gameDirectory,
    ThemeRegDataProvider ThemeRegDataProvider,
    ThemeLocalizationDataProvider localizationDataProvider)
{

    /// <summary>
    /// Builds and returns the three specialized validation contexts containing all data needed for theme registration validation.
    /// Loads all local file-based and Matrix API data in a single operation to avoid repeated I/O.
    /// </summary>
    /// <returns>A task representing the asynchronous operation, containing the three specialized validation contexts.</returns>
    public async Task<ThemeValidationContexts> GetValidationContextAsync()
    {
        // Step 1: Load local file data
        var themeRegData = ThemeRegDataProvider.GetAllThemeRegData(gameDirectory);
        var localizationData = localizationDataProvider.GetThemeLocalizationData(
            themeRegData.LocalizationResourceDirectories,
            themeRegData.SupportedLanguages);

        // Step 2: Fetch Matrix data if applicable
        var matrixData = await FetchMatrixDataAsync(themeRegData);

        // Step 3: Build and return the complete validation contexts
        var builder = new ThemeValidationContextBuilder(
            themeRegData,
            localizationData,
            matrixData.RootSAPId,
            matrixData.RootThemeData,
            matrixData.ConnectedThemes,
            matrixData.ChildThemeData,
            matrixData.SubThemeSAPIds,
            matrixData.AllAscentThemes);

        return builder.Build();
    }

    /// <summary>
    /// Fetches Matrix API data for theme validation.
    /// Only fetches Matrix data if both root theme ID and SAP theme ID are available.
    /// </summary>
    /// <param name="themeRegData">The theme registration data containing theme IDs and SAP IDs.</param>
    /// <returns>A tuple containing all Matrix-related data, or nulls if not available.</returns>
    private static async Task<(
        string? RootSAPId,
        AscentThemeObject? RootThemeData,
        List<string>? ConnectedThemes,
        List<AscentThemeObject>? ChildThemeData,
        List<string>? SubThemeSAPIds,
        List<string>? AllAscentThemes)> FetchMatrixDataAsync(ThemeRegData themeRegData)
    {
        var rootThemeId = GetRootThemeId(themeRegData);
        var rootSAPThemeId = GetRootSAPThemeId(themeRegData);

        // Return empty data if either ID is missing
        if (rootThemeId == null || rootSAPThemeId == null)
            return (null, null, null, null, null, null);

        // Fetch root theme data from Matrix
        var rootConnectedTheme = await AVPGameObjectUtilities.GetConnectedThemeByRootSAPIdAsync(rootThemeId, rootSAPThemeId);

        string? matrixRootSAPId = null;
        AscentThemeObject? matrixRootData = null;

        if (rootConnectedTheme != null)
        {
            matrixRootSAPId = await AscentThemeObjectUtilities.GetSubThemeSAPIdAsync(rootConnectedTheme);
            matrixRootData = await AVPGameObjectUtilities.GetRootThemeDataAsync(rootConnectedTheme);
        }

        // Fetch sub-theme data (will be empty for single-theme games)
        var connectedThemes = await AVPGameObjectUtilities.GetAllConnectedSubThemesBySuffixAsync(rootThemeId, themeRegData.G2SThemeIdSuffixes);
        var childThemeData = await AscentThemeObjectUtilities.GetSubThemeDataAsync(connectedThemes);
        var subThemeSAPIds = await AscentThemeObjectUtilities.GetAllSubThemeSAPIdsAsync(connectedThemes);

        // Fetch all ASCENT THEME objects for bidirectional validation
        var allAscentThemes = await AscentThemeObjectUtilities.GetAllConnectedAscentThemesAsync(rootThemeId);

        return (matrixRootSAPId, matrixRootData, connectedThemes, childThemeData, subThemeSAPIds, allAscentThemes);
    }

    /// <summary>
    /// Extracts the unique root theme ID from theme registration data.
    /// The root theme ID is the portion before the underscore in G2S theme IDs (e.g., "Game02000CRDUP01").
    /// </summary>
    /// <param name="data">The theme registration aggregate data.</param>
    /// <returns>The unique root theme ID if all base IDs match; otherwise null.</returns>
    private static string? GetRootThemeId(ThemeRegData data) =>
        data.G2SThemeIds
            .Select(id => id.Split("_")[0])
            .Distinct()
            .SingleOrDefault();

    /// <summary>
    /// Extracts the unique root SAP theme ID from theme registration data.
    /// Returns the SAP theme ID if all SAP IDs match; otherwise, null.
    /// </summary>
    /// <param name="data">The theme registration aggregate data.</param>
    /// <returns>The unique SAP theme ID if all SAP IDs match; otherwise null.</returns>
    private static string? GetRootSAPThemeId(ThemeRegData data) =>
        data.SAPThemeIds.Distinct().SingleOrDefault();
}
