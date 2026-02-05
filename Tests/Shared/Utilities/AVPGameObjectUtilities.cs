namespace Tests.Shared.Utilities;

using MatrixLookup.Core;

/// <summary>
/// Provides stateless utility methods for querying and transforming Matrix API theme data.
/// Handles all Matrix-related operations including connected theme lookups, SAP ID retrieval, and SBX description fetching.
/// </summary>
public static class AVPGameObjectUtilities
{
    /// <summary>
    /// Gets Matrix root theme object for the root theme.
    /// </summary>
    /// <param name="connectedRootTheme">The connected root theme name from Matrix.</param>
    /// <returns>AscentThemeObject for the root theme with attributes populated.</returns>
    public static async Task<AscentThemeObject> GetRootThemeDataAsync(string connectedRootTheme)
    {
        return new AscentThemeObject
        {
            ObjectName = connectedRootTheme,
            ObjectAttributes = await MatrixLookupService.LookupAllAttributesByObjectNameAsync(connectedRootTheme)
        };
    }
    
    /// <summary>
    /// Gets the Matrix connected theme by searching for the root theme's SAP ID.
    /// </summary>
    /// <param name="themeId">The base theme ID to search within. (Game02000CRDUP01)</param>
    /// <param name="sapThemeId">The SAP theme ID to search for. (RDU)</param>
    /// <returns>The extracted theme name, or null if not found. (RED HOTTIE GRAND 3RML DRS (RDU))</returns>
    public static async Task<string?> GetConnectedThemeByRootSAPIdAsync(string themeId, string sapThemeId)
    {
        string? connectedTheme = null;

        foreach (var connectedObject in await MatrixLookupService.GetConnectedObjectsAsync(themeId))
        {
            if (connectedObject.Contains($"({sapThemeId})"))
            {
                connectedTheme = MatrixConnectionStringParser.ExtractThemeNameFromConnectionString(connectedObject);
                break; // Exit once found
            }
        }

        return connectedTheme;
    }

    /// <summary>
    /// Gets all Matrix connected sub-themes by searching for specific suffixes.
    /// </summary>
    /// <param name="themeId">The base theme ID to search within. (Game02000CRDUP01)</param>
    /// <param name="suffixes">The list of suffixes to search for. (RDZ)</param>
    /// <returns>A list of connected ascent theme names. (RED HOTTIE GRAND 3R9L DRS (RDZ))</returns>
    public static async Task<List<string>> GetAllConnectedSubThemesBySuffixAsync(string themeId, List<string> suffixes)
    {
        var connectedThemes = new List<string>();

        foreach (var connectedObject in await MatrixLookupService.GetConnectedObjectsAsync(themeId))
        {
            foreach (var id in suffixes)
            {
                if (connectedObject.Contains($"({id})"))
                {
                    connectedThemes.Add(MatrixConnectionStringParser.ExtractThemeNameFromConnectionString(connectedObject));
                }
            }
        }

        return connectedThemes;
    }
}