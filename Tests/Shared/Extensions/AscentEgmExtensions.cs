namespace Tests.Shared.Extensions;

using System.Net;
using System.Net.Sockets;
using EgmClientsLite.Ascent;

/// <summary>
/// Extension methods for <see cref="AscentEgm"/> to provide additional helper functionality.
/// </summary>
public static class AscentEgmExtensions
{
    /// <summary>
    /// Adds credits to the EGM and bypasses the chooser menu if it appears.
    /// When an EGM has credits added from 0, some choosers will automatically
    /// enter the chooser menu. This method handles that scenario by ensuring
    /// the current game remains active.
    /// </summary>
    /// <param name="egm">The EGM instance.</param>
    /// <param name="creditAmount">
    /// The amount of credits to add. If null, uses the default behavior of CheckCredits().
    /// </param>
    public static void AddCreditsAndBypassStartingChooser(
        this AscentEgm egm, 
        int? creditAmount = null)
    {
        // Standalone/Unity-only builds do not expose the backoffice XML-RPC service.
        // In that case we skip credit management and chooser bypass gracefully.
        long startingCredits;
        int currentIndex;
        int currentDenom;

        try
        {
            startingCredits = egm.Api.Proxy.GetCurrentCredits();
            currentIndex    = egm.Api.Proxy.GetCurrentGameIndex();
            currentDenom    = egm.Api.Proxy.GetPlayerDenom();
        }
        catch (WebException ex) when (IsConnectionRefused(ex))
        {
            // Backoffice not available (standalone build) — skip credit/chooser logic.
            TestContext.Progress.WriteLine(
                "[AddCreditsAndBypassStartingChooser] Backoffice XML-RPC unavailable " +
                $"({ex.InnerException?.Message ?? ex.Message}). Skipping credit check.");
            return;
        }

        // Add credits using specified amount or default behavior
        if (creditAmount.HasValue)
        {
            egm.CheckCredits(creditAmount.Value);
        }
        else
        {
            egm.CheckCredits();
        }

        // If the chooser menu is active, switch to current game to exit it
        egm.Api.Proxy.SwitchGame(currentIndex, currentDenom);

        // Ensure credits were added successfully
        Assert.That(
            egm.Api.Proxy.GetCurrentCredits(),
            Is.GreaterThanOrEqualTo(startingCredits));
    }

    /// <summary>
    /// Returns true when the <see cref="WebException"/> wraps a socket-level connection refusal,
    /// which happens when the target process is not listening on the expected port.
    /// </summary>
    private static bool IsConnectionRefused(WebException ex) =>
        ex.InnerException is HttpRequestException { InnerException: SocketException se }
        && se.SocketErrorCode == SocketError.ConnectionRefused;
}
