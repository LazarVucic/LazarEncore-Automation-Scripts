namespace Tests.Providers.StatusDatabase;

using Constants.GGA;
using Facades;

/// <summary>
/// Responsible for querying game state information from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class GameStatusProvider(StatusDatabaseFacade statusDatabaseFacade) :
    StatusDatabaseProviderBase(statusDatabaseFacade)
{
    #region Public Methods

    /// <summary>
    /// Checks if a game cycle is currently active.
    /// </summary>
    /// <returns>True if a game cycle is active; otherwise, false.</returns>
    /// <exception cref="InvalidOperationException">Thrown if GameCycleActive property not found.</exception>
    public async Task<bool> IsGameCycleActiveAsync()
    {
        return await GetStatusValueAsync<bool>(
            StatusDatabasePaths.GameStatus.GameCycleActive);
    }

    #endregion
}
