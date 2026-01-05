namespace Tests.Providers.StatusDatabase;

using Constants.GGA;
using Facades;
using System.Text.Json.Nodes;

/// <summary>
/// Responsible for querying game state information from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class GameFlowStatusProvider(StatusDatabaseFacade statusDatabaseFacade) :
    StatusDatabaseProviderBase(statusDatabaseFacade)
{
    #region Constants

    // Game state names:
    private const string BaseGameState = "BaseGame";
    private const string BonusGameState = "BonusGame";
    private const string FreeGameState = "FreeGame";

    // JSON property names:
    private const string TypeProperty = "Type";

    #endregion

    #region Public Methods

    /// <summary>
    /// Retrieves the current running feature types from the EGM.
    /// </summary>
    /// <returns>A string array of running features.</returns>
    /// <remarks>If no features are running, an empty string array is returned.</remarks>
    public async Task<string[]> GetRunningFeaturesTypeAsync()
    {
        var runningFeatures = await GetStatusValueAsync<JsonNode>(
            StatusDatabasePaths.GameFlowStatus.RunningFeatures);

        if (runningFeatures is JsonArray array)
        {
            if (array.Count == 0)
                return [];

            var types = array
                .Select(feature => feature?[TypeProperty]?.GetValue<string>())
                .Where(type => !string.IsNullOrEmpty(type))
                .ToArray();

            return types!;
        }

        // If it's not an array or is null, treat as no features running
        if (runningFeatures is null)
            return [];

        throw new InvalidDataException("Cannot parse the running feature type.");
    }

    /// <summary>
    /// Checks if the game is currently in base game state.
    /// </summary>
    /// <returns>True if base game is running; otherwise, false.</returns>
    public async Task<bool> IsInBaseGameAsync()
    {
        var stateTypes = await GetRunningFeaturesTypeAsync();

        return stateTypes.Contains(BaseGameState);
    }

    /// <summary>
    /// Checks if the game is currently in a bonus-centric state.
    /// </summary>
    /// <returns>True if in bonus game state; otherwise, false.</returns>
    public async Task<bool> IsInBonusGameAsync()
    {
        var stateTypes = await GetRunningFeaturesTypeAsync();
        return stateTypes.Contains(BonusGameState) || stateTypes.Contains(FreeGameState);
    }

    #endregion
}
