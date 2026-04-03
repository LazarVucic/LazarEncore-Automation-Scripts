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
    #region Public Methods

    /// <summary>
    /// Handles the re-spin feature by emulating the appropriate button press if active.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if re-spin was handled; otherwise, false.</returns>
    public async Task<bool> HandleReSpinIfActiveAsync(CancellationToken cancellationToken = default)
    {
        if (await IsRepeatBetFeatureActiveAsync())
        {
            await HandleReSpinAsync(cancellationToken);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Checks if any repeat-bet feature (re-spin or wheel bonus) is currently active.
    /// </summary>
    /// <returns>True if a repeat-bet feature is active; otherwise, false.</returns>
    public async Task<bool> IsRepeatBetFeatureActiveAsync()
    {
        var stateTypes = await gameStatusProvider.GetRunningFeaturesTypeAsync();
        return stateTypes.Contains(FeatureTypes.ReSpinFeature) || stateTypes.Contains(FeatureTypes.WheelBonus);
    }

    /// <summary>
    /// Handles the re-spin feature by emulating the appropriate button press.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task HandleReSpinAsync(CancellationToken cancellationToken = default)
    {
        await buttonsFacade.EmulatePhysicalButtonPressByIdAsync(
            PhysicalButtonIds.BetButtons.RepeatBet);
    }
    
    #endregion
}
