namespace Tests.Facades;

using Interfaces;
using IGT.Utp.Framework;

/// <summary>
/// Base class for UTP module facades.
/// Provides common functionality and enforces UTP client dependency for all standard module facades.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="ModuleFacadeBase"/> class.
/// </remarks>
/// <param name="utpService">The UTP command service for communication with the game.</param>
/// <exception cref="ArgumentNullException">
/// Thrown when <paramref name="utpService"/> is null.
/// </exception>
public abstract class ModuleFacadeBase(IUtpCommandService utpService) : IModuleFacade
{
    #region Protected Properties

    /// <summary>
    /// Gets the UTP command service used for sending commands to the EGM.
    /// </summary>
    protected IUtpCommandService UtpService { get; } = utpService ??
        throw new ArgumentNullException(nameof(utpService));

    /// <summary>
    /// Gets the name of the UTP module this facade interacts with.
    /// </summary>
    protected abstract string ModuleName { get; }

    #endregion

    #region Protected Methods

    /// <summary>
    /// Sends a UTP command to the game asynchronously.
    /// </summary>
    /// <param name="commandName">The command to execute.</param>
    /// <param name="parameters">Optional command parameters.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    protected async Task SendCommandAsync(
        string commandName,
        Dictionary<string, object>? parameters = default,
        CancellationToken cancellationToken = default)
    {
        await UtpService.SendCommandAsync(
            ModuleName,
            commandName,
            parameters,
            cancellationToken);
    }

    /// <summary>
    /// Sends a UTP command to the game and returns the response, asynchronously.
    /// </summary>
    /// <param name="commandName">The command to execute.</param>
    /// <param name="parameters">Optional command parameters.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>The <see cref="AutomationCommand"/> response from the module.</returns>
    protected async Task<AutomationCommand> SendCommandGetResponseAsync(
        string commandName,
        Dictionary<string, object>? parameters = default,
        CancellationToken cancellationToken = default)
    {
        return await UtpService.SendCommandGetResponseAsync(
            ModuleName,
            commandName,
            parameters,
            cancellationToken);
    }

    #endregion
}
