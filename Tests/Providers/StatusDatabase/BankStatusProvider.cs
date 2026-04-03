namespace Tests.Providers.StatusDatabase;

using Constants.GGA;
using Facades;

/// <summary>
/// Provides cashout and bank status information from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class BankStatusProvider(StatusDatabaseFacade statusDatabaseFacade) 
    : StatusDatabaseProviderBase(statusDatabaseFacade)
{
    #region Public Methods

    /// <summary>
    /// Checks if the cashout feature is currently available on the EGM.
    /// </summary>
    /// <returns>True if cashout is available; otherwise, false.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the cashout status property is not found.</exception>
    public async Task<bool> IsCashoutEnabledAsync()
    {
        return await GetStatusValueAsync<bool>(
            StatusDatabasePaths.BankStatus.IsCashOutOfferable);
    }

    #endregion
}
