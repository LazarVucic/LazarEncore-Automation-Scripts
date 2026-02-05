namespace Tests.Shared.Models.Validation;

/// <summary>
/// Represents the result of a single validation operation.
/// </summary>
/// <param name="Category">The validation category this result belongs to.</param>
/// <param name="IsSuccess">Indicates whether the validation passed.</param>
/// <param name="Message">The validation message (error, warning, or success description).</param>
/// <param name="Context">Optional contextual information about the validation (e.g., file paths, IDs).</param>
public record ValidationResult(
    ValidationCategory Category,
    bool IsSuccess,
    string Message,
    string? Context = null)
{
    /// <summary>
    /// Creates a successful validation result.
    /// </summary>
    /// <param name="category">The validation category.</param>
    /// <param name="message">Success message.</param>
    /// <param name="context">Optional context information.</param>
    /// <returns>A successful validation result.</returns>
    public static ValidationResult Success(ValidationCategory category, string message, string? context = null)
        => new(category, true, message, context);

    /// <summary>
    /// Creates a failed validation result.
    /// </summary>
    /// <param name="category">The validation category.</param>
    /// <param name="message">Error message.</param>
    /// <param name="context">Optional context information.</param>
    /// <returns>A failed validation result.</returns>
    public static ValidationResult Failure(ValidationCategory category, string message, string? context = null)
        => new(category, false, message, context);

    /// <summary>
    /// Creates a warning validation result (non-blocking).
    /// </summary>
    /// <param name="category">The validation category.</param>
    /// <param name="message">Warning message.</param>
    /// <param name="context">Optional context information.</param>
    /// <returns>A warning validation result.</returns>
    public static ValidationResult Warning(ValidationCategory category, string message, string? context = null)
        => new(category, true, message, context) { IsWarning = true };

    /// <summary>
    /// Gets or sets a value indicating whether this result is a warning (non-blocking issue).
    /// </summary>
    public bool IsWarning { get; init; }
}
