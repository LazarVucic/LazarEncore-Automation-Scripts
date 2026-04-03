namespace Tests.Services.PGO;

using System.IO;

/// <summary>
/// Builds directory paths for PGO screenshots and ensures they exist.
/// </summary>
/// <param name="screenshotsDirectory">The root directory for screenshots.</param>
public class PGODirectoryService(string screenshotsDirectory)
{
    #region Public Methods

    /// <summary>
    /// Builds the denomination folder name from a theme name and active paytable identifier.
    /// </summary>
    /// <param name="themeName">The theme name.</param>
    /// <param name="activePaytable">The active paytable identifier.</param>
    /// <returns>The denomination folder name.</returns>
    public static string BuildDenominationFolder(string themeName, string activePaytable) =>
        $"{themeName}_{activePaytable}";

    /// <summary>
    /// Builds the full directory path for a screenshot and ensures the directory exists.
    /// </summary>
    /// <param name="type">The screenshot type (e.g., "BaseGame", "BonusGame").</param>
    /// <param name="language">The language code.</param>
    /// <param name="denominationFolder">The denomination folder name.</param>
    /// <param name="snippetName">The snippet name for organizing screenshots within the game type folders.</param>
    /// <returns>The full path for the screenshot directory.</returns>
    public string BuildScreenshotPath(string type, string language, string denominationFolder, string snippetName)
    {
        var languageFolder = Path.Combine(screenshotsDirectory, language);
        var gameFolder = Path.Combine(languageFolder, denominationFolder); 
        var snippetNameFolder = Path.Combine(gameFolder, type);
        var fullPath = Path.Combine(snippetNameFolder, snippetName);

        Directory.CreateDirectory(fullPath);

        return fullPath;
    }

    #endregion
}