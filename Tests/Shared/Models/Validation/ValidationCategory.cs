namespace Tests.Shared.Models.Validation;

/// <summary>
/// Defines the categories of theme registration validation checks.
/// </summary>
public enum ValidationCategory
{
    /// <summary>
    /// Theme ID validation (uniqueness, base ID consistency).
    /// </summary>
    ThemeIdValidation,

    /// <summary>
    /// Localization file internal consistency checks (THEME_NAME vs SBX:SHORT_DESCRIPTION).
    /// </summary>
    LocalizationFileConsistency,

    /// <summary>
    /// SAP root theme ID matching against Matrix data.
    /// </summary>
    SAPRootThemeMatch,

    /// <summary>
    /// SAP sub-theme ID matching against Matrix data.
    /// </summary>
    SAPSubThemeMatch,

    /// <summary>
    /// Matrix SBX description vs localization theme name comparison.
    /// </summary>
    MatrixLocalizationMatch,

    /// <summary>
    /// Matrix SBX description length validation (28 character limit).
    /// </summary>
    MatrixSBXLength,

    /// <summary>
    /// Matrix theme to local file existence validation.
    /// </summary>
    MatrixToLocalThemeExistence,

    /// <summary>
    /// Unexpected or unclassified errors.
    /// </summary>
    UnexpectedError
}
