namespace Tests.Utilities;

/// <summary>
/// Provides parsing utilities for MPT module responses.
/// </summary>
public static class MptResponseParser
{
    /// <summary>
    /// Parses all boolean state values from a pipe-separated MPT reel picture response string.
    /// Each state is expected in the format: StateName:True or StateName:False, separated by '|'.
    /// </summary>
    /// <param name="response">The raw response string from the MPT VerifyReelPicture command.</param>
    /// <returns>List of boolean values in the order they appear in the response.</returns>
    /// <example>
    /// Input: "GameTemplate/BaseGame:True|GameTemplate/LockNRespin:False:ReelSlot=..."
    /// Output: [true, false]
    /// </example>
    public static List<bool> ParseReelStateBools(string response)
    {
        var result = new List<bool>();
        if (string.IsNullOrEmpty(response)) return result;
        
        var parts = response.Split('|');
        foreach (var part in parts)
        {
            var firstColon = part.IndexOf(':');
            if (firstColon < 0) continue;
            
            var afterColon = part[(firstColon + 1)..];
            var endIdx = afterColon.IndexOfAny(['|', ':']);
            var boolStr = endIdx >= 0 ? afterColon[..endIdx] : afterColon;
            
            if (bool.TryParse(boolStr, out var value))
                result.Add(value);
        }
        
        return result;
    }
}
