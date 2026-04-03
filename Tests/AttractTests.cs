namespace Tests;

using BugSweeper.Tests;
using Facades;
using Services;

/// <summary>
///     Contains tests for attract mode functionality using the AttractFacade.
/// </summary>
[TestFixture]
[Category("Attract")]
public class AttractTests : EgmTestBase
{
    #region Fields

    /// <summary>
    ///     The facade used to interact with attract mode operations via UTP.
    /// </summary>
    private AttractFacade attractFacade = null!;

    #endregion

    #region Constants

    private const int AttractStatePollIntervalMs = 100;

    private const int AttractStateTimeoutMs = 5000;

    #endregion

    #region Methods

    /// <summary>
    ///     Initializes the attract facade before each test execution.
    /// </summary>
    [SetUp]
    public void SetUp()
    {
        var utpService = new UtpCommandService(Utp);
        attractFacade = new AttractFacade(utpService);
    }

    /// <summary>
    ///     Tests that starting attract mode succeeds and activates the attract mode.
    /// </summary>
    /// <remarks>
    ///     This test verifies that:
    ///     <list type="bullet">
    ///         <item>The StartAttract command returns a successful response</item>
    ///         <item>The attract mode is actually active after the start command</item>
    ///     </list>
    /// </remarks>
    [Test]
    public async Task StartAttract_ShouldSucceed()
    {
        // Start the attract mode
        var response = await attractFacade.StartAttractAsync(CancellationToken);

        // Verify the attract started successfully
        Assert.That(response, Is.True, "StartAttract command should succeed");

        // wait until attract is confirmed active
        var stateReached = await WaitForAttractState(true);
        Assert.That(stateReached, Is.True, "Attract mode did not reach active state within timeout");

        await TestContext.Out.WriteLineAsync("Attract sequence started successfully.");
    }

    /// <summary>
    ///     Tests that stopping attract mode succeeds and deactivates the attract mode.
    /// </summary>
    /// <remarks>
    ///     This test verifies that:
    ///     <list type="bullet">
    ///         <item>The StopAttract command returns a successful response</item>
    ///         <item>The attract mode is actually inactive after the stop command</item>
    ///     </list>
    /// </remarks>
    [Test]
    public async Task StopAttract_ShouldSucceed()
    {
        // First, ensure attract mode is running
        await attractFacade.StartAttractAsync(CancellationToken);

        // Wait until attract is confirmed active
        var stateReached = await WaitForAttractState(true);
        Assert.That(stateReached, Is.True, "Attract mode did not reach active state within timeout");

        // Now stop the attract mode
        var response = await attractFacade.StopAttractAsync(CancellationToken);

        // Verify the attract stopped successfully
        Assert.That(response, Is.True, "StopAttract command should succeed");

        // wait until attract is confirmed inactive
        stateReached = await WaitForAttractState(false);
        Assert.That(stateReached, Is.True, "Attract mode did not reach inactive state within timeout");

        await TestContext.Out.WriteLineAsync("Attract sequence stopped successfully.");
    }

    /// <summary>
    ///     Tests that the IsAttractActive query correctly reports attract mode status.
    /// </summary>
    /// <remarks>
    ///     This integration test verifies the full lifecycle:
    ///     <list type="bullet">
    ///         <item>Starting attract mode makes IsAttractActive return true</item>
    ///         <item>Stopping attract mode makes IsAttractActive return false</item>
    ///     </list>
    ///     The test fails early if starting or stopping attract mode fails.
    /// </remarks>
    [Test]
    public async Task IsAttractActive_ShouldReturnTrueWhenActive_AndFalseWhenStopped()
    {
        // Start the attract mode
        var startResponse = await attractFacade.StartAttractAsync(CancellationToken);
        Assert.That(startResponse, Is.True, 
            "Failed to start attract mode for testing IsAttractActive.");
        await TestContext.Out.WriteLineAsync("Attract sequence started successfully.");

        // Wait until attract is confirmed active
        var stateReached = await WaitForAttractState(true);
        Assert.That(stateReached, Is.True, "IsAttractActive did not return true within timeout");

        // Stop the attract mode
        var stopResponse = await attractFacade.StopAttractAsync(CancellationToken);
        Assert.That(stopResponse, Is.True,
            "Failed to stop attract mode for testing IsAttractActive.");
        await TestContext.Out.WriteLineAsync("Attract sequence stopped successfully.");

        // Wait until attract is confirmed inactive
        stateReached = await WaitForAttractState(false);
        Assert.That(stateReached, Is.True, "IsAttractActive did not return false within timeout");
    }

    /// <summary>
    ///     Tests that calling StartAttract when attract mode is already active
    ///     returns false indicating no state change occurred.
    /// </summary>
    /// <remarks>
    ///     This edge case test verifies that:
    ///     <list type="bullet">
    ///         <item>Starting attract mode when already active returns false</item>
    ///         <item>The attract mode remains active after the redundant start command</item>
    ///         <item>The system correctly recognizes the idempotent operation</item>
    ///     </list>
    /// </remarks>
    [Test]
    public async Task StartAttract_WhenAlreadyActive_ShouldReturnFalse()
    {
        // Start the attract mode for the first time
        var firstResponse = await attractFacade.StartAttractAsync(CancellationToken);
        Assert.That(firstResponse, Is.True, "First StartAttract should succeed");

        // Wait until attract is confirmed active
        var stateReached = await WaitForAttractState(true);
        Assert.That(stateReached, Is.True, "Failed to ensure attract mode is active before test.");

        // Verify attract is active
        var isActive = await attractFacade.IsAttractActiveAsync(CancellationToken);
        Assert.That(isActive, Is.True, "Attract should be active after first start");

        await TestContext.Out.WriteLineAsync("Attract mode started - attempting to start again while active.");

        // Attempt to start attract mode again while it's already active
        var secondResponse = await attractFacade.StartAttractAsync(CancellationToken);
        
        // Should return false since attract is already active
        Assert.That(secondResponse, Is.False, 
            "StartAttract should return false when attract is already active");

        // Verify attract is still active
        isActive = await attractFacade.IsAttractActiveAsync(CancellationToken);
        Assert.That(isActive, Is.True, 
            "Attract should remain active after redundant start command");

        await TestContext.Out.WriteLineAsync(
            "Redundant StartAttract correctly returned false - attract mode remains active.");
    }

    /// <summary>
    ///     Tests that calling StopAttract when attract mode is already inactive
    ///     returns false indicating no state change occurred.
    /// </summary>
    /// <remarks>
    ///     This edge case test verifies that:
    ///     <list type="bullet">
    ///         <item>Stopping attract mode when already inactive returns false</item>
    ///         <item>The attract mode remains inactive after the redundant stop command</item>
    ///         <item>The system correctly recognizes the idempotent operation</item>
    ///     </list>
    /// </remarks>
    [Test]
    public async Task StopAttract_WhenAlreadyInactive_ShouldReturnFalse()
    {
        // Ensure attract mode is stopped initially
        await attractFacade.StopAttractAsync(CancellationToken);

        // Wait until attract is confirmed inactive
        var stateReached = await WaitForAttractState(false);
        Assert.That(stateReached, Is.True, "Failed to ensure attract mode is inactive before test.");

        // Verify attract is inactive
        var isActive = await attractFacade.IsAttractActiveAsync(CancellationToken);
        Assert.That(isActive, Is.False, "Attract should be inactive initially");

        await TestContext.Out.WriteLineAsync("Attract mode stopped - attempting to stop again while inactive.");

        // Attempt to stop attract mode again while it's already inactive
        var secondResponse = await attractFacade.StopAttractAsync(CancellationToken);
        
        // Should return false since attract is already inactive
        Assert.That(secondResponse, Is.False, 
            "StopAttract should return false when attract is already inactive");

        // Verify attract remains inactive
        isActive = await attractFacade.IsAttractActiveAsync(CancellationToken);
        Assert.That(isActive, Is.False, 
            "Attract should remain inactive after redundant stop command");

        await TestContext.Out.WriteLineAsync(
            "Redundant StopAttract correctly returned false - attract mode remains inactive.");
    }

    /// <summary>
    ///     Cleans up after each test execution by ensuring attract mode is stopped.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         This method runs automatically after each test to ensure a consistent
    ///         state. It checks if attract mode is active and stops it if necessary,
    ///         preventing side effects that could impact subsequent tests.
    ///     </para>
    /// </remarks>
    /// <returns>
    ///     A task that represents the asynchronous teardown operation.
    /// </returns>
    [TearDown]
    public async Task TearDown()
    {
        // Ensure attract mode is stopped after each test
        try
        {
            await attractFacade.StopAttractAsync(CancellationToken);
        }
        catch(Exception ex)
        {
            await TestContext.Out.WriteLineAsync($"TearDown warning: {ex.Message}");
        }
    }

    /// <summary>
    ///     Waits for the attract mode to reach the expected state within a specified timeout period.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         This helper method polls the attract mode status at regular intervals (100ms)
    ///         until either the expected state is reached or the timeout expires. This is
    ///         useful for scenarios where attract mode transitions may not be instantaneous
    ///         and tests need to wait for the state change to complete.
    ///     </para>
    /// </remarks>
    /// <param name="expectedState">
    ///     The expected attract mode state to wait for. 
    ///     <c>true</c> to wait for active state, <c>false</c> to wait for inactive state.
    /// </param>
    /// <param name="timeoutMs">
    ///     The maximum time to wait in milliseconds before timing out. Default is 5000ms (5 seconds).
    /// </param>
    /// <returns>
    ///     <para>
    ///         <c>true</c> if the attract mode reached the expected state within the timeout period.
    ///     </para>
    ///     <para>
    ///         <c>false</c> if the timeout expired before the expected state was reached.
    ///     </para>
    /// </returns>
    private async Task<bool> WaitForAttractState(
        bool expectedState,
        int timeoutMs = AttractStateTimeoutMs)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(CancellationToken);
        cts.CancelAfter(timeoutMs);

        try
        {
            while(!cts.Token.IsCancellationRequested)
            {
                var isActive = await attractFacade.IsAttractActiveAsync(cts.Token);
                if (isActive == expectedState) return true;
                await Task.Delay(AttractStatePollIntervalMs, cts.Token);
            }
        }
        catch(OperationCanceledException)
        {
            // Timeout or external cancellation occurred
        }
        return false;
    }

    #endregion
}
