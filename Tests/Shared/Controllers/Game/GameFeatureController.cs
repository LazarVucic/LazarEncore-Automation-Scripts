namespace Tests.Shared.Controllers.Game;

/// <summary>
/// Controls special game features including re-spins and gamble operations during gameplay.
/// </summary>
/// <param name="gambleController">Controller for handling gamble features.</param>
/// <param name="reSpinController">Controller for handling re-spin features.</param>
public class GameFeatureController(
    GambleController gambleController,
    ReSpinController reSpinController)
{
    #region Public Methods

    /// <summary>
    /// Handles the re-spin feature by emulating the appropriate button press if active.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if re-spin was handled; otherwise, false.</returns>
    public async Task<bool> HandleReSpinIfActiveAsync(CancellationToken cancellationToken = default) =>
        await reSpinController.HandleReSpinIfActiveAsync(cancellationToken);

    /// <summary>
    /// Handles the gamble feature if it should be processed.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if gamble was handled; otherwise, false.</returns>
    public async Task<bool> HandleGambleIfActiveAsync(CancellationToken cancellationToken = default) =>
        await gambleController.HandleGambleIfActiveAsync(cancellationToken);

    /// <summary>
    /// Handles all special features (re-spin and gamble) if active.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>True if any feature was handled; otherwise, false.</returns>
    public async Task<bool> HandleAllActiveFeaturesAsync(CancellationToken cancellationToken = default)
    {
        var reSpinHandled = await HandleReSpinIfActiveAsync(cancellationToken);
        var gambleHandled = await HandleGambleIfActiveAsync(cancellationToken);
        
        return reSpinHandled || gambleHandled;
    }

    #endregion
}
