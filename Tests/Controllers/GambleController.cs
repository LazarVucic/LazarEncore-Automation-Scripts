namespace Tests.Controllers;

using Constants.GGA;
using Facades;
using Providers.StatusDatabase;

/// <summary>
/// Controller for orchestrating gamble feature operations including suit/color selection, wager control, and win management.
/// </summary>
/// <param name="gameSpeedController">Controller for adjusting game speed during gamble handling.</param>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
/// <param name="gambleStatusProvider">Provider for querying gamble status.</param>
/// <param name="winCountingStatusProvider">Provider for querying win rollup status.</param>
public class GambleController(
    GameSpeedController gameSpeedController,
    ButtonsFacade buttonsFacade,
    GambleStatusProvider gambleStatusProvider,
    WinCountingStatusProvider winCountingStatusProvider)
{
    #region Constants

    // Delay for gamble operations:
    private const int GambleWaitDelayMs = 100;

    #endregion

    #region Public Methods

    /// <summary>
    /// Determines if gamble should be handled based on active state and rollup status.
    /// </summary>
    /// <returns>True if gamble is active and rollup status is Counting or Idle; otherwise, false.</returns>
    public async Task<bool> ShouldHandleGambleAsync()
    {
        var isActive = await gambleStatusProvider.IsGambleActiveAsync();

        if (!isActive)
        {
            return false;
        }

        return await winCountingStatusProvider.CanHandleWinRollupAsync();
    }

    /// <summary>
    /// Handles the complete gamble sequence by waiting for rollup to reach idle state, then taking the win.
    /// </summary>
    public async Task HandleGambleAsync()
    {
        while (!await winCountingStatusProvider.IsWinRollupIdleAsync())
        {
            await Task.Delay(GambleWaitDelayMs);
        }

        await gameSpeedController.DecreaseSpeedAsync();
        
        await GambleTakeWinAsync();
    }

    /// <summary>
    /// Handles the gamble feature if it should be processed.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if gamble was handled; otherwise, false.</returns>
    public async Task<bool> HandleGambleIfActiveAsync(CancellationToken cancellationToken = default)
    {
        if(await ShouldHandleGambleAsync())
        {
            await HandleGambleAsync();
            return true;
        }
        return false;
    }

    /// <summary>
    /// Takes the win immediately by pressing the Take Win button.
    /// </summary>
    public async Task GambleTakeWinAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.TakeWinImmediately);

    /// <summary>
    /// Enters the gamble feature by pressing the Enter Gamble button.
    /// </summary>
    public async Task EnterGambleAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.EnterGamble);

    /// <summary>
    /// Selects the Heart suit in the gamble feature.
    /// </summary>
    public async Task SelectHeartAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.Heart);

    /// <summary>
    /// Selects the Diamond suit in the gamble feature.
    /// </summary>
    public async Task SelectDiamondAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.Diamond);

    /// <summary>
    /// Selects the Spade suit in the gamble feature.
    /// </summary>
    public async Task SelectSpadeAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.Spade);

    /// <summary>
    /// Selects the Club suit in the gamble feature.
    /// </summary>
    public async Task SelectClubsAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.Club);

    /// <summary>
    /// Selects the Black color in the gamble feature.
    /// </summary>
    public async Task SelectBlackAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.Black);

    /// <summary>
    /// Selects the Red color in the gamble feature.
    /// </summary>
    public async Task SelectRedAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.Red);

    /// <summary>
    /// Increases the wager amount in the gamble feature.
    /// </summary>
    public async Task IncreaseWagerAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.Increase);

    /// <summary>
    /// Decreases the wager amount in the gamble feature.
    /// </summary>
    public async Task DecreaseWagerAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GambleButtons.Decrease);

    #endregion
}
