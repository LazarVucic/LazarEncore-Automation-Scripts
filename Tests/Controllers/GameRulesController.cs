namespace Tests.Controllers;

using Constants.GGA;
using Facades;
using Providers;

/// <summary>
/// Controls game rules navigation and queries for game rule and payline pages.
/// </summary>
/// <param name="gameRulesFacade">Facade for opening and closing game rules UI.</param>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
/// <param name="gameRulesProvider">Provider for querying game rules information.</param>
public class GameRulesController(
    GameRulesFacade gameRulesFacade, 
    ButtonsFacade buttonsFacade)
{
    #region Public Methods

    /// <summary>
    /// Opens the game rules screen and verifies it is visible.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the game rules screen is not visible after opening.</exception>
    public async Task EnterGameRulesAsync()
    {
        await gameRulesFacade.OpenAsync();

        if(!await gameRulesFacade.IsVisibleAsync())
            throw new InvalidOperationException("Game Rules is not visible after entering.");
    }

    /// <summary>
    /// Closes the game rules screen and verifies it is no longer visible.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the game rules screen is still visible after closing.</exception>
    public async Task ExitGameRulesAsync()
    {
        await gameRulesFacade.CloseAsync();

        if(await gameRulesFacade.IsVisibleAsync())
            throw new InvalidOperationException("Game Rules is still visible after exiting.");
    }

    /// <summary>
    /// Advances to the next payline page by emulating a button press.
    /// </summary>
    public async Task NavigateToNextPaylinePageAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GameRulesButtons.GameRulesPaylinesNextPage);

    /// <summary>
    /// Advances to the next game rules page by emulating a button press.
    /// </summary>
    public async Task NavigateToNextGameRulesPageAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GameRulesButtons.GameRulesNextPage);

    #endregion
}
