namespace Tests.Features.ThemeRegCheck.Models;

/// <summary>
/// Represents theme localization data from .xlocalization files.
/// </summary>
public class ThemeLocalizationData
{
    /// <summary>
    /// The path to the theme's root folder (e.g., RDW, RDZ).
    /// </summary>
    public required string ThemeFolderPath { get; init; }

    /// <summary>
    /// Maps each language folder path to its corresponding .xlocalization file path.
    /// Key: language folder path (e.g., RDW/en-US), Value: .xlocalization file path (e.g., RDW/en-US/RDW_en-US.xlocalization).
    /// </summary>
    public required Dictionary<string, string> LanguageAndConnectedXLocalizationPaths { get; init; }

    /// <summary>
    /// The theme ID parsed from a .xlocalization file.
    /// </summary>
    public required string ThemeId { get; init; }

    /// <summary>
    /// The SBX short description parsed from a .xlocalization file.
    /// </summary>
    public required string SbxDescription { get; init; }
}
