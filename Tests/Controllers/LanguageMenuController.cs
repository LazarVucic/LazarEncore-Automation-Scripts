namespace Tests.Controllers;

using Constants.GGA;
using Facades;

/// <summary>
/// Controls language selection and queries for the EGM.
/// </summary>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
/// <param name="languageProvider">Provider for language configuration information.</param>
public class LanguageMenuController(
    ButtonsFacade buttonsFacade)
{
    #region Public Methods

    /// <summary>
    /// Selects the specified language by emulating button presses.
    /// Converts language codes like "en-US" to button names like "LanguageEn".
    /// </summary>
    /// <param name="languageCode">The language code to select (e.g., "en-US", "es-ES").</param>
    /// <exception cref="ArgumentException">Thrown if language code is invalid.</exception>
    public async Task SelectLanguageAsync(string languageCode)
    {
        if (string.IsNullOrWhiteSpace(languageCode) || languageCode.Length < 2)
            throw new ArgumentException("Language code must be at least 2 characters.", nameof(languageCode));

        await buttonsFacade.EmulateButtonPressByNameAsync(ButtonNames.LanguageButtons.LanguageMenu);

        // Extract flag from language code: "en-US" → "EN", then format for button: "LanguageEn"
        var flag = ExtractFlagFromLanguageCode(languageCode);
        var buttonName = ButtonNames.LanguageButtons.GetLanguageButtonName(flag);

        await buttonsFacade.EmulateButtonPressByNameAsync(buttonName);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Extracts the flag code from a language code (e.g., "en-US" → "EN", "es-ES" → "ES").
    /// </summary>
    /// <param name="languageCode">The language code (e.g., "en-US").</param>
    /// <returns>The flag code in uppercase (e.g., "EN").</returns>
    private static string ExtractFlagFromLanguageCode(string languageCode)
    {
        return languageCode[..2].ToUpper();
    }

    #endregion
}
