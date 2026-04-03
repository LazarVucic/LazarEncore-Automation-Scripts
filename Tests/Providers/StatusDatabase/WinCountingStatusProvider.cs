namespace Tests.Providers.StatusDatabase;

using Facades;
using Constants.GGA;

/// <summary>
/// Responsible for querying win counting and rollup state information from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class WinCountingStatusProvider(StatusDatabaseFacade statusDatabaseFacade) :
    StatusDatabaseProviderBase(statusDatabaseFacade)
{
    #region Constants

    // Win rollup status values:
    private const string IdleStatus = "Idle";
    private const string CountingStatus = "Counting";

    #endregion

    #region Public Methods

    /// <summary>
    /// Retrieves the current win rollup status from the EGM.
    /// </summary>
    /// <returns>The current win rollup status as a string.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the Status property is not found in win counting status.</exception>
    public async Task<string> GetWinRollupStatusAsync()
    {
        return await GetStatusValueAsync<string>(
            StatusDatabasePaths.WinCountingStatus.Status);
    }

    /// <summary>
    /// Checks if the win rollup status is currently idle.
    /// </summary>
    /// <returns>True if win rollup status is idle; otherwise, false.</returns>
    public async Task<bool> IsWinRollupIdleAsync()
    {
        var status = await GetWinRollupStatusAsync();
        return status == IdleStatus;
    }

    /// <summary>
    /// Checks if the win rollup status is currently counting.
    /// </summary>
    /// <returns>True if win rollup status is counting; otherwise, false.</returns>
    public async Task<bool> IsWinRollupCountingAsync()
    {
        var status = await GetWinRollupStatusAsync();
        return status == CountingStatus;
    }

    /// <summary>
    /// Checks if the win rollup is in a state that can be handled (Counting or Idle).
    /// </summary>
    /// <returns>True if win rollup status is Counting or Idle; otherwise, false.</returns>
    public async Task<bool> CanHandleWinRollupAsync()
    {
        var status = await GetWinRollupStatusAsync();
        return status == CountingStatus || status == IdleStatus;
    }

    #endregion
}
