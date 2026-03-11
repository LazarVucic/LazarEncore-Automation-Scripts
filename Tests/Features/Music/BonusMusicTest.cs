namespace Tests.Features.Music;

using Microsoft.Extensions.Configuration;

/// <summary>
/// Verifies that bonus music (reel spin music) does not persist into the base game
/// after Free Games complete.
/// </summary>
/// <remarks>
/// Bug: Reel spin music continues playing in the base game after a Free Games bonus completes.
/// Acceptance criteria: MusicState must equal 0 once the Free Game bonus is finished and
/// the game has returned to idle base game state.
///
/// Configuration: Set <c>BonusMusicSettings:SnippetsDirectory</c> in appsettings.json to
/// the folder containing your Free Games gaff snippet XML files. Every .xml file in that
/// folder becomes a separate test case.
///
/// Prerequisites:
/// - EGM must be connected and game loaded.
/// - The game must expose <c>MusicStatus</c> in its StatusDatabase.
/// </remarks>
[TestFixture]
public class BonusMusicTest : EgmTestBase
{
    #region Constants

    // Expected MusicState when base game music is (or should be) active.
    private const int BaseGameMusicState = 0;

    // How long to wait between polling calls (ms).
    private const int PollingDelayMs = 1000;

    // Settling delay after the bonus ends before checking music state (ms).
    private const int PostBonusSettleMs = 2000;

    // Maximum time to wait for the bonus to appear after the base spin (ms).
    private const int BonusTriggerTimeoutMs = 60_000;

    // Maximum time to wait for the bonus to fully complete (ms).
    private const int BonusCompleteTimeoutMs = 600_000; // 10 minutes

    #endregion

    #region Fields

    private IUtpCommandService _utpCommandService = null!;
    private StatusDatabaseFacade _statusDatabaseFacade = null!;
    private MusicStatusProvider _musicStatusProvider = null!;
    private GameFlowStatusProvider _gameFlowStatusProvider = null!;
    private GameStatusProvider _gameStatusProvider = null!;
    private ButtonsFacade _buttonsFacade = null!;
    private SaeFacade _saeFacade = null!;
    private SnippetController _snippetController = null!;
    private GameCycleController _gameCycleController = null!;

    #endregion

    #region Setup

    [SetUp]
    public void SetUp()
    {
        _utpCommandService = new UtpCommandService(Utp);
        _statusDatabaseFacade = new StatusDatabaseFacade(_utpCommandService);
        _musicStatusProvider = new MusicStatusProvider(_statusDatabaseFacade);
        _gameFlowStatusProvider = new GameFlowStatusProvider(_statusDatabaseFacade);
        _gameStatusProvider = new GameStatusProvider(_statusDatabaseFacade);
        _buttonsFacade = new ButtonsFacade(_utpCommandService);
        _saeFacade = new SaeFacade(_utpCommandService);
        _snippetController = new SnippetController(_saeFacade);
        _gameCycleController = new GameCycleController(_gameFlowStatusProvider, _buttonsFacade);
    }

    #endregion

    #region Tests

    /// <summary>
    /// Seeds a Free Games snippet, plays through the entire bonus, then asserts that
    /// MusicState returns to 0 (base game music) once the game is idle again.
    /// Each .xml file in the configured SnippetsDirectory becomes a separate test case.
    /// </summary>
    [TestCaseSource(nameof(GetSnippetTestCases))]
    public async Task MusicStateIsBaseGameAfterFreeGamesComplete(string snippetFile)
    {
        Console.WriteLine($"Processing: {Path.GetFileName(snippetFile)}");

        // Preflight: verify this game exposes MusicStatus in its StatusDatabase.
        // Skip immediately rather than running the entire bonus on an unsupported game.
        try
        {
            await _musicStatusProvider.GetMusicStateAsync();
        }
        catch (Exception ex) when (ex is not IgnoreException)
        {
            Assert.Ignore(
                $"This game does not expose MusicStatus in its StatusDatabase — test skipped. " +
                $"Details: {ex.Message}");
            return;
        }

        Log($"Loading snippet: {snippetFile}");
        await _snippetController.UploadActivateAndStartSnippetAsync(
            snippetFile, cancellationToken: CancellationToken);

        Log("Adding credits and starting base spin...");
        Egm.AddCreditsAndBypassStartingChooser();
        await Task.Delay(1000, CancellationToken);
        await _gameCycleController.StartGameAsync(CancellationToken);

        // Wait for the Free Games bonus to appear (triggered by the snippet outcome).
        Log("Waiting for Free Games bonus to appear...");
        var bonusTriggered = await WaitForConditionAsync(
            () => _gameFlowStatusProvider.IsInBonusGameAsync(),
            timeoutMs: BonusTriggerTimeoutMs);

        if (!bonusTriggered)
        {
            Assert.Fail(
                $"Free Games bonus did not trigger within {BonusTriggerTimeoutMs / 1000}s. " +
                $"Snippet: {Path.GetFileName(snippetFile)}. Check that it produces a Free Games outcome.");
            return;
        }

        Log("Free Games bonus detected. Starting bonus...");
        await _gameCycleController.StartGameAsync(CancellationToken);

        // Wait for the entire bonus to complete and the game to return to base.
        Log("Waiting for Free Games bonus to complete...");
        var bonusCompleted = await WaitForConditionAsync(
            () => InvertAsync(_gameFlowStatusProvider.IsInBonusGameAsync()),
            timeoutMs: BonusCompleteTimeoutMs);

        if (!bonusCompleted)
        {
            Assert.Fail(
                $"Free Games bonus did not complete within {BonusCompleteTimeoutMs / 1000}s. " +
                $"Snippet: {Path.GetFileName(snippetFile)}.");
            return;
        }

        // Wait until the game cycle is fully idle.
        await WaitForConditionAsync(
            () => InvertAsync(_gameStatusProvider.IsGameCycleActiveAsync()),
            timeoutMs: 30_000);

        // Allow the audio subsystem time to settle.
        Log($"Bonus complete. Waiting {PostBonusSettleMs}ms for audio state to settle...");
        await Task.Delay(PostBonusSettleMs, CancellationToken);

        // Assert music has returned to base game state.
        int musicState;
        try
        {
            musicState = await _musicStatusProvider.GetMusicStateAsync();
        }
        catch (Exception ex) when (ex is not IgnoreException)
        {
            Assert.Fail(
                $"Failed to read MusicState after Free Games completed. " +
                $"Snippet: {Path.GetFileName(snippetFile)}. Details: {ex.Message}");
            return;
        }

        Log($"MusicState after Free Games: {musicState} (expected: {BaseGameMusicState})");

        Assert.That(
            musicState,
            Is.EqualTo(BaseGameMusicState),
            $"MusicState should be {BaseGameMusicState} (base game) after Free Games completed, " +
            $"but was {musicState}. Bonus music may still be playing. " +
            $"Snippet: {Path.GetFileName(snippetFile)}");

        Console.WriteLine($"\u2713 {Path.GetFileNameWithoutExtension(snippetFile)} \u2014 MusicState correct ({musicState})");
    }

    #endregion

    #region Test Case Source

    /// <summary>
    /// Provides a test case for every .xml file found in the configured SnippetsDirectory.
    /// Each file appears as a separate entry in the Test Explorer.
    /// </summary>
    private static IEnumerable<TestCaseData> GetSnippetTestCases()
    {
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        var settings = configuration.GetSection("BonusMusicSettings").Get<BonusMusicSettings>()
            ?? throw new InvalidOperationException(
                "BonusMusicSettings configuration is missing from appsettings.json. " +
                "Add a \"BonusMusicSettings\": { \"SnippetsDirectory\": \"C:\\\\path\\\\to\\\\snippets\" } section.");

        if (!Directory.Exists(settings.SnippetsDirectory))
            throw new DirectoryNotFoundException(
                $"BonusMusicSettings:SnippetsDirectory not found: {settings.SnippetsDirectory}");

        return Directory.GetFiles(settings.SnippetsDirectory, "*.xml")
            .Select(f => new TestCaseData(f).SetName(Path.GetFileNameWithoutExtension(f)));
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Polls a condition until it returns true or the timeout elapses.
    /// </summary>
    private async Task<bool> WaitForConditionAsync(
        Func<Task<bool>> condition,
        int timeoutMs)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            if (await condition())
                return true;
            await Task.Delay(PollingDelayMs, CancellationToken);
        }
        return false;
    }

    /// <summary>
    /// Inverts the result of an async boolean task (for use with WaitForConditionAsync).
    /// </summary>
    private static async Task<bool> InvertAsync(Task<bool> task) => !await task;

    private static void Log(string message) =>
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

    #endregion
}
