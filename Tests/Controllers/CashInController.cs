namespace Tests.Controllers;

using Constants.GGA;
using Facades;

/// <summary>
/// Controls cash-in operations by emulating button presses.
/// </summary>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
public class CashInController(ButtonsFacade buttonsFacade)
{
    #region Public Methods

    /// <summary>
    /// Initiates adding credits by emulating the add credits button press.
    /// </summary>
    public async Task PressAddCreditsButtonAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.CashInButtons.AddCredits);

    #endregion
}
