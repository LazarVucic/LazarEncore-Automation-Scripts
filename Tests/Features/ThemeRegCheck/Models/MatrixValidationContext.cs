namespace Tests.Features.ThemeRegCheck.Models;

/// <summary>
/// Encapsulates all information from Matrix required for validating theme registration and relationships.
/// Includes theme IDs, SAP IDs, theme data, connected themes, and results from Matrix API queries.
/// </summary>
public class MatrixValidationContext
{    
    /// <summary>
    /// SAP theme ID from the Matrix root object (used for cross-checking with local SAP theme IDs).
    /// </summary>
    public required string? MatrixRootSAPThemeId { get; set; }

    /// <summary>
    /// Matrix root theme object, including attributes with theme ID and SBX description.
    /// </summary>
    public required AscentThemeObject MatrixRootThemeData { get; set; }

    /// <summary>
    /// Connected theme strings from Matrix filtered by suffixes (for multi-theme games).
    /// </summary>
    public required List<string>? MatrixConnectedThemes { get; set; }

    /// <summary>
    /// Matrix theme objects for all connected sub-themes, including attributes with theme names and SBX descriptions.
    /// </summary>
    public required List<AscentThemeObject>? MatrixChildThemeData { get; set; }

    /// <summary>
    /// All ASCENT THEME type objects connected to the root theme in Matrix (unfiltered by local files).
    /// Used for bidirectional validation to ensure all Matrix themes exist locally.
    /// </summary>
    public required List<string>? AllMatrixAscentThemes { get; set; }

    /// <summary>
    /// SAP theme IDs from Matrix connected sub-theme objects.
    /// Used for validating that local sub-theme SAP IDs match their Matrix counterparts.
    /// </summary>
    public required List<string>? MatrixSubThemeSAPIds { get; set; }
}