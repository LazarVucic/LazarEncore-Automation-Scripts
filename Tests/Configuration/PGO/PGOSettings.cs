namespace Tests.Configuration.PGO;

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

    /// <summary>
    /// Optional page indexes that should be treated as payline pages.
    /// </summary>
    public int[]? PaylinePageNumbers { get; init; }

    /// <summary>
    /// Optional base filename used for game rules screenshots.
    /// </summary>
    public string? ScreenshotBaseName { get; init; }

    /// <summary>
    /// A dictionary mapping paytable identifiers (AVV) to their descriptors (e.g., "5R5L").
    /// Used to include the descriptor in screenshot filenames and to validate that all configured
    /// paytables are currently enabled in the game.
    /// </summary>
    public Dictionary<string, string> PaytableDescriptors { get; init; } = [];
}
