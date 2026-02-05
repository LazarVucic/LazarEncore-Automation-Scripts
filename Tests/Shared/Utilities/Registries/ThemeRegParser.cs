namespace Tests.Shared.Utilities.Registries;

using System.Xml.Linq;

/// <summary>
/// Provides static methods to parse key values from .xthemereg files, such as theme IDs, SAP IDs, supported languages, and resource directories.
/// </summary>
public static class ThemeRegParser
{
    /// <summary>
    /// Parses and returns the G2SThemeId value from a .xthemereg file.
    /// </summary>
    /// <param name="xthemeRegFilePath">Path to the .xthemereg file.</param>
    /// <returns>The G2SThemeId value as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown if G2SThemeId is not found in the file.</exception>
    public static string ParseG2SThemeId(string xthemeRegFilePath)
    {
        var doc = XDocument.Load(xthemeRegFilePath);
        var g2sThemeIdElement = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "G2SThemeId");
        if (g2sThemeIdElement != null && !string.IsNullOrEmpty(g2sThemeIdElement.Value))
        {
            return g2sThemeIdElement.Value;
        }
        throw new InvalidOperationException($"G2SThemeId not found in file: {xthemeRegFilePath}");
    }

    /// <summary>
    /// Parses and returns the SAPThemeId value from a .xthemereg file.
    /// </summary>
    /// <param name="xthemeRegFilePath">Path to the .xthemereg file.</param>
    /// <returns>The SAPThemeId value as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown if SAPThemeId is not found in the file.</exception>
    public static string ParseSAPThemeId(string xthemeRegFilePath)
    {
        var doc = XDocument.Load(xthemeRegFilePath);
        var g2sThemeIdElement = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "SAPThemeId");
        if (g2sThemeIdElement != null && !string.IsNullOrEmpty(g2sThemeIdElement.Value))
        {
            return g2sThemeIdElement.Value;
        }
        throw new InvalidOperationException($"SAPThemeId not found in file: {xthemeRegFilePath}");
    }

    /// <summary>
    /// Extracts the suffix from a G2SThemeId (portion after the underscore).
    /// </summary>
    /// <param name="themeId">The G2SThemeId string.</param>
    /// <returns>The suffix string, or null if no underscore is present (single-theme game).</returns>
    public static string? ParseG2SThemeIdSuffix(string themeId)
    {
        if (themeId.Contains('_'))
        {
            var suffix = themeId.Split('_')[1];
            return suffix;
        }

        return null;
    }

    /// <summary>
    /// Parses and returns the list of supported culture names from a .xthemereg file.
    /// </summary>
    /// <param name="xthemeRegFilePath">Path to the .xthemereg file.</param>
    /// <returns>A list of culture names (e.g., "en-US", "es-ES").</returns>
    /// <exception cref="InvalidOperationException">Thrown if SupportedCultures is not found in the file.</exception>
    public static List<string> ParseLanguages(string xthemeRegFilePath)
    {
        var doc = XDocument.Load(xthemeRegFilePath);
        var supportedCulturesElement = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "SupportedCultures");
        if (supportedCulturesElement != null)
        {
            var cultures = supportedCulturesElement.Elements()
                .Where(e => e.Name.LocalName == "Culture")
                .Select(e => e.Value)
                .ToList();
            
            if (cultures.Count > 0)
            {
                return cultures;
            }
        }
        throw new InvalidOperationException($"SupportedCultures not found in file: {xthemeRegFilePath}");
    }

    /// <summary>
    /// Parses and returns the ResourceDirectory value from a .xthemereg file.
    /// </summary>
    /// <param name="xthemeRegFilePath">Path to the .xthemereg file.</param>
    /// <returns>The ResourceDirectory value as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown if ResourceDirectory is not found in the file.</exception>
    public static string ParseResourceDirectory(string xthemeRegFilePath)
    {
        var doc = XDocument.Load(xthemeRegFilePath);
        var resourceDirectoryElement = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "ResourceDirectory");
        if (resourceDirectoryElement != null && !string.IsNullOrEmpty(resourceDirectoryElement.Value))
        {
            return resourceDirectoryElement.Value;
        }
        
        throw new InvalidOperationException($"ResourceDirectory not found in file: {xthemeRegFilePath}");
    }
}
