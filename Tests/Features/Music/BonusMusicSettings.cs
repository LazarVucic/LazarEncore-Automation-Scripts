namespace Tests.Features.Music;

/// <summary>
/// Configuration settings for the bonus music test.
/// Loaded from the <c>BonusMusicSettings</c> section of appsettings.json.
/// </summary>
public record BonusMusicSettings
{
    /// <summary>
    /// Path to the folder containing Free Games gaff snippet XML files.
    /// All .xml files in this directory will be used as individual test cases.
    /// </summary>
    public required string SnippetsDirectory { get; init; }
}
