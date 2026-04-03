namespace Tests.Services;

using BugSweeper.UtpClient;
using IGT.Utp.Framework;
using Interfaces;

/// <summary>
/// Provides functionality to send UTP commands to game
/// and retrieve responses through a resilient UTP client connection.
/// </summary>
/// <remarks>
/// This class acts as a wrapper around the ResilientUtpClient, providing a simplified
/// interface for sending automation commands with optional parameters.
/// </remarks>
public class UtpCommandService(ResilientUtpClient utpClient) : IUtpCommandService
{
    private readonly ResilientUtpClient utp = utpClient;

    /// <summary>
    /// Sends a UTP command to the specified module without waiting for a response.
    /// </summary>
    /// <param name="moduleName">The name of the UTP module to target.</param>
    /// <param name="commandName">The command to execute on the target module.</param>
    /// <param name="parameters">Optional parameters to pass with the command.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SendCommandAsync(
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

        await utp.SendCommand(
            command,
            cancellationToken);
    }

    /// <summary>
    /// Sends a UTP command to the specified module and returns the response.
    /// </summary>
    /// <param name="moduleName">The name of the UTP module to target.</param>
    /// <param name="commandName">The command to execute on the target module.</param>
    /// <param name="parameters">Optional parameters to pass with the command.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <returns>The automation command response from the UTP system containing result data and status.</returns>
    public async Task<AutomationCommand> SendCommandGetResponseAsync(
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
}