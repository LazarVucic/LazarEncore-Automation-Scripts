namespace Tests.Features.PGO.Configuration;

/// <summary>
/// Configuration settings for PGO (screenshot capture and snippet) operations.
/// </summary>
public record PGOSettings
{
    /// <summary>
    /// The relative file path to the PGO EGM configuration YAML file.
    /// </summary>
    public required string EgmConfigurationFilePath { get; init; }

    /// <summary>
    /// The list of enabled language codes (e.g., ["en-US", "es-ES"]).
    /// </summary>
    public required string[] EnabledLanguages { get; init; }

    /// <summary>
    /// The game type identifier (e.g., "Slots", "Keno").
    /// </summary>
    public required string GameType { get; init; }

    /// <summary>
    /// The absolute directory path where screenshots will be saved.
    /// </summary>
    public required string ScreenshotsDirectory { get; init; }

    /// <summary>
    /// The absolute directory path where snippet XML files are located.
    /// </summary>
    public required string SnippetDirectory { get; init; }
}
