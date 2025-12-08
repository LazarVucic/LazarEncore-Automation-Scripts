namespace Tests.Utilities.UtpCommonStudio;

using BugSweeper.UtpClient;
using IGT.Utp.Framework;

/// <summary>
///     Provides helper methods for sending UTP commands to the game and receiving responses.
///     This is a low-level utility that simplifies communication with the game via UTP.
/// </summary>
public static class UtpCommandHelper
{
    #region Methods

    /// <summary>
    ///     Sends a UTP automation command and asynchronously waits for the response.
    ///     <para>For Beginners:</para>
    ///     <para>
    ///         This is the core method for sending commands to the game through UTP. It handles
    ///         all the low-level details of creating the command object, adding parameters, and
    ///         ensuring you get a valid response back. This method is essential when you need to
    ///         send custom commands or build more complex interactions.
    ///     </para>
    ///     <para>
    ///         The method constructs an AutomationCommand with the specified module and command
    ///         name, optionally adds parameters from the provided dictionary, sends it via UTP,
    ///         and returns the response. If the response is null, it throws an exception to
    ///         ensure your tests fail fast with a clear error message.
    ///     </para>
    ///     <para>Example Usage:</para>
    ///     <code>
    ///     [Test]
    ///     public async Task SendSimpleCommand()
    ///     {
    ///         // Send a command without parameters
    ///         var response = await UtpCommandHelper.SendCommandGetResponseAsync(
    ///             Utp,
    ///             "Attract",
    ///             "IsAttractActive",
    ///             cancellationToken: CancellationToken);
    ///         
    ///         // Process the response
    ///         var isActive = response.GetBooleanResult();
    ///         Console.WriteLine($"Attract mode is: {(isActive ? "active" : "inactive")}");
    ///     }
    ///     
    ///     [Test]
    ///     public async Task SendCommandWithParameters()
    ///     {
    ///         // Send a command with parameters
    ///         var parameters = new Dictionary&lt;string, object&gt;
    ///         {
    ///             { "delayMs", 1000 },
    ///             { "repeatCount", 5 },
    ///             { "enabled", true }
    ///         };
    ///         
    ///         var response = await UtpCommandHelper.SendCommandGetResponseAsync(
    ///             Utp,
    ///             "CustomModule",
    ///             "ExecuteWithDelay",
    ///             CancellationToken,
    ///             parameters);
    ///         
    ///         // Parse the response
    ///         var result = response.Parameters[0].Value;
    ///         Console.WriteLine($"Command returned: {result}");
    ///     }
    ///     </code>
    /// </summary>
    /// <param name="utp">
    ///     The resilient UTP client used to send the command. This is typically accessed
    ///     via the Utp property in test classes that inherit from EgmTestBase.
    /// </param>
    /// <param name="moduleName">
    ///     The name of the UTP module to which the command is directed (e.g., "Attract", "Game").
    ///     Module names are case-sensitive and must match exactly what's registered in UTP.
    /// </param>
    /// <param name="commandName">
    ///     The name of the command to execute within the specified module (e.g., "StartAttract").
    ///     Command names are case-sensitive and must match exactly what's registered in the module.
    /// </param>
    /// <param name="parameters">
    ///     Optional dictionary of parameters to include with the command. The key is the parameter
    ///     name (string) and the value is the parameter value (can be any object type - strings,
    ///     numbers, booleans, etc.). Pass null or omit this parameter if the command doesn't
    ///     require any parameters.
    /// </param>
    /// <param name="cancellationToken">
    ///     Cancellation token to cancel the asynchronous operation if needed. This is
    ///     useful for test cleanup scenarios or implementing timeouts. You can typically pass
    ///     the CancellationToken property from your test class.
    /// </param>
    /// <returns>
    ///     A task that represents the asynchronous operation. The task result contains the
    ///     AutomationCommand response object, which includes any return values from the command.
    ///     Use extension methods like ParseBooleanParameter(), ParseIntParameter(), or
    ///     GetParameterValue() to extract data from the response.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="utp"/> is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="moduleName"/> or <paramref name="commandName"/> is null,
    ///     empty, or consists only of whitespace characters.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the UTP command returns a null response. This typically indicates
    ///     a communication problem with UTP or that the command/module doesn't exist.
    ///     The exception message includes the module and command name to help with debugging.
    /// </exception>
    public static async Task<AutomationCommand>
        SendCommandGetResponseAsync(
            ResilientUtpClient utp,
            string moduleName,
            string commandName,
            Dictionary<string, object>? parameters = default,
            CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(utp);
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);
        ArgumentException.ThrowIfNullOrWhiteSpace(commandName);

        var command = new AutomationCommand(
            moduleName, 
            commandName);

        if (parameters != null)
        {
            foreach (var (key, value) in parameters)
            {
                command.Parameters.Add(new AutomationParameter(key, value));
            }
        }

        var response = await utp.SendCommandGetResponse(
            command,
            cancellationToken);

        return response ?? throw new InvalidOperationException(
            $"UTP command '{moduleName}.{commandName}' returned null response");
    }

    #endregion
}
