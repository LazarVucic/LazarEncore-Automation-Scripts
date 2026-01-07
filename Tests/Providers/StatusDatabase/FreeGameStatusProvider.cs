namespace Tests.Providers.StatusDatabase;

using Constants.GGA;
using Facades;

/// <summary>
/// Provides access to Free Game status properties from the EGM.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class FreeGameStatusProvider(StatusDatabaseFacade statusDatabaseFacade)
	: StatusDatabaseProviderBase(statusDatabaseFacade)
{
	/// <summary>
	/// Gets the current free game spin counter.
	/// </summary>
	public async Task<int> GetSpinCounterAsync()
	{
		return await GetStatusValueAsync<int>(
            StatusDatabasePaths.FreeGameStatus.SpinCounter);
	}

	/// <summary>
	/// Gets the total number of free spins awarded.
	/// </summary>
	public async Task<int> GetNumSpinsAsync()
	{
		return await GetStatusValueAsync<int>(
            StatusDatabasePaths.FreeGameStatus.NumSpins);
	}

	/// <summary>
	/// Gets the number of additional free spins awarded.
	/// </summary>
	public async Task<int> GetAdditionalSpinsAsync()
	{
		return await GetStatusValueAsync<int>(
            StatusDatabasePaths.FreeGameStatus.AdditionalSpins);
	}

	/// <summary>
	/// Checks if the free game start display is visible.
	/// </summary>
	public async Task<bool> GetIsStartDisplayVisibleAsync()
	{
		return await GetStatusValueAsync<bool>(
            StatusDatabasePaths.FreeGameStatus.IsStartDisplayVisible);
	}

	/// <summary>
	/// Checks if the free game start button is enabled.
	/// </summary>
	public async Task<bool> GetIsStartButtonEnabledAsync()
	{
		return await GetStatusValueAsync<bool>(
            StatusDatabasePaths.FreeGameStatus.IsStartButtonEnabled);
	}

	/// <summary>
	/// Checks if a bonus was triggered for free games.
	/// </summary>
	public async Task<bool> GetIsBonusTriggeredAsync()
	{
		return await GetStatusValueAsync<bool>(
            StatusDatabasePaths.FreeGameStatus.IsBonusTriggered);
	}
}
