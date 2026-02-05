namespace Tests.Features.ThemeRegCheck.Models;

/// <summary>
/// Aggregates all theme registry data parsed from .xthemereg files for validation and processing.
/// </summary>
public class ThemeRegData
{
    /// <summary>
    /// All G2S theme IDs found in the theme registration files (e.g., Game02000CRDUP01_RDZ).
    /// </summary>
    public required List<string> G2SThemeIds { get; init; }

    /// <summary>
    /// Suffixes extracted from G2S theme IDs (e.g., "RDZ", "RDW").
    /// </summary>
    public required List<string> G2SThemeIdSuffixes { get; init; }

    /// <summary>
    /// All SAP theme IDs found in the theme registration files (e.g., "RDU").
    /// </summary>
    public required List<string> SAPThemeIds { get; init; }

    /// <summary>
    /// All unique supported language codes aggregated from all theme registration files (e.g., "en-US", "es-ES").
    /// </summary>
    public required List<string> SupportedLanguages { get; init; }

    /// <summary>
    /// Paths to the resource directories for each theme, as specified in the .xthemereg files.
    /// </summary>
    public required List<string> LocalizationResourceDirectories { get; init; }
}
