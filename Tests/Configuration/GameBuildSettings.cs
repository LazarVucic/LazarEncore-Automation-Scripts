namespace Tests.Configuration;

/// <summary>
/// Configuration settings for theme registration check operations.
/// </summary>
public record GameBuildSettings
{
    /// <summary>
    /// The relative file path to the game directory to be tested.
    /// </summary>
    public required string Directory { get; init; }
}