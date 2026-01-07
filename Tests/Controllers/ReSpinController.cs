namespace Tests.Controllers;

using Constants.GGA;
using Facades;
using Providers.StatusDatabase;

/// <summary>
/// Controller for handling re-spin feature operations.
/// </summary>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
/// <param name="gameStatusProvider">Provider for game status information.</param>
public class ReSpinController(
    ButtonsFacade buttonsFacade,
    GameFlowStatusProvider gameStatusProvider)
{
    #region Constants

    // Feature types
    private const string ReSpinFeatureType = "ReSpinFeature";

    #endregion

    #region Public Methods

    /// <summary>
    /// Checks if the re-spin feature is currently active.
    /// </summary>
    /// <returns>True if re-spin feature is active; otherwise, false.</returns>
    public async Task<bool> IsReSpinActiveAsync()
    {
        var stateTypes = await gameStatusProvider.GetRunningFeaturesTypeAsync();
        return stateTypes.Contains(ReSpinFeatureType);
    }

    /// <summary>
    /// Handles the re-spin feature by emulating the appropriate button press.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task HandleReSpinAsync(CancellationToken cancellationToken = default)
    {
        await buttonsFacade.EmulateButtonPressByNameAsync(
            ButtonNames.GameplayButtons.HoldAndSpinPressToSpin);
    }

    /// <summary>
    /// Handles the re-spin feature by emulating the appropriate button press if active.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if re-spin was handled; otherwise, false.</returns>
    public async Task<bool> HandleReSpinIfActiveAsync(CancellationToken cancellationToken = default)
    {
        if (await IsReSpinActiveAsync())
        {
            await HandleReSpinAsync(cancellationToken);
            return true;
        }
        return false;
    }

    #endregion
}
