namespace Tests.Controllers;

using Constants.GGA;
using Facades;

/// <summary>
/// Controls cashout operations by emulating button presses.
/// </summary>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
public class CashoutController(ButtonsFacade buttonsFacade)
{
    #region Public Methods

    /// <summary>
    /// Initiates a cashout by emulating the cashout button press.
    /// </summary>
    public async Task PressCashoutButtonAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.CashoutButtons.CashOut);

    /// <summary>
    /// Confirms a cashout by emulating the cashout confirmation button press.
    /// </summary>
    public async Task PressConfirmCashoutButtonAsync() =>
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.CashoutButtons.CashOutConfirm);

    #endregion
}
