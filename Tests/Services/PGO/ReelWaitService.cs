namespace Tests.Services.PGO;

using Facades;
using System.Threading.Tasks;
using Utilities;

/// <summary>
/// Polls the MPT module until all reels are stationary, indicating they are visible and not spinning.
/// </summary>
/// <param name="mptFacade">Facade for verifying reel picture state via MPT module.</param>
public class ReelWaitService(MptFacade mptFacade)
{
    #region Constants

    private const int ReelPollingDelayMs = 100;
    private const int ReelStationaryTimeoutMs = 30_000;

    #endregion

    #region Public Methods

    /// <summary>
    /// Polls the MPT module until at least one reel state bool in the response is false,
    /// indicating the reels are visible and stationary (not spinning).
    /// The response may contain multiple state results separated by '|', e.g.:
    /// "GameTemplate/BaseGame:True|GameTemplate/LockNRespin:False:ReelSlot=..."
    /// </summary>
    /// <param name="timeoutMs">Maximum time in milliseconds to wait for reels to become stationary. Defaults to 30000ms.</param>
    /// <exception cref="TimeoutException">Thrown if reels do not become stationary within the timeout.</exception>
    public async Task WaitForReelsStationaryAsync(int timeoutMs = ReelStationaryTimeoutMs)
    {
        using var cts = new CancellationTokenSource(timeoutMs);
        var lastResponse = string.Empty;

        try
        {
            lastResponse = await mptFacade.VerifyReelPictureAsync();
            var bools = MptResponseParser.ParseReelStateBools(lastResponse);
            while (bools.Count == 0 || bools.All(b => b))
            {
                await Task.Delay(ReelPollingDelayMs, cts.Token);
                lastResponse = await mptFacade.VerifyReelPictureAsync();
                bools = MptResponseParser.ParseReelStateBools(lastResponse);
            }
        }
        catch (OperationCanceledException)
        {
            throw new TimeoutException(
                $"Bonus Reels could not be verified within {timeoutMs}ms. Unable to correctly time the screenshot. " +
                $"Last MPT response: \"{lastResponse}\"");
        }
    }

    #endregion
}
