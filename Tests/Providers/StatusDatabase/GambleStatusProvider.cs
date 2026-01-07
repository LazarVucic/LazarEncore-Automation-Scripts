namespace Tests.Providers.StatusDatabase;

using Facades;
using Constants.GGA;

/// <summary>
/// Responsible for querying gamble feature state information from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class GambleStatusProvider(StatusDatabaseFacade statusDatabaseFacade) 
    : StatusDatabaseProviderBase(statusDatabaseFacade)
{
    #region Public Methods

    /// <summary>
    /// Checks if the gamble feature is currently active on the EGM.
    /// </summary>
    /// <returns>True if gamble is active; otherwise, false.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the IsActive property is not found in gamble status.</exception>
    public async Task<bool> IsGambleActiveAsync()
    {
        return await GetStatusValueAsync<bool>(
            StatusDatabasePaths.GambleStatus.IsActive);
    }

    #endregion
}
