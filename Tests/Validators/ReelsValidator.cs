namespace Tests.Validators;

using Facades;
using System.Text.Json.Nodes;

/// <summary>
/// Validates reel stop positions by comparing expected and actual values from the Status Database.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying Status Database properties.</param>
public class ReelsValidator(StatusDatabaseFacade statusDatabaseFacade)
{
    #region Constants

    // Status property path prefix for MPT node status:
    private const string MptStatusPath = ".MptStatus.MptNodesStatus.MptNodeStatus(";

    // Suffix for stop positions:
    private const string StopPositionsSuffix = ".StopPositions";

    // JSON property names:
    private const string StopPositionsProperty = "StopPositions";
    private const string StopsProperty = "Stops";

    #endregion

    #region Public Methods

    /// <summary>
    /// Compares the expected reel stop positions with the actual reel stops found in the Status Database.
    /// </summary>
    /// <param name="expectedReels">The expected reel stop positions to match.</param>
    /// <returns>True if a matching set of reel stops is found; otherwise, false.</returns>
    /// <exception cref="ArgumentException">Thrown if expectedReels is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when no reel stop paths are found.</exception>
    public async Task<bool> ValidateReelsAsync(List<int> expectedReels)
    {
        if (expectedReels == null || expectedReels.Count == 0)
            throw new ArgumentException("Expected reels cannot be null or empty.", nameof(expectedReels));

        var reelsToCompare = await FindReelstopPathsAsync();
        return await DoReelsMatchAsync(reelsToCompare, expectedReels);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Finds all reel stop paths in the Status Database by searching for paths containing reel stop position data.
    /// </summary>
    /// <returns>A list of paths that contain reel stop position data.</returns>
    /// <exception cref="InvalidOperationException">Thrown when no reel stop paths are found.</exception>
    private async Task<List<string>> FindReelstopPathsAsync()
    {
        var statusItems = await statusDatabaseFacade.GetAvailableStatusItemsAsync();
        var reelsToCompare = (statusItems as JsonArray ?? [])
            .Select(node => node?.ToString())
            .Where(path => path != null
                && path.Contains(MptStatusPath)
                && path.EndsWith(StopPositionsSuffix))
            .Cast<string>()
            .ToList();

        if (reelsToCompare.Count == 0)
            throw new InvalidOperationException("No reel stop paths found in the available status items.");

        return reelsToCompare;
    }

    /// <summary>
    /// Checks if any of the provided reel stop paths match the expected reel positions.
    /// </summary>
    /// <param name="reelsToCompare">The list of reel stop paths to check.</param>
    /// <param name="expectedReels">The expected reel stop positions.</param>
    /// <returns>True if a match is found; otherwise, false.</returns>
    private async Task<bool> DoReelsMatchAsync(List<string> reelsToCompare, List<int> expectedReels)
    {
        foreach (var path in reelsToCompare)
        {
            var jsonNode = await statusDatabaseFacade.GetStatusItemPropertyValueAsync(path);
            var currentReels = jsonNode[StopPositionsProperty];

            if (currentReels == null)
                continue;

            if(currentReels[StopsProperty]  is JsonArray stopsArray)
            {
                var reelStops = stopsArray.Select(n => n!.GetValue<int>()).ToList();
                if(reelStops.SequenceEqual(expectedReels))
                {
                    return true;
                }
            }
        }
        return false;
    }

    #endregion
}