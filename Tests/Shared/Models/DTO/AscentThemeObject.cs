namespace Tests.Shared.Models.DTO;

/// <summary>
/// Represents an ASCENT THEME object in Matrix.
/// Provides access to theme-specific attributes and identifiers.
/// </summary>
public class AscentThemeObject : MatrixObject
{
    #region Constants

    /// <summary>
    /// The Matrix object type name for ASCENT THEME objects.
    /// </summary>
    public const string Type = "ASCENT THEME";

    /// <summary>
    /// The key for the sbX product description attribute.
    /// </summary>
    public const string SbxDescriptionKey = "fmw_sbX Product Description";

    /// <summary>
    /// The key for the SAP theme ID attribute.
    /// </summary>
    public const string SAPThemeIdKey = "fmw_SAP Theme Id";

    #endregion

    #region Properties

    /// <summary>
    /// Gets the type of the Matrix object. Always returns "ASCENT THEME".
    /// </summary>
    public override string ObjectType => Type;

    /// <summary>
    /// Gets the sbX product description from the Attributes dictionary.
    /// Throws an exception if the attribute is not found.
    /// </summary>
    /// <exception cref="Exception">Thrown if the sbX product description attribute is missing.</exception>
    public string? SbxDescription => 
        ObjectAttributes != null && ObjectAttributes.TryGetValue(SbxDescriptionKey, out var value)
            ? value
            : throw new Exception($"Attribute '{SbxDescriptionKey}' not found in AscentThemeObject.");

    /// <summary>
    /// Gets the SAP theme ID from the Attributes dictionary.
    /// Throws an exception if the attribute is not found.
    /// </summary>
    /// <exception cref="Exception">Thrown if the SAP theme ID attribute is missing.</exception>
    public string? SAPThemeId => 
        ObjectAttributes != null && ObjectAttributes.TryGetValue(SAPThemeIdKey, out var value)
            ? value
            : throw new Exception($"Attribute '{SAPThemeIdKey}' not found in AscentThemeObject.");
    
    #endregion
}
