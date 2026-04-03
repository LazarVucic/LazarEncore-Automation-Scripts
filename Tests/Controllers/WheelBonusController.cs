namespace Tests.Controllers;

using Constants.GGA;
using Facades;
using Providers.StatusDatabase;

/// <summary>
/// Controller for handling wheel bonus feature operations.
/// </summary>
/// <param name="buttonsFacade">Facade for emulating button presses.</param>
/// <param name="gameStatusProvider">Provider for game status information.</param>
public class WheelBonusController(
    ButtonsFacade buttonsFacade,
    GameFlowStatusProvider gameStatusProvider)
{
    #region Public Methods

    /// <summary>
    /// Handles the wheel bonus feature by emulating the appropriate button press if active.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if wheel bonus was handled; otherwise, false.</returns>
    public async Task<bool> HandleWheelBonusIfActiveAsync(CancellationToken cancellationToken = default)
    {
        if (await IsWheelBonusActiveAsync())
        {
            await HandleWheelBonusAsync(cancellationToken);
            return true;
        }
        return false;
    }

    /// <summary>
    /// Checks if wheel bonus feature is currently active.
    /// </summary>
    /// <returns>True if wheel bonus is active; otherwise, false.</returns>
    public async Task<bool> IsWheelBonusActiveAsync()
    {
        var stateTypes = await gameStatusProvider.GetRunningFeaturesTypeAsync();
        return stateTypes.Contains(FeatureTypes.WheelBonus);
    }

    /// <summary>
    /// Handles the wheel bonus feature by emulating the appropriate button press.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task HandleWheelBonusAsync(CancellationToken cancellationToken = default)
    {
        await buttonsFacade.EmulatePhysicalButtonPressByIdAsync(
            PhysicalButtonIds.BetButtons.RepeatBet);
    }
    
    #endregion
}
