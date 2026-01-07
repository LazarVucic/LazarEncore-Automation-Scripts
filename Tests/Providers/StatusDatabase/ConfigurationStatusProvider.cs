namespace Tests.Providers.StatusDatabase;

using Constants.GGA;
using Facades;
using System.Text.Json.Nodes;

/// <summary>
/// Provides configuration and setup information from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class ConfigurationStatusProvider(StatusDatabaseFacade statusDatabaseFacade)
    : StatusDatabaseProviderBase(statusDatabaseFacade)
{
    #region Constants

    // JSON property names:
    private const string AvailableLanguagesProperty = "AvailableLanguages";
    private const string CurrentPlayerLanguageProperty = "CurrentPlayerLanguage";
    private const string EgvIdentifierProperty = "EgvIdentifier";
    private const string IsCashOutConfirmationRequiredProperty = "IsCashOutConfirmationRequired";

    #endregion

    #region Public Methods

    /// <summary>
    /// Retrieves the current player language from the EGM configuration.
    /// </summary>
    /// <returns>The current language code (e.g., "es-ES", "en-US").</returns>
    /// <exception cref="InvalidOperationException">Thrown if language configuration is not found or invalid.</exception>
    public async Task<string> GetCurrentLanguageAsync()
    {
        var langConfig = await GetStatusValueAsync<JsonNode>(
            StatusDatabasePaths.ConfigurationStatus.LanguageConfig);

        var currentLanguage = langConfig[CurrentPlayerLanguageProperty]?.GetValue<string>()
            ?? throw new InvalidOperationException($"{CurrentPlayerLanguageProperty} property not found in configuration status.");

        return currentLanguage;
    }

    /// <summary>
    /// Retrieves the list of enabled languages from the EGM configuration.
    /// </summary>
    /// <returns>Array of enabled language codes (e.g., ["en-US", "es-ES"]).</returns>
    /// <exception cref="InvalidOperationException">Thrown if language configuration is not found or invalid.</exception>
    public async Task<string[]> GetEnabledLanguagesAsync()
    {
        var langConfig = await GetStatusValueAsync<JsonNode>(
            StatusDatabasePaths.ConfigurationStatus.LanguageConfig);

        if(langConfig[AvailableLanguagesProperty] is not JsonArray availableLangs)
            throw new InvalidOperationException($"{AvailableLanguagesProperty} property not found or is not an array.");

        var languages = availableLangs
            .Select(lang => lang?.GetValue<string>())
            .Where(lang => !string.IsNullOrWhiteSpace(lang))
            .ToArray();

        if(languages.Length == 0)
            throw new InvalidOperationException("No available languages found in configuration.");

        return languages!;
    }

    /// <summary>
    /// Gets all enabled paytable identifiers (EGV) for the current theme.
    /// </summary>
    /// <returns>A list of enabled paytable identifiers.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the denomination information cannot be retrieved.</exception>
    public async Task<List<string>> GetEnabledPaytablesAsync()
    {
        var denomInfos = await GetStatusValueAsync<JsonArray>(
            StatusDatabasePaths.ConfigurationStatus.DenomInformationsConfig);

        var egvIdentifiers = denomInfos
            .Select(x => x?[EgvIdentifierProperty]?.GetValue<string>())
            .Where(id => id != null)
            .ToList();

        return egvIdentifiers!;
    }

    /// <summary>
    /// Checks if cashout confirmation is required on the EGM.
    /// </summary>
    /// <returns>True if confirmation is required; otherwise, false.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the service button configuration or confirmation property is not found.</exception>
    public async Task<bool> IsCashoutConfirmRequiredAsync()
    {
        var value = await GetStatusValueAsync<JsonNode>(
            StatusDatabasePaths.ConfigurationStatus.ServiceButtonConfig);

        var confirmRequired = value[IsCashOutConfirmationRequiredProperty]
            ?? throw new InvalidOperationException($"{IsCashOutConfirmationRequiredProperty} property not found in service button configuration.");

        return confirmRequired.GetValue<bool>();
    }

    #endregion
}
