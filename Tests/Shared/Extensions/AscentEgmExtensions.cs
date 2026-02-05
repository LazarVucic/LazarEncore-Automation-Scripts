namespace Tests.Shared.Extensions;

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
        var startingCredits = egm.Api.Proxy.GetCurrentCredits();
        var currentIndex = egm.Api.Proxy.GetCurrentGameIndex();
        var currentDenom = egm.Api.Proxy.GetPlayerDenom();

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
}
