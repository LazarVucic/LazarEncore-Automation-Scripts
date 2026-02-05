namespace Tests.Features.ThemeRegCheck.Providers;

using Features.ThemeRegCheck.Models;

/// <summary>
/// Aggregates and provides read-only access to theme registration data from local .xthemereg files.
/// Implements the Provider pattern for extracting theme IDs, SAP theme IDs, supported languages, and resource directories from file system data.
/// </summary>
public class ThemeRegDataProvider : IProvider
{
    /// <summary>
    /// Parses and aggregates all theme registration data from .xthemereg files in the specified directory.
    /// </summary>
    /// <param name="directory">The directory containing local .xthemereg files.</param>
    /// <returns>A ThemeRegData object containing all parsed theme IDs, SAP theme IDs, supported languages, and resource directories.</returns>
    public ThemeRegData GetAllThemeRegData(string directory)
    {
        var data = new ThemeRegData
        {
            G2SThemeIds = [],
            G2SThemeIdSuffixes = [],
            SAPThemeIds = [],
            SupportedLanguages = [],
            LocalizationResourceDirectories = []
        };

        var allLanguages = new HashSet<string>();

        foreach (var themeRegFile in GameFolderUtilities.GetThemeRegFilePaths(directory))
        {
            var themeId = ThemeRegParser.ParseG2SThemeId(themeRegFile);
            var themeIdSuffix = ThemeRegParser.ParseG2SThemeIdSuffix(themeId);
            var sapTheme = ThemeRegParser.ParseSAPThemeId(themeRegFile);
            var localizationResourceDirectory = Path.Combine(directory, ThemeRegParser.ParseResourceDirectory(themeRegFile));

            // Aggregate all unique languages across all theme registration files
            foreach (var lang in ThemeRegParser.ParseLanguages(themeRegFile))
            {
                allLanguages.Add(lang);
            }
            
            data.G2SThemeIds.Add(themeId);
            
            // Only add suffix if it was successfully parsed
            if (themeIdSuffix is not null)
            {
                data.G2SThemeIdSuffixes.Add(themeIdSuffix);
            }
            
            data.SAPThemeIds.Add(sapTheme);
            data.LocalizationResourceDirectories.Add(localizationResourceDirectory);
        }

        data.SupportedLanguages.AddRange(allLanguages);

        return data;
    }
}
