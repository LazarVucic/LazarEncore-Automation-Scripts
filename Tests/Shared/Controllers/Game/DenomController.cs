namespace Tests.Shared.Controllers.Game;

/// <summary>
/// Controls denomination selection and paytable verification for the EGM.
/// </summary>
/// <param name="paytableProvider">Provider for paytable data and operations.</param>
/// <param name="configurationProvider">Provider for EGM configuration data.</param>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
public class DenomController(
    PaytableProvider paytableProvider, 
    ConfigurationStatusProvider configurationProvider,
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
    /// Retrieves the index for the specified paytable within the list of enabled payables.
    /// </summary>
    /// <param name="avv">The paytable identifier.</param>
    /// <returns>The index of the denom button for the given paytable.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the paytable is not found in the enabled paytables list.
    /// </exception>
    private async Task<int> GetDenomIndexByPaytableAsync(string avv)
    {
        var enabledPaytables = await configurationProvider.GetEnabledPaytablesAsync();

        var denomIndex = enabledPaytables.IndexOf(avv);

        if (denomIndex == -1)
        {
            throw new InvalidOperationException(
                $"Paytable {avv} is not enabled for the current theme.");
        }

        return denomIndex;
    }

    #endregion
}
