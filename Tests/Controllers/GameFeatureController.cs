namespace Tests.Controllers;

/// <summary>
/// Controls special game features including re-spins, wheel bonus, and gamble operations during gameplay.
/// </summary>
/// <param name="gambleController">Controller for handling gamble features.</param>
/// <param name="reSpinController">Controller for handling re-spin features.</param>
/// <param name="wheelBonusController">Controller for handling wheel bonus features.</param>
public class GameFeatureController(
    GambleController gambleController,
    ReSpinController reSpinController,
    WheelBonusController wheelBonusController)
{
    #region Public Methods

    /// <summary>
    /// Handles all special features (re-spin, wheel bonus, and gamble) if active.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if any feature was handled; otherwise, false.</returns>
    public async Task<bool> HandleAllActiveFeaturesAsync(CancellationToken cancellationToken = default)
    {
        var reSpinHandled = await HandleReSpinIfActiveAsync(cancellationToken);
        var wheelBonusHandled = await HandleWheelBonusIfActiveAsync(cancellationToken);
        var gambleHandled = await HandleGambleIfActiveAsync(cancellationToken);
        
        return reSpinHandled || wheelBonusHandled || gambleHandled;
    }

    /// <summary>
    /// Handles the re-spin feature by emulating the appropriate button press if active.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if re-spin was handled; otherwise, false.</returns>
    private async Task<bool> HandleReSpinIfActiveAsync(CancellationToken cancellationToken = default) =>
        await reSpinController.HandleReSpinIfActiveAsync(cancellationToken);

    /// <summary>
    /// Handles the wheel bonus feature by emulating the appropriate button press if active.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if wheel bonus was handled; otherwise, false.</returns>
    private async Task<bool> HandleWheelBonusIfActiveAsync(CancellationToken cancellationToken = default) =>
        await wheelBonusController.HandleWheelBonusIfActiveAsync(cancellationToken);

    /// <summary>
    /// Handles the gamble feature if it should be processed.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if gamble was handled; otherwise, false.</returns>
    private async Task<bool> HandleGambleIfActiveAsync(CancellationToken cancellationToken = default) =>
        await gambleController.HandleGambleIfActiveAsync(cancellationToken);

    #endregion
}
