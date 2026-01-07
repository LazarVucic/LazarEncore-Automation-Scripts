namespace Tests.Orchestrators;

using Controllers;
using Providers.StatusDatabase;

/// <summary>
/// Orchestrates high-level gameplay workflows by coordinating game cycle, snippet, and feature operations.
/// </summary>
/// <param name="gameCycleController">Controller for core game cycle operations.</param>
/// <param name="snippetController">Controller for snippet management.</param>
/// <param name="featureController">Controller for special game features.</param>
/// <param name="cashInController">Controller for special game features.</param>
/// <param name="gameStatusProvider">Provider for game state information.</param>
public class GameplayOrchestrator(
    GameCycleController gameCycleController,
    SnippetController snippetController,
    GameFeatureController featureController,
    CashInController cashInController,
    GameStatusProvider gameStatusProvider)
{
    #region Constants

    // Timing (delays)
    private const int PollingDelayMs = 1000;

    #endregion

    #region Public Methods

    /// <summary>
    /// Ensures the EGM has credits by adding them via button press.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task EnsureCreditsAsync(CancellationToken cancellationToken = default)
    {
        await cashInController.PressAddCreditsButtonAsync();
    }

    /// <summary>
    /// Starts a game round.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task StartGameAsync(CancellationToken cancellationToken = default) =>
        await gameCycleController.StartGameAsync(cancellationToken);

    /// <summary>
    /// Seeds a snippet by uploading, activating, and starting it from the specified file path.
    /// </summary>
    /// <param name="filePath">The path to the XML snippet file.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <exception cref="ArgumentException">Thrown when filePath is null or empty.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the file doesn't exist.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the snippet is not found after upload.</exception>
    public async Task SeedSnippetAndStartGameAsync(
        string filePath, 
        CancellationToken cancellationToken = default)
    {
        await snippetController.UploadActivateAndStartSnippetAsync(filePath, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Waits for the game cycle to complete, handling re-spin features and gamble logic.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task WaitForGameCompletionAsync(CancellationToken cancellationToken = default)
    {
        while (await gameStatusProvider.IsGameCycleActiveAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(PollingDelayMs, cancellationToken);

            await featureController.HandleAllActiveFeaturesAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Waits until the bonus game starts by polling the game status, then starts it.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task WaitForBonusGameAndStartAsync(CancellationToken cancellationToken = default) =>
        await gameCycleController.WaitForBonusGameAndStartAsync(cancellationToken);

    #endregion
}
