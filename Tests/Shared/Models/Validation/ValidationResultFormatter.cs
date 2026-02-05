namespace Tests.Shared.Models.Validation;

/// <summary>
/// Service responsible for formatting validation results into consistent, user-friendly messages.
/// Encapsulates error labeling and message construction logic separate from orchestration.
/// </summary>
public static class ValidationResultFormatter
{
    /// <summary>
    /// Formats a validation result into a labeled message string.
    /// </summary>
    /// <param name="result">The validation result to format.</param>
    /// <returns>A formatted message with category label prefix.</returns>
    public static string Format(ValidationResult result)
    {
        var label = GetCategoryLabel(result.Category);
        var message = result.Context != null
            ? $"{label} {result.Message} (Context: {result.Context})"
            : $"{label} {result.Message}";

        return message;
    }

    /// <summary>
    /// Gets the display label for a validation category.
    /// </summary>
    /// <param name="category">The validation category.</param>
    /// <returns>The formatted label string with brackets.</returns>
    public static string GetCategoryLabel(ValidationCategory category) => category switch
    {
        ValidationCategory.ThemeIdValidation => "[Theme ID Validation]",
        ValidationCategory.LocalizationFileConsistency => "[Localization File Consistency]",
        ValidationCategory.SAPRootThemeMatch => "[SAP Root Theme Match]",
        ValidationCategory.SAPSubThemeMatch => "[SAP Sub-Theme Match]",
        ValidationCategory.MatrixLocalizationMatch => "[Matrix Localization Match]",
        ValidationCategory.MatrixSBXLength => "[Matrix SBX Length]",
        ValidationCategory.MatrixToLocalThemeExistence => "[Matrix → Local Theme Existence]",
        ValidationCategory.UnexpectedError => "[Unexpected Error]",
        _ => "[Unknown]"
    };

    /// <summary>
    /// Creates a "validation skipped" message with context details.
    /// </summary>
    /// <param name="category">The validation category that was skipped.</param>
    /// <param name="reason">The reason the validation was skipped.</param>
    /// <returns>A formatted validation result for skipped validation.</returns>
    public static ValidationResult CreateSkippedResult(ValidationCategory category, string reason)
        => ValidationResult.Failure(
            category,
            "Validation skipped due to missing context data",
            reason);
}
