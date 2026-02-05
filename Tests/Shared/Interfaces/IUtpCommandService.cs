namespace Tests.Shared.Interfaces;

using IGT.Utp.Framework;

/// <summary>
/// Provides methods for sending UTP commands to a specified module.
/// </summary>
public interface IUtpCommandService
{
    /// <summary>
    /// Sends a command to the specified UTP module.
    /// </summary>
    /// <param name="module">The target UTP module name.</param>
    /// <param name="command">The command to send.</param>
    /// <param name="parameters">Optional parameters for the command.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task SendCommandAsync(
        string module, 
        string command, 
        Dictionary<string, object>? parameters = default,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a command to the specified UTP module and returns the response.
    /// </summary>
    /// <param name="module">The target UTP module name.</param>
    /// <param name="command">The command to send.</param>
    /// <param name="parameters">Optional parameters for the command.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>
    /// A task that returns the <see cref="AutomationCommand"/> response from the module.
    /// </returns>
    Task<AutomationCommand> SendCommandGetResponseAsync(
        string module, 
        string command, 
        Dictionary<string, object>? parameters = default,
        CancellationToken cancellationToken = default);
}