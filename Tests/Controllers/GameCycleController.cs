namespace Tests.Controllers;

using Facades;
using Constants.GGA;
using Providers.StatusDatabase;

/// <summary>
/// Controls core game cycle operations including starting games and waiting for game state transitions.
/// </summary>
/// <param name="gameStatusProvider">Provider for game status information.</param>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
/// <param name="selfPlayFacade">Facade for self-play game automation.</param>
public class GameCycleController(
    GameFlowStatusProvider gameStatusProvider,
    ButtonsFacade buttonsFacade,
    SelfPlayFacade selfPlayFacade)
{
    #region Constants
    
    // Timing (delays)
    private const int PollingDelayMs = 1000;

    #endregion

    #region Public Methods

    /// <summary>
    /// Starts a game round by emulating the StartGame button press.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task StartGameAsync(CancellationToken cancellationToken = default) =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GameplayButtons.StartGame);

    /// <summary>
    /// Plays a single game round using self-play automation.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task PlaySingleGameAsync(CancellationToken cancellationToken = default) =>
        await selfPlayFacade.StartSingleGameAsync();

    /// <summary>
    /// Waits for the bonus game to start, then starts it.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task WaitForBonusGameAndStartAsync(CancellationToken cancellationToken = default)
    {
        await WaitForBonusGameAsync(cancellationToken);
        await PlaySingleGameAsync(cancellationToken);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Waits until the bonus game starts by polling the game state.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    private async Task WaitForBonusGameAsync(CancellationToken cancellationToken = default)
    {
        while(!await gameStatusProvider.IsInBonusGameAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(PollingDelayMs, cancellationToken);
        }
    }

    #endregion
}
