namespace Tests.Providers.StatusDatabase;

using Constants.GGA;
using Facades;

/// <summary>
/// Provides game rules and payline page information from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class GameRulesStatusProvider(StatusDatabaseFacade statusDatabaseFacade) 
    : StatusDatabaseProviderBase(statusDatabaseFacade)
{
    #region Public Methods

    /// <summary>
    /// Retrieves the number of active game rule pages from the Status Database.
    /// </summary>
    /// <returns>The number of game rule pages.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the NumActivePages property is not found in the status.</exception>
    public async Task<int> GetGameRulePagesAsync()
    {
        return await GetStatusValueAsync<int>(
            StatusDatabasePaths.GameRulesStatus.NumActivePages);
    }

    /// <summary>
    /// Retrieves the total number of payline steps from the Status Database.
    /// Tries multiple paths to support different UTP versions.
    /// </summary>
    /// <returns>The total number of payline steps.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the TotalPaylineSteps property is not found in any supported path.</exception>
    public async Task<int> GetPaylinePageCountAsync()
    {
        return await GetStatusValueWithFallbackAsync<int>(
            StatusDatabasePaths.GameRulesPaylinesStatus.TotalPaylineSteps,
            StatusDatabasePaths.GameRulesStatus.TotalPaylineSteps);
    }

    /// <summary>
    /// Retrieves the current payline step from the Status Database.
    /// Tries multiple paths to support different UTP versions.
    /// </summary>
    /// <returns>The current payline step index.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the CurrentPaylineStep property is not found in any supported path.</exception>
    public async Task<int> GetCurrentPaylinePageAsync()
    {
        return await GetStatusValueWithFallbackAsync<int>(
            StatusDatabasePaths.GameRulesPaylinesStatus.CurrentPaylineStep,
            StatusDatabasePaths.GameRulesStatus.CurrentPaylineStep);
    }

    #endregion
}
