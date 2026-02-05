namespace Tests.Features.ThemeRegCheck.Providers;

using Features.ThemeRegCheck.Models;

/// <summary>
/// Aggregates and provides read-only access to theme localization data from local resource directories.
/// Implements the Provider pattern for extracting language file mappings, theme IDs, and sbX descriptions from file system data.
/// </summary>
public class ThemeLocalizationDataProvider : IProvider
{    
    
    /// <summary>
    /// Collects theme localization data for each theme directory and language, including language file paths, theme IDs, and sbX descriptions.
    /// </summary>
    /// <param name="themeDirectories">List of local theme resource directories (one per theme).</param>
    /// <param name="languages">List of supported language codes.</param>
    /// <returns>A list of ThemeLocalizationData objects, one for each theme directory.</returns>
    public List<ThemeLocalizationData> GetThemeLocalizationData(List<string> themeDirectories, List<string> languages)
    {
        var localizationDataList = new List<ThemeLocalizationData>();

        foreach (var themeDir in themeDirectories)
        {
            var localizationData = CreateThemeLocalizationData(themeDir, languages);
            localizationDataList.Add(localizationData);
        }
        
        return localizationDataList;
    }

    /// <summary>
    /// Creates a ThemeLocalizationData object for a single theme directory.
    /// Extracts the theme ID and sbX description from the first available localization file in the directory.
    /// </summary>
    /// <param name="themeDirectory">The local theme resource directory.</param>
    /// <param name="languages">List of supported language codes.</param>
    /// <returns>A ThemeLocalizationData object containing file mappings and metadata for the theme.</returns>
    private static ThemeLocalizationData CreateThemeLocalizationData(string themeDirectory, List<string> languages)
    {
        var xLocalizationDict = GameFolderUtilities.GetXLocalizationFilePaths(themeDirectory, languages);

        // Extract theme metadata from first available localization file
        var firstXLocFile = xLocalizationDict.Values.FirstOrDefault();
        var themeId = firstXLocFile is not null ? XLocalizationParser.ParseThemeId(firstXLocFile) : string.Empty;
        var sbxDescription = firstXLocFile is not null ? XLocalizationParser.ParseSbxShortDescription(firstXLocFile) : string.Empty;

        return new ThemeLocalizationData
        {
            ThemeFolderPath = themeDirectory,
            LanguageAndConnectedXLocalizationPaths = xLocalizationDict,
            ThemeId = themeId,
            SbxDescription = sbxDescription
        };
    }
}