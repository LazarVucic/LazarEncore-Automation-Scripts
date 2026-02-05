namespace Tests.Features.ThemeRegCheck.Builders;

using Features.ThemeRegCheck.Models;

/// <summary>
/// Builder for constructing the three specialized validation contexts.
/// Separates data transformation and aggregation logic from service coordination.
/// </summary>
/// <remarks>
/// This builder handles the transformation of raw theme registration data into structured validation contexts,
/// computing derived values like root theme IDs and base theme IDs from the source data.
/// </remarks>
/// <remarks>
/// Initializes a new instance of the <see cref="ThemeValidationContextBuilder"/> class with all required data.
/// </remarks>
/// <param name="themeRegData">The aggregated theme registration data from local files.</param>
/// <param name="localizationData">List of theme localization data parsed from .xlocalization files.</param>
/// <param name="matrixRootSAPThemeId">The SAP theme ID from Matrix root object.</param>
/// <param name="matrixRootThemeData">The Matrix root theme object including attributes with connection string and SBX description.</param>
/// <param name="matrixConnectedThemes">List of connected theme strings from Matrix.</param>
/// <param name="matrixChildThemeData">List of parsed Matrix child theme objects.</param>
/// <param name="matrixSubThemeSAPIds">List of SAP IDs for sub-themes.</param>
/// <param name="allMatrixAscentThemes">List of all ASCENT THEME objects connected to the root theme in Matrix.</param>
public class ThemeValidationContextBuilder(
    ThemeRegData themeRegData,
    List<ThemeLocalizationData> localizationData,
    string? matrixRootSAPThemeId,
    AscentThemeObject? matrixRootThemeData,
    List<string>? matrixConnectedThemes,
    List<AscentThemeObject>? matrixChildThemeData,
    List<string>? matrixSubThemeSAPIds,
    List<string>? allMatrixAscentThemes)
{
    private readonly ThemeRegData themeRegData = themeRegData;
    private readonly List<ThemeLocalizationData> localizationData = localizationData;
    private readonly string? matrixRootSAPThemeId = matrixRootSAPThemeId;
    private readonly AscentThemeObject? matrixRootThemeData = matrixRootThemeData;
    private readonly List<string>? matrixConnectedThemes = matrixConnectedThemes;
    private readonly List<AscentThemeObject>? matrixChildThemeData = matrixChildThemeData;
    private readonly List<string>? allMatrixAscentThemes = allMatrixAscentThemes;
    private readonly List<string>? matrixSubThemeSAPIds = matrixSubThemeSAPIds;

    /// <summary>
    /// Builds the three specialized validation contexts with all accumulated data.
    /// Computes derived values such as base theme IDs and root IDs from the source data.
    /// </summary>
    /// <returns>A container with the three specialized validation contexts ready for validation.</returns>
    public ThemeValidationContexts Build()
    {
        // Compute derived values: extract base theme IDs (portion before underscore)
        var baseThemeIds = themeRegData.G2SThemeIds
            .Select(theme => theme.Split("_")[0])
            .ToList();
        
        // Determine the unique root theme ID (should be same for all themes in a game)
        var rootThemeId = baseThemeIds.Distinct().SingleOrDefault();
        
        // Determine the unique root SAP theme ID (should be same for all themes)
        var rootSAPThemeId = themeRegData.SAPThemeIds.Distinct().SingleOrDefault();

        // Build the three specialized contexts
        var themeRegContext = new ThemeRegValidationContext
        {
            ThemeIds = themeRegData.G2SThemeIds,
            BaseThemeIds = baseThemeIds,
            RootThemeId = rootThemeId,
            SAPThemeIds = themeRegData.SAPThemeIds,
            RootSAPThemeId = rootSAPThemeId,
            SubThemeSuffixes = themeRegData.G2SThemeIdSuffixes
        };

        var matrixContext = new MatrixValidationContext
        {
            MatrixRootSAPThemeId = matrixRootSAPThemeId,
            MatrixRootThemeData = matrixRootThemeData!,
            MatrixConnectedThemes = matrixConnectedThemes,
            MatrixChildThemeData = matrixChildThemeData,
            AllMatrixAscentThemes = allMatrixAscentThemes,
            MatrixSubThemeSAPIds = matrixSubThemeSAPIds
        };

        var localizationContext = new ThemeLocalizationValidationContext
        {
            LocalizationDataList = localizationData
        };

        return new ThemeValidationContexts
        {
            ThemeRegContext = themeRegContext,
            MatrixContext = matrixContext,
            LocalizationContext = localizationContext
        };
    }
}
