namespace Tests.Shared.Controllers.Configuration.Egm;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EgmClientsLite.Ascent;

/// <summary>
/// Controller for managing EGM language configuration.
/// Provides methods to enable, disable, switch, and validate language settings.
/// </summary>
/// <param name="egm">The Ascent EGM instance.</param>
public class EgmLanguageController(AscentEgm egm)
{
    #region Constants

    private const int LanguageChangeDelayMs = 500;

    #endregion

    #region Fields

    private readonly AscentEgm egm = egm;

    #endregion

    #region Methods

    /// <summary>
    /// Enables the specified language on the EGM.
    /// </summary>
    /// <param name="languageCode">The language code (e.g., "en-US", "es-ES").</param>
    /// <exception cref="ArgumentException">Thrown when the language code is null or empty.</exception>
    public async Task EnableLanguageAsync(string languageCode)
    {
        ValidateLanguageCode(languageCode);

        egm.EnableLanguage(languageCode);
        await Task.Delay(LanguageChangeDelayMs);
    }

    /// <summary>
    /// Disables the specified language on the EGM.
    /// </summary>
    /// <param name="languageCode">The language code (e.g., "en-US", "es-ES").</param>
    /// <exception cref="ArgumentException">Thrown when the language code is null or empty.</exception>
    public async Task DisableLanguageAsync(string languageCode)
    {
        ValidateLanguageCode(languageCode);

        egm.DisableLanguage(languageCode);
        await Task.Delay(LanguageChangeDelayMs);
    }

    /// <summary>
    /// Switches the active language by disabling the current language and enabling the target language.
    /// </summary>
    /// <param name="fromLanguageCode">The language code to disable.</param>
    /// <param name="toLanguageCode">The language code to enable.</param>
    public async Task SwitchLanguageAsync(string fromLanguageCode, string toLanguageCode)
    {
        ValidateLanguageCode(fromLanguageCode);
        ValidateLanguageCode(toLanguageCode);

        await DisableLanguageAsync(fromLanguageCode);
        await EnableLanguageAsync(toLanguageCode);
    }

    /// <summary>
    /// Enables multiple languages on the EGM.
    /// </summary>
    /// <param name="languageCodes">Collection of language codes to enable.</param>
    public async Task EnableLanguagesAsync(IEnumerable<string> languageCodes)
    {
        foreach(var languageCode in languageCodes)
        {
            await EnableLanguageAsync(languageCode);
        }
    }

    /// <summary>
    /// Disables multiple languages on the EGM.
    /// </summary>
    /// <param name="languageCodes">Collection of language codes to disable.</param>
    public async Task DisableLanguagesAsync(IEnumerable<string> languageCodes)
    {
        foreach(var languageCode in languageCodes)
        {
            await DisableLanguageAsync(languageCode);
        }
    }

    /// <summary>
    /// Configures the EGM to use only the specified language.
    /// Disables all other languages and enables the target language.
    /// </summary>
    /// <param name="languageCode">The language code to set as the only enabled language.</param>
    /// <param name="allLanguages">Collection of all available language codes.</param>
    public async Task SetSingleLanguageAsync(string languageCode, IEnumerable<string> allLanguages)
    {
        ValidateLanguageCode(languageCode);

        var otherLanguages = allLanguages.Where(lang => !lang.Equals(languageCode, StringComparison.OrdinalIgnoreCase));

        await DisableLanguagesAsync(otherLanguages);
        await EnableLanguageAsync(languageCode);
    }

    /// <summary>
    /// Cycles through a collection of languages, enabling each one sequentially.
    /// Useful for testing language switching behavior.
    /// </summary>
    /// <param name="languageCodes">Collection of language codes to cycle through.</param>
    /// <param name="actionPerLanguage">Optional action to execute after each language is enabled.</param>
    public async Task CycleLanguagesAsync(
        IEnumerable<string> languageCodes,
        Func<string, Task>? actionPerLanguage = null)
    {
        var languages = languageCodes.ToList();

        for(var i = 0; i < languages.Count; i++)
        {
            var currentLanguage = languages[i];
            var previousLanguage = i > 0 ? languages[i - 1] : null;

            if(previousLanguage != null)
            {
                await DisableLanguageAsync(previousLanguage);
            }

            await EnableLanguageAsync(currentLanguage);

            if(actionPerLanguage != null)
            {
                await actionPerLanguage(currentLanguage);
            }
        }
    }

    /// <summary>
    /// Validates that a language code is not null or empty.
    /// </summary>
    /// <param name="languageCode">The language code to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the language code is null or empty.</exception>
    private static void ValidateLanguageCode(string languageCode)
    {
        if(string.IsNullOrWhiteSpace(languageCode))
        {
            throw new ArgumentException("Language code cannot be null or empty.", nameof(languageCode));
        }

        if (!LanguageCodes.AllCodes.Contains(languageCode))
        {
            throw new ArgumentException("Invalid language code.", nameof(languageCode));
        }
    }

    #endregion
}
