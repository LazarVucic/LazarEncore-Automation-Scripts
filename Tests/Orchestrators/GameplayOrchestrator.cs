namespace Tests.Orchestrators;

using Controllers;
using Providers.StatusDatabase;

/// <summary>
/// Orchestrates high-level gameplay workflows by coordinating game cycle, snippet, and feature operations.
/// </summary>
/// <param name="gameCycleController">Controller for core game cycle operations.</param>
/// <param name="snippetController">Controller for snippet management.</param>
/// <param name="featureController">Controller for special game features.</param>
/// <param name="cashInController">Controller for cash-in operations.</param>
/// <param name="gameStatusProvider">Provider for game state information.</param>
/// <param name="gameFlowStatusProvider">Provider for querying running game features.</param>
public class GameplayOrchestrator(
    GameCycleController gameCycleController,
    SnippetController snippetController,
    GameFeatureController featureController,
    CashInController cashInController,
    GameStatusProvider gameStatusProvider,
    GameFlowStatusProvider gameFlowStatusProvider)
{
    #region Constants

    private const int PollingDelayMs = 500;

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
    /// Uploads a snippet XML file to the EGM. Use this when uploading a file containing multiple snippets.
    /// </summary>
    /// <param name="filePath">The path to the XML snippet file.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <exception cref="ArgumentException">Thrown when filePath is null or empty.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the file doesn't exist.</exception>
    public async Task UploadSnippetAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        await snippetController.UploadSnippetFromFileAsync(filePath, cancellationToken);
    }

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
    /// Activates and starts a snippet by name. Use this when the XML file has already been uploaded.
    /// </summary>
    /// <param name="snippetName">The name of the snippet to activate and start.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task ActivateAndStartSnippetAsync(
        string snippetName,
        CancellationToken cancellationToken = default)
    {
        await snippetController.ActivateAndStartSnippetByNameAsync(snippetName, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Waits for the game cycle to complete, handling re-spin features and gamble logic.
    /// </summary>
    /// <param name="onFirstSeenFeature">
    /// Optional callback invoked the first time a new feature type becomes the running feature.
    /// Since only one feature runs at a time, this fires whenever the current feature changes to
    /// one that has not been seen before during this wait. The callback fires before feature-handling
    /// for that iteration, giving callers a window to capture state (e.g. a screenshot) before the
    /// feature is dismissed. The initial running feature at call time is pre-seeded so it never
    /// triggers the callback — callers are expected to have already captured that state.
    /// </param>
    /// <param name="featuresToCapture">
    /// Optional allowlist of feature type names that may trigger the callback. When provided, only
    /// features whose type is in this set will invoke <paramref name="onFirstSeenFeature"/>; all
    /// other first-seen transitions are silently skipped. When null, all newly seen features fire
    /// the callback. Has no effect when <paramref name="onFirstSeenFeature"/> is null.
    /// </param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task WaitForGameCompletionAsync(
        Func<string, Task>? onFirstSeenFeature = null,
        IReadOnlySet<string>? featuresToCapture = null,
        CancellationToken cancellationToken = default)
    {
        string[] previousFeatures = [];
        var seenFeatures = new HashSet<string>();

        if (onFirstSeenFeature is not null)
        {
            // Seed with whatever is running now so the initial state (already captured
            // by the caller before this method was invoked) does not trigger a callback.
            previousFeatures = await gameFlowStatusProvider.GetRunningFeaturesTypeAsync();
            seenFeatures.UnionWith(previousFeatures);
        }

        while (await gameStatusProvider.IsGameCycleActiveAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(PollingDelayMs, cancellationToken);

            if (onFirstSeenFeature is not null)
            {
                var currentFeatures = await gameFlowStatusProvider.GetRunningFeaturesTypeAsync();
                if (!new HashSet<string>(currentFeatures).SetEquals(previousFeatures))
                {
                    // Invoke the callback only for features that haven't been seen before,
                    // and only when they appear in the allowlist (if one was provided).
                    // Re-entries and unlisted features (e.g. gamble offering) are silently skipped.
                    foreach (var feature in currentFeatures.Where(seenFeatures.Add))
                    {
                        if (featuresToCapture is null || featuresToCapture.Contains(feature))
                            await onFirstSeenFeature(feature);
                    }

                    previousFeatures = currentFeatures;
                }
            }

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
