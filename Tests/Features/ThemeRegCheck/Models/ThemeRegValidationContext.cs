namespace Tests.Features.ThemeRegCheck.Models;

/// <summary>
/// Contains all data extracted from local theme registration files required for validation.
/// Includes theme IDs, SAP theme IDs, base theme IDs, root IDs, and sub-theme suffixes.
/// </summary>
public class ThemeRegValidationContext
{
    /// <summary>
    /// All G2S theme IDs parsed from local theme registration files (e.g., "Game02000CRDUP01_RDZ").
    /// </summary>
    public required List<string> ThemeIds { get; init; }

    /// <summary>
    /// Base theme IDs extracted from theme IDs (portion before underscore, e.g., "Game02000CRDUP01").
    /// </summary>
    public required List<string> BaseThemeIds { get; init; }

    /// <summary>
    /// The unique base theme ID if all base theme IDs are the same; otherwise, null.
    /// </summary>
    public required string? RootThemeId { get; set; }

    /// <summary>
    /// SAP theme IDs parsed from local theme registration files (e.g., "RDU").
    /// </summary>
    public required List<string> SAPThemeIds { get; init; }

    /// <summary>
    /// The unique SAP theme ID if all SAP theme IDs are the same; otherwise, null.
    /// </summary>
    public required string? RootSAPThemeId { get; set; }

    /// <summary>
    /// Theme ID suffixes extracted from theme registration files (e.g., "RDZ", "RDW").
    /// </summary>
    public required List<string> SubThemeSuffixes { get; init; }
}
