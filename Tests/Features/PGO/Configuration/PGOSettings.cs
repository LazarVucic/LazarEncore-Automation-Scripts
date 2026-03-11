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

    /// <summary>
    /// The game rules page numbers that contain payline subpages (e.g., [5, 15] for bonus and base game paylines).
    /// Each page will have its subpages captured with A, B, C, etc. naming.
    /// Set to null or empty array to skip payline capture entirely.
    /// </summary>
    public int[]? PaylinePageNumbers { get; init; }

    /// <summary>
    /// The base name for game rules screenshots. The script will append Screen01, Screen02, etc.
    /// Example: "GameRules_SLOT_GOTGOLYMPUS25LCURV_16X10_5R25L_30625A"
    /// If not provided or empty, defaults to "GameRules_Page".
    /// </summary>
    public string? ScreenshotBaseName { get; init; }
}
