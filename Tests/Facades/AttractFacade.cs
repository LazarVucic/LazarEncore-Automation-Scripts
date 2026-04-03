namespace Tests.Facades;

using BugSweeper.UtpClient;
using global::Tests.Interfaces;
using IGT.Utp.Framework;
using Utilities.UtpCommonStudio;

/// <summary>
///     Provides utility methods for managing attract mode operations through UTP.
///     This class can be used across different test classes to interact with the
///     attract module.
/// </summary>
public class AttractFacade(IUtpCommandService utpService)
    : ModuleFacadeBase(utpService)
{
    #region Constants

    protected override string ModuleName => "Attract";

    private const string StartAttractCommand = "StartAttract";

    private const string StopAttractCommand = "StopAttract";

    private const string IsAttractActiveCommand = "IsAttractActive";

    #endregion

    #region Methods

    /// <summary>
    ///     Starts the attract mode for the active game via UTP.
    ///     <para>For Beginners:</para>
    ///     <para>
    ///         Call this method when you need to programmatically start attract mode
    ///         in your tests. It's asynchronous, so use 'await' when calling it. You
    ///         can optionally pass a cancellation token to cancel the operation if
    ///         needed. The method validates that a result is returned from the UTP
    ///         command and throws an exception if no valid result is found, ensuring
    ///         reliable operation in your tests.
    ///     </para>
    ///     <para>Example Usage:</para>
    ///     <code>
    ///     [Test]
    ///     public async Task TestStartAttractMode()
    ///     {
    ///         // Initialize the AttractFacade
    ///         var attractFacade = new AttractFacade(Utp);
    /// 
    ///         // Start attract mode
    ///         var response = await attractFacade.StartAttractAsync(CancellationToken);
    ///         
    ///         // Verify the attract started successfully
    ///         Assert.That(response, Is.True, "Attract mode should start successfully");
    ///         Console.WriteLine("Attract mode started successfully");
    ///     }
    ///     </code>
    /// </summary>
    /// <param name="cancellationToken">
    ///     The cancellation token to cancel the operation if needed.
    /// </param>
    /// <returns>
    ///     A task that resolves to true if the command succeeded; otherwise, false.
    ///     The boolean value is extracted from the UTP response's 'Result' parameter.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when the module name or command name is null, empty, or consists only
    ///     of whitespace characters (propagated from <see cref="SendCommandGetResponseAsync"/>).
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when the UTP client is null (propagated from <see cref="UtpCommandHelper"/>).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the UTP command response does not contain a valid 'Result' parameter,
    ///     when the result cannot be parsed as a boolean value, or when the UTP command
    ///     returns a null response (propagated from <see cref="SendCommandGetResponseAsync"/>).
    /// </exception>
    public Task<bool> StartAttractAsync(CancellationToken cancellationToken = default)
        => SendCommandGetResultAsync(
            StartAttractCommand,
            cancellationToken);

    /// <summary>
    ///     Stops the attract mode for the active game via UTP.
    ///     <para>For Beginners:</para>
    ///     <para>
    ///         Call this method when you need to programmatically stop attract mode in
    ///         your tests. This is useful for setting up specific test conditions or
    ///         transitioning between test states. It's asynchronous, so use 'await'
    ///         when calling it. The method validates that a result is returned from
    ///         the UTP command and throws an exception if no valid result is found,
    ///         ensuring reliable operation in your tests.
    ///     </para>
    ///     <para>Example Usage:</para>
    ///     <code>
    ///     [Test]
    ///     public async Task TestStopAttractMode()
    ///     {
    ///         // Initialize the AttractFacade
    ///         var attractFacade = new AttractFacade(Utp);
    /// 
    ///         // Stop attract mode
    ///         var response = await attractFacade.StopAttractAsync(CancellationToken);
    ///         
    ///         // Verify the attract stopped successfully
    ///         Assert.That(response, Is.True, "Attract mode should stop successfully");
    ///         Console.WriteLine("Attract mode stopped successfully");
    ///     }
    ///     </code>
    /// </summary>
    /// <param name="cancellationToken">
    ///     The cancellation token to cancel the operation if needed.
    /// </param>
    /// <returns>
    ///     A task that resolves to true if the command succeeded; otherwise, false.
    ///     The boolean value is extracted from the UTP response's 'Result' parameter.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when the module name or command name is null, empty, or consists only
    ///     of whitespace characters (propagated from <see cref="SendCommandGetResponseAsync"/>).
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when the UTP client is null (propagated from <see cref="UtpCommandHelper"/>).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the UTP command response does not contain a valid 'Result' parameter,
    ///     when the result cannot be parsed as a boolean value, or when the UTP command
    ///     returns a null response (propagated from <see cref="SendCommandGetResponseAsync"/>).
    /// </exception>
    public Task<bool> StopAttractAsync(CancellationToken cancellationToken = default)
        => SendCommandGetResultAsync(
            StopAttractCommand,
            cancellationToken);

    /// <summary>
    ///     Checks if the attract mode is currently active for the active game by
    ///     querying the UTP Attract module.
    ///     <para>For Beginners:</para>
    ///     <para>
    ///         Call this method when you need to check if attract mode is currently
    ///         active. This method returns a clean boolean value (true/false) by
    ///         parsing the UTP response, making it perfect for conditional logic in
    ///         tests where you need to verify the current state or make decisions
    ///         based on whether attract mode is running. It's asynchronous, so use
    ///         'await' when calling it. The method validates that a result is returned
    ///         from the UTP command and throws an exception if no valid result is found,
    ///         ensuring reliable operation in your tests.
    ///     </para>
    ///     <para>Example Usage:</para>
    ///     <code>
    ///     [Test]
    ///     public async Task TestCheckAttractModeStatus()
    ///     {
    ///         // Initialize the AttractFacade
    ///         var attractFacade = new AttractFacade(Utp);
    /// 
    ///         // Check if attract mode is active
    ///         var isActive = await attractFacade.IsAttractActiveAsync(CancellationToken);
    /// 
    ///         // Use the result in conditional logic
    ///         if (isActive)
    ///         {
    ///             Console.WriteLine("Attract mode is currently running");
    ///             // Optionally stop it for your test
    ///             await attractFacade.StopAttractAsync(CancellationToken);
    ///         }
    ///         else
    ///         {
    ///             Console.WriteLine("Attract mode is not active");
    ///         }
    ///     }
    ///     </code>
    /// </summary>
    /// <param name="cancellationToken">
    ///     The cancellation token to cancel the operation if needed.
    /// </param>
    /// <returns>
    ///     A task that resolves to:
    ///     <para>
    ///         <strong>true</strong> - Attract mode is currently active
    ///     </para>
    ///     <para>
    ///         <strong>false</strong> - Attract mode is not active or is currently stopped
    ///     </para>
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when the module name or command name is null, empty, or consists only
    ///     of whitespace characters (propagated from <see cref="SendCommandGetResponseAsync"/>).
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when the UTP client is null (propagated from <see cref="UtpCommandHelper"/>).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the UTP command response does not contain a valid 'Result' parameter,
    ///     when the result cannot be parsed as a boolean value, or when the UTP command
    ///     returns a null response (propagated from <see cref="SendCommandGetResponseAsync"/>).
    /// </exception>
    public Task<bool> IsAttractActiveAsync(CancellationToken cancellationToken = default)
        => SendCommandGetResultAsync(
            IsAttractActiveCommand,
            cancellationToken);

    /// <summary>
    ///     Executes a UTP command against the Attract module and returns the boolean result.
    ///     <para>
    ///         This is a shared helper method that encapsulates the common pattern for sending
    ///         commands to the Attract UTP module, validating the response, and extracting the
    ///         boolean result. All public facade methods delegate to this helper to eliminate
    ///         code duplication and ensure consistent error handling.
    ///     </para>
    /// </summary>
    /// <param name="commandName">
    ///     The specific command to execute within the Attract module.
    /// </param>
    /// <param name="cancellationToken">
    ///     An optional cancellation token to cancel the asynchronous operation if needed.
    ///     Defaults to <see cref="CancellationToken.None"/> if not provided.
    /// </param>
    /// <returns>
    ///     A <see cref="Task{TResult}"/> that represents the asynchronous operation.
    ///     The task result contains:
    ///     <para>
    ///         <strong>true</strong> - The command executed successfully and returned true
    ///     </para>
    ///     <para>
    ///         <strong>false</strong> - The command executed successfully but returned false
    ///     </para>
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when the command name is null, empty, or consists only of whitespace characters
    ///     (propagated from <see cref="SendCommandGetResponseAsync"/>).
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when the UTP client is null (propagated from <see cref="UtpCommandHelper"/>).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the UTP command response does not contain a valid 'Result' parameter,
    ///     when the result cannot be parsed as a boolean value, or when the UTP command
    ///     returns a null response. The exception message includes the module and command name
    ///     that failed for easier debugging.
    /// </exception>
    private async Task<bool> SendCommandGetResultAsync(
        string commandName,
        CancellationToken cancellationToken = default)
    {
        var response = await SendCommandGetResponseAsync(
            commandName,
            parameters: null,
            cancellationToken);

        if (response.HasResultParameter())
        {
            return response.GetBooleanResult();
        }

        throw new InvalidOperationException(
            $"The '{ModuleName}.{commandName}' command did not return a valid Result parameter.");
    }

    #endregion
}
