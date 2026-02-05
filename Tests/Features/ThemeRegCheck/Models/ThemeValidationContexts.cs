namespace Tests.Features.ThemeRegCheck.Models;

/// <summary>
/// Container for the three specialized validation contexts used in theme registration validation.
/// Provides a clean way to return all contexts together without creating redundant data structures.
/// </summary>
public class ThemeValidationContexts
{
    /// <summary>
    /// Gets the theme registration validation context containing theme IDs, SAP IDs, and base theme information.
    /// </summary>
    public required ThemeRegValidationContext ThemeRegContext { get; init; }

    /// <summary>
    /// Gets the Matrix validation context containing Matrix API data and theme relationships.
    /// </summary>
    public required MatrixValidationContext MatrixContext { get; init; }

    /// <summary>
    /// Gets the localization validation context containing theme localization file data.
    /// </summary>
    public required ThemeLocalizationValidationContext LocalizationContext { get; init; }
}
