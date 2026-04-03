namespace Tests.Controllers;

using Constants.GGA;
using EgmClientsLite.Ascent;
using Facades;
using Interfaces;
using Providers;

/// <summary>
/// Controls denomination selection and paytable verification for the EGM.
/// </summary>
/// <param name="paytableProvider">Provider for paytable data and operations.</param>
/// <param name="paytableConfiguration">Configuration provider for retrieving available paytables.</param>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
public class DenomController(
    PaytableProvider paytableProvider, 
    IPaytableConfiguration paytableConfiguration,
    ButtonsFacade buttonsFacade)
{
    #region Constants

    // Timing: Delay after selecting a new denom
    private const int DenomSwitchDelayMs = 500;

    #endregion

    #region Public Methods

    /// <summary>
    /// Verifies that the correct denomination is selected based on the paytable identifier.
    /// Switches to the correct denomination if the current paytable does not match.
    /// </summary>
    /// <param name="avv">The paytable identifier to verify and switch to if needed.</param>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the paytable is not enabled for the current theme.
    /// </exception>
    public async Task SelectEnabledDenomByPaytableAsync(string avv)
    {
        var paytable = await paytableProvider.GetActivePaytableAsync();

        if (avv != paytable)
        {
            var denomIndex = await GetDenomIndexByPaytableAsync(avv);

            await buttonsFacade.EmulateButtonPressByNameAsync(
                ButtonNames.DenomButtons.GetDenomButtonName(denomIndex)
            );

            await Task.Delay(DenomSwitchDelayMs);
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Gets the 1-based denomination index for a given paytable identifier.
    /// </summary>
    /// <param name="avv">The paytable identifier to search for.</param>
    /// <returns>The 1-based denomination index for the specified paytable.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the paytable is not enabled for the current theme.
    /// </exception>
    private async Task<int> GetDenomIndexByPaytableAsync(string avv)
    {
        var egvIdentifiers = await paytableConfiguration.GetEnabledPaytablesAsync();

        var denomIndex = egvIdentifiers.FindIndex(table => table == avv);

        if(denomIndex == -1)
        {
            throw new InvalidOperationException(
                $"AVV '{avv}' is not enabled for the current theme. " +
                $"Available paytables: [{string.Join(", ", egvIdentifiers)}]");
        }

        return denomIndex + 1;
    }

    #endregion
}
