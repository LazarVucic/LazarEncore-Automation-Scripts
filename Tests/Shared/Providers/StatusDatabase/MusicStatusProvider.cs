namespace Tests.Shared.Providers.StatusDatabase;

/// <summary>
/// Provides access to music status properties from the EGM StatusDatabase.
/// </summary>
/// <remarks>
/// Requires <c>MusicStatus</c> to be published in the game's StatusDatabase.
/// This is a game-specific status — confirm the game under test exposes it before using.
/// </remarks>
/// <param name="statusDatabaseFacade">Facade for querying EGM status properties.</param>
public class MusicStatusProvider(StatusDatabaseFacade statusDatabaseFacade)
    : StatusDatabaseProviderBase(statusDatabaseFacade)
{
    /// <summary>
    /// Gets the current music state integer from the EGM.
    /// </summary>
    /// <returns>
    /// 0 when base game music is (or should be) active.
    /// Any non-zero value indicates bonus/feature music is playing.
    /// </returns>
    public async Task<int> GetMusicStateAsync()
    {
        return await GetStatusValueAsync<int>(
            StatusDatabasePaths.MusicStatus.MusicState);
    }

    /// <summary>
    /// Gets whether music is currently enabled on the EGM.
    /// </summary>
    public async Task<bool> GetMusicEnabledAsync()
    {
        return await GetStatusValueAsync<bool>(
            StatusDatabasePaths.MusicStatus.MusicEnabled);
    }
}
