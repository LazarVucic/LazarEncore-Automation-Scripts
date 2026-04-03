namespace Tests.Services.PGO;

using Constants;
using System.IO;

/// <summary>
/// Builds screenshot filenames for PGO documentation.
/// </summary>
public class PGOScreenshotFileNameService
{
    #region Constants

    // Filename formats
    private const string GameRulesFormat = "GameRules_{0}_{1}{2}Screen_{3}{4}.jpg";
    private const string BaseGameFormat = "VRG_{0}_{1}_Base{2}Screen01.jpg";
    private const string BaseGameTopperFormat = "TopDisplay_{0}_{1}_Base{2}.jpg";
    private const string BonusGameFormat = "VRG_{0}_{1}_Bonus{2}Screen{3}.jpg";
    private const string BonusGameTopperFormat = "TopDisplay_{0}_{1}_Bonus{2}Screen{3}.jpg";

    // Language suffixes
    private const string EnglishSuffix = "-";
    private const string SpanishSuffix = "-Spanish_";

    #endregion

    #region Public Methods

    /// <summary>
    /// Builds a filename for a game rules screenshot.
    /// </summary>
    /// <param name="screenshotPath">The directory path for the screenshot.</param>
    /// <param name="imageName">The base image name.</param>
    /// <param name="descriptor">The game descriptor string included in the filename.</param>
    /// <param name="page">The game rules page number.</param>
    /// <param name="paylineStep">Optional payline step index.</param>
    /// <param name="language">The language code.</param>
    /// <returns>The full path for the game rules screenshot file.</returns>
    public string BuildGameRulesFilename(
        string screenshotPath,
        string imageName,
        string descriptor,
        int page,
        int? paylineStep,
        string language)
    {
        var lang = GetLanguageSuffix(language);
        var payline = paylineStep != null ? $"_{GetPaylineLabel(paylineStep.Value)}" : "";
        var pageNum = page < 10 ? $"0{page}" : $"{page}";
        return Path.Combine(screenshotPath, string.Format(GameRulesFormat, imageName, descriptor, lang, pageNum, payline));
    }

    /// <summary>
    /// Builds a filename for a base game screenshot.
    /// </summary>
    /// <param name="screenshotPath">The directory path for the screenshot.</param>
    /// <param name="imageName">The base image name.</param>
    /// <param name="descriptor">The game descriptor string included in the filename.</param>
    /// <param name="language">The language code.</param>
    /// <returns>The full path for the base game screenshot file.</returns>
    public string BuildBaseGameFilename(string screenshotPath, string imageName, string descriptor, string language)
    {
        var lang = GetLanguageSuffix(language);
        return Path.Combine(screenshotPath, string.Format(BaseGameFormat, imageName, descriptor, lang));
    }

    /// <summary>
    /// Builds a filename for a base game topper screenshot.
    /// </summary>
    /// <param name="screenshotPath">The directory path for the screenshot.</param>
    /// <param name="imageName">The base image name.</param>
    /// <param name="descriptor">The game descriptor string included in the filename.</param>
    /// <param name="language">The language code.</param>
    /// <returns>The full path for the base game topper screenshot file.</returns>
    public string BuildBaseGameTopperFilename(string screenshotPath, string imageName, string descriptor, string language)
    {
        var lang = language == LanguageCodes.English ? "" : GetLanguageSuffix(language).TrimEnd('_');
        return Path.Combine(screenshotPath, string.Format(BaseGameTopperFormat, imageName, descriptor, lang));
    }

    /// <summary>
    /// Builds a filename for a bonus game screenshot.
    /// </summary>
    /// <param name="screenshotPath">The directory path for the screenshot.</param>
    /// <param name="imageName">The base image name.</param>
    /// <param name="descriptor">The game descriptor string included in the filename.</param>
    /// <param name="language">The language code.</param>
    /// <param name="screenNumber">The screen number (1-based). Defaults to 1.</param>
    /// <returns>The full path for the bonus game screenshot file.</returns>
    public string BuildBonusGameFilename(string screenshotPath, string imageName, string descriptor, string language, int screenNumber = 1)
    {
        var lang = GetLanguageSuffix(language);
        return Path.Combine(screenshotPath, string.Format(BonusGameFormat, imageName, descriptor, lang, screenNumber.ToString("D2")));
    }

    /// <summary>
    /// Builds a filename for a bonus game topper screenshot.
    /// </summary>
    /// <param name="screenshotPath">The directory path for the screenshot.</param>
    /// <param name="imageName">The base image name.</param>
    /// <param name="descriptor">The game descriptor string included in the filename.</param>
    /// <param name="language">The language code.</param>
    /// <param name="screenNumber">The screen number (1-based). Defaults to 1.</param>
    /// <returns>The full path for the bonus game topper screenshot file.</returns>
    public string BuildBonusGameTopperFilename(string screenshotPath, string imageName, string descriptor, string language, int screenNumber = 1)
    {
        var lang = GetLanguageSuffix(language);
        return Path.Combine(screenshotPath, string.Format(BonusGameTopperFormat, imageName, descriptor, lang, screenNumber.ToString("D2")));
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Gets the language suffix for the filename based on the language code.
    /// </summary>
    /// <param name="language">The language code.</param>
    /// <returns>The language suffix for the filename.</returns>
    private string GetLanguageSuffix(string language)
    {
        return language switch
        {
            LanguageCodes.English => EnglishSuffix,
            LanguageCodes.Spanish => SpanishSuffix,
            _ => EnglishSuffix
        };
    }

    /// <summary>
    /// Gets the payline label for the filename based on the step index.
    /// </summary>
    /// <param name="step">The payline step index.</param>
    /// <returns>The payline label (e.g., "A", "B", ..., "AA", "AB").</returns>
    private string GetPaylineLabel(int step)
    {
        var result = "";
        var number = step;
        
        while (number > 0)
        {
            number--;
            result = (char)('A' + (number % 26)) + result;
            number /= 26;
        }
        
        return result;
    }

    #endregion
}
