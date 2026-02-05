namespace Tests.Shared.Utilities;

using MatrixLookup.Core;

/// <summary>
/// Provides stateless utility methods for querying and transforming Matrix API theme data.
/// Handles all Matrix-related operations including connected theme lookups, SAP ID retrieval, and SBX description fetching.
/// </summary>
public static class AscentThemeObjectUtilities
{
    /// <summary>
    /// Gets all ASCENT THEME type objects connected to the root theme in Matrix.
    /// This retrieves ALL connected themes regardless of what exists locally.
    /// </summary>
    /// <param name="uniqueBaseThemeId">The base theme ID to search within.</param>
    /// <returns>A list of all ASCENT THEME names connected to the root.</returns>
    public static async Task<List<string>> GetAllConnectedAscentThemesAsync(string uniqueBaseThemeId)
    {
        var connectedThemes = new List<string>();

        foreach (var connectedObject in await MatrixLookupService.GetConnectedObjectsAsync(uniqueBaseThemeId))
        {
            // Filter for ASCENT THEME type objects
            if (connectedObject.Contains(AscentThemeObject.Type))
            {
                connectedThemes.Add(MatrixConnectionStringParser.ExtractThemeNameFromConnectionString(connectedObject));
            }
        }

        return connectedThemes;
    }
    
    /// <summary>
    /// Gets Matrix theme objects including attributes with theme names and SBX descriptions for all connected sub-themes.
    /// </summary>
    /// <param name="connectedThemes">List of connected theme strings from Matrix.</param>
    /// <returns>A list of AscentThemeObject instances with parsed information and SBX descriptions.</returns>
    public static async Task<List<AscentThemeObject>> GetSubThemeDataAsync(List<string>? connectedThemes)
    {
        if (connectedThemes == null || connectedThemes.Count == 0)
        {
            return [];
        }

        var ascentThemeObjects = new List<AscentThemeObject>();
        foreach (var theme in connectedThemes)
        {
            var themeName = MatrixConnectionStringParser.ExtractThemeNameFromConnectionString(theme);
            var attributes = await MatrixLookupService.LookupAllAttributesByObjectNameAsync(themeName);

            ascentThemeObjects.Add(new AscentThemeObject
            {
                ObjectName = themeName,
                ObjectAttributes = attributes
            });
        }

        return ascentThemeObjects;
    }

    /// <summary>
    /// Gets all SAP theme IDs for the given Matrix sub-themes.
    /// </summary>
    /// <param name="connectedThemes">List of connected theme strings from Matrix.</param>
    /// <returns>A list of SAP theme IDs.</returns>
    public static async Task<List<string>> GetAllSubThemeSAPIdsAsync(List<string>? connectedThemes)
    {
        if (connectedThemes == null || connectedThemes.Count == 0)
        {
            return [];
        }

        var subThemeSAPIds = new List<string>();
        foreach (var theme in connectedThemes)
        {
            subThemeSAPIds.Add(await MatrixLookupService.LookupAttributeByObjectNameAsync(theme, AscentThemeObject.SAPThemeIdKey));
        }
        return subThemeSAPIds;
    }

    /// <summary>
    /// Gets the SAP theme ID for a single Matrix connected theme.
    /// </summary>
    /// <param name="connectedTheme">The connected theme name from Matrix.</param>
    /// <returns>The SAP theme ID for the connected theme.</returns>
    public static async Task<string> GetSubThemeSAPIdAsync(string connectedTheme)
    {
        return await MatrixLookupService.LookupAttributeByObjectNameAsync(connectedTheme, AscentThemeObject.SAPThemeIdKey);
    }
}