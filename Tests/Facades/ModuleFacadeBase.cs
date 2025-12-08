namespace Tests.Facades;

using BugSweeper.UtpClient;
using IGT.Utp.Framework;
using Utilities.UtpCommonStudio;

/// <summary>
///     Base class for UTP module facades.
///     <para>
///         Provides common functionality and enforces UTP client dependency
///         for all standard module facades.
///     </para>
/// </summary>
/// <remarks>
///     Initializes a new instance of the <see cref="ModuleFacadeBase"/> class.
/// </remarks>
/// <param name="utp">The UTP client for communication with game.</param>
/// <exception cref="ArgumentNullException">
///     Thrown when <paramref name="utp"/> is null.
/// </exception>
public abstract class ModuleFacadeBase(ResilientUtpClient utp) : IModuleFacade
{
    /// <summary>
    ///     Gets the UTP client used for sending commands to game.
    /// </summary>
    protected ResilientUtpClient Utp { get; } = utp ?? throw new ArgumentNullException(nameof(utp));

    /// <summary>
    ///     Executes a UTP command against the specified module and returns the response.
    ///     <para>
    ///         This is a shared helper method that encapsulates the common pattern for sending
    ///         commands to a UTP module and receiving the response. Derived facades can use
    ///         this method to eliminate code duplication and ensure consistent command execution.
    ///     </para>
    /// </summary>
    /// <param name="moduleName">
    ///     The name of the UTP module to send the command to.
    /// </param>
    /// <param name="commandName">
    ///     The specific command to execute within the module.
    /// </param>
    /// <param name="parameters">
    ///     Optional dictionary of parameters to include with the command. The key is the parameter
    ///     name (string) and the value is the parameter value (can be any object type - strings,
    ///     numbers, booleans, etc.). Pass null or omit this parameter if the command doesn't
    ///     require any parameters.
    /// </param>
    /// <param name="cancellationToken">
    ///     An optional cancellation token to cancel the asynchronous operation if needed.
    ///     Defaults to <see cref="CancellationToken.None"/> if not provided.
    /// </param>
    /// <returns>
    ///     A <see cref="Task{TResult}"/> that represents the asynchronous operation.
    ///     The task result contains the <see cref="AutomationCommand"/> response object
    ///     returned from the UTP module, which includes any parameters and data sent back
    ///     by the command.
    /// </returns>
    /// <exception cref="ArgumentException">
    ///     Thrown when <paramref name="moduleName"/> or <paramref name="commandName"/>
    ///     is null, empty, or consists only of whitespace characters.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when the UTP client is null (propagated from <see cref="UtpCommandHelper"/>).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    ///     Thrown when the UTP command returns a null response, typically indicating
    ///     a communication problem or that the command/module doesn't exist.
    /// </exception>
    protected async Task<AutomationCommand> SendCommandGetResponseAsync(
        string moduleName,
        string commandName,
        Dictionary<string, object>? parameters = default,  
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);
        ArgumentException.ThrowIfNullOrWhiteSpace(commandName);

        return await UtpCommandHelper.SendCommandGetResponseAsync(
            Utp,
            moduleName,
            commandName,
            parameters,
            cancellationToken);
    }
}
