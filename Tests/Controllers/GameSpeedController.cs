namespace Tests.Controllers;

using Facades;

/// <summary>
/// Responsible for controlling game speed (time scale).
/// </summary>
/// <param name="gameSpeedFacade">Facade for setting the game time scale.</param>
public class GameSpeedController(GameSpeedFacade gameSpeedFacade)
{
    #region Constants

    private const int MaxTimeScale = 10;
    private const int MinTimeScale = 1;

    #endregion

    #region Public Methods

    /// <summary>
    /// Increases the game speed to the specified time scale (default: 10x).
    /// </summary>
    /// <param name="timeScale">The time scale value to set. Defaults to 10.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if timeScale is outside the valid range (1-10).</exception>
    public async Task IncreaseSpeedAsync(int timeScale = MaxTimeScale) =>
        await SetSpeedAsync(timeScale);

    /// <summary>
    /// Decreases the game speed to the specified time scale (default: 1x).
    /// </summary>
    /// <param name="timeScale">The time scale value to set. Defaults to 1.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if timeScale is outside the valid range (1-10).</exception>
    public async Task DecreaseSpeedAsync(int timeScale = MinTimeScale) =>
        await SetSpeedAsync(timeScale);

    #endregion

    #region Private Methods

    /// <summary>
    /// Sets the game speed to the specified time scale after validation.
    /// </summary>
    /// <param name="timeScale">The time scale value to set.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if timeScale is outside the valid range (1-10).</exception>
    private async Task SetSpeedAsync(int timeScale)
    {
        if (timeScale < MinTimeScale || timeScale > MaxTimeScale)
            throw new ArgumentOutOfRangeException(nameof(timeScale), $"Time scale must be between {MinTimeScale} and {MaxTimeScale}.");

        await gameSpeedFacade.SetTimeScaleAsync(timeScale);
    }

    #endregion
}