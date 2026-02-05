namespace Tests.Shared.Utilities.Registries;

using System.Xml.Linq;

/// <summary>
/// Provides methods for parsing .xlocalization XML files.
/// </summary>
public static class XLocalizationParser
{
    #region Constants

        private const string XmlNamespace = "F2LLocalizationTableVer1.xsd";
        private const string DescendentName = "Resource";
        private const string DescendentAttributeName = "Id";
        private const string ThemeAttributeId = "THEME_NAME";
        private const string SBXAttributeId = "SBX:SHORT_DESCRIPTION";
        private const string ResourceElementName = "String";

    #endregion

    /// <summary>
    /// Parses the .xlocalization file and extracts the THEME_NAME value.
    /// </summary>
    /// <param name="xLocalizationFilePath">The full path to the .xlocalization file.</param>
    /// <returns>The theme name string.</returns>
    /// <exception cref="FileNotFoundException">Thrown when the specified file does not exist.</exception>
    /// <exception cref="System.Xml.XmlException">Thrown when the XML file is malformed.</exception>
    /// <exception cref="InvalidOperationException">Thrown when THEME_NAME is not found in the XML.</exception>
    public static string ParseThemeId(string xLocalizationFilePath)
    {
        var doc = XDocument.Load(xLocalizationFilePath);
        XNamespace ns = XmlNamespace;

        foreach (var resource in doc.Descendants(ns + DescendentName))
        {
            var id = resource.Attribute(ns + DescendentAttributeName)?.Value;
            
            if (id == ThemeAttributeId)
            {
                var themeName = resource.Element(ns + ResourceElementName)?.Value;
                if (!string.IsNullOrEmpty(themeName))
                {
                    return themeName;
                }
            }
        }

        throw new InvalidOperationException($"{ThemeAttributeId} not found in {xLocalizationFilePath}");
    }

    /// <summary>
    /// Parses the .xlocalization file and extracts the SBX:SHORT_DESCRIPTION value.
    /// </summary>
    /// <param name="xLocalizationFilePath">The full path to the .xlocalization file.</param>
    /// <returns>The SBX short description string.</returns>
    /// <exception cref="FileNotFoundException">Thrown when the specified file does not exist.</exception>
    /// <exception cref="System.Xml.XmlException">Thrown when the XML file is malformed.</exception>
    /// <exception cref="InvalidOperationException">Thrown when SBX:SHORT_DESCRIPTION is not found in the XML.</exception>
    public static string ParseSbxShortDescription(string xLocalizationFilePath)
    {
        var doc = XDocument.Load(xLocalizationFilePath);
        XNamespace ns = XmlNamespace;

        foreach (var resource in doc.Descendants(ns + DescendentName))
        {
            var id = resource.Attribute(ns + DescendentAttributeName)?.Value;
            
            if (id == SBXAttributeId)
            {
                var sbxDescription = resource.Element(ns + ResourceElementName)?.Value;
                if (!string.IsNullOrEmpty(sbxDescription))
                {
                    return sbxDescription;
                }
            }
        }

        throw new InvalidOperationException($"{SBXAttributeId} not found in {xLocalizationFilePath}");
    }
}
