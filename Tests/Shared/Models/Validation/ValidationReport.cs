namespace Tests.Shared.Models.Validation;

/// <summary>
/// Represents the result of a theme registration compliance check.
/// Contains validation errors, warnings, success messages, structured validation results, and a summary of the check execution.
/// </summary>
public class ValidationReport
{
    /// <summary>
    /// Gets or sets the list of critical validation errors that indicate test failure.
    /// </summary>
    public List<string> Errors { get; set; } = [];

    /// <summary>
    /// Gets or sets the list of warning messages for issues that don't cause test failure but should be reviewed.
    /// </summary>
    public List<string> Warnings { get; set; } = [];

    /// <summary>
    /// Gets or sets the list of success messages indicating validations that passed.
    /// </summary>
    public List<string> SuccessMessages { get; set; } = [];

    /// <summary>
    /// Gets or sets the structured validation results with category metadata.
    /// Provides programmatic access to validation results for filtering, analysis, and tooling.
    /// </summary>
    public List<ValidationResult> ValidationResults { get; set; } = [];

    /// <summary>
    /// Gets a value indicating whether the theme registration check passed without errors.
    /// Warnings are informational and do not affect test pass/fail status.
    /// </summary>
    public bool IsSuccess => Errors.Count == 0;

    /// <summary>
    /// Gets the total number of errors found.
    /// </summary>
    public int ErrorCount => Errors.Count;

    /// <summary>
    /// Gets the total number of warnings found.
    /// </summary>
    public int WarningCount => Warnings.Count;

    /// <summary>
    /// Gets the total number of successful validations.
    /// </summary>
    public int SuccessCount => SuccessMessages.Count;

    /// <summary>
    /// Adds an error message to the result.
    /// </summary>
    /// <param name="errorMessage">The error message to add.</param>
    public void AddError(string errorMessage)
    {
        Errors.Add(errorMessage);
    }

    /// <summary>
    /// Adds a warning message to the result.
    /// </summary>
    /// <param name="warningMessage">The warning message to add.</param>
    public void AddWarning(string warningMessage)
    {
        Warnings.Add(warningMessage);
    }

    /// <summary>
    /// Adds a success message to the result.
    /// </summary>
    /// <param name="successMessage">The success message to add.</param>
    public void AddSuccess(string successMessage)
    {
        SuccessMessages.Add(successMessage);
    }

    /// <summary>
    /// Adds a structured validation result with metadata.
    /// </summary>
    /// <param name="validationResult">The validation result to add.</param>
    public void AddValidationResult(ValidationResult validationResult)
    {
        ValidationResults.Add(validationResult);
    }

    /// <summary>
    /// Gets all validation results for a specific category.
    /// </summary>
    /// <param name="category">The validation category to filter by.</param>
    /// <returns>A list of validation results matching the specified category.</returns>
    public List<ValidationResult> GetResultsByCategory(ValidationCategory category)
    {
        return ValidationResults.Where(r => r.Category == category).ToList();
    }

    /// <summary>
    /// Gets all failed validation results.
    /// </summary>
    /// <returns>A list of validation results where IsSuccess is false.</returns>
    public List<ValidationResult> GetFailures()
    {
        return ValidationResults.Where(r => !r.IsSuccess && !r.IsWarning).ToList();
    }

    /// <summary>
    /// Gets all warning validation results.
    /// </summary>
    /// <returns>A list of validation results where IsWarning is true.</returns>
    public List<ValidationResult> GetWarnings()
    {
        return ValidationResults.Where(r => r.IsWarning).ToList();
    }

    /// <summary>
    /// Gets a formatted report of all results including errors, warnings, and successes.
    /// </summary>
    /// <param name="testName">The name of the test for display in the report header.</param>
    /// <returns>A formatted string containing all validation results.</returns>
    public string GetFormattedReport(string testName)
    {
        var report = new System.Text.StringBuilder();

        report.AppendLine($"  {testName} summary: {SuccessCount} passed, {WarningCount} warnings, {ErrorCount} errors");
        report.AppendLine();

        // Errors section
        if (Errors.Count > 0)
        {
            report.AppendLine($"❌ ERRORS ({ErrorCount}):");
            report.AppendLine();
            for (var i = 0; i < Errors.Count; i++)
            {
                report.AppendLine($"  {i + 1}. {Errors[i]}");
            }
            report.AppendLine();
        }

        // Warnings section
        if (Warnings.Count > 0)
        {
            report.AppendLine($"⚠️  WARNINGS ({WarningCount}):");
            report.AppendLine();
            for (var i = 0; i < Warnings.Count; i++)
            {
                report.AppendLine($"  {i + 1}. {Warnings[i]}");
            }
            report.AppendLine();
        }

        // Success section
        if (SuccessMessages.Count > 0)
        {
            report.AppendLine($"✅ PASSED VALIDATIONS ({SuccessCount}):");
            report.AppendLine();
            for (var i = 0; i < SuccessMessages.Count; i++)
            {
                report.AppendLine($"  {i + 1}. {SuccessMessages[i]}");
            }
            report.AppendLine();
        }
        
        return report.ToString();
    }

    /// <summary>
    /// Gets a compact formatted report showing only errors and warnings.
    /// </summary>
    /// <param name="testName">The name of the test for display in the report header.</param>
    /// <returns>A formatted string containing errors and warnings only.</returns>
    public string GetCompactReport(string testName)
    {
        var report = new System.Text.StringBuilder();
        
        if (IsSuccess)
        {
            report.AppendLine($"✓ {testName} PASSED - {SuccessCount} validations passed");
        }
        else
        {
            report.AppendLine($"✗ {testName} FAILED - {ErrorCount} error(s) found");
        }

        if (WarningCount > 0)
        {
            report.AppendLine($"  ⚠️  {WarningCount} warning(s) to review");
        }

        if (Errors.Count > 0)
        {
            report.AppendLine();
            for (var i = 0; i < Errors.Count; i++)
            {
                report.AppendLine($"  {i + 1}. {Errors[i]}");
            }
        }

        return report.ToString();
    }
}
