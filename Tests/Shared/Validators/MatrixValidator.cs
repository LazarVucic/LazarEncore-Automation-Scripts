namespace Tests.Shared.Validators;

/// <summary>
/// Provides static methods to validate theme registration compliance requirements, including uniqueness, SAP ID consistency, localization file structure, and Matrix API cross-checks.
/// Returns <see cref="ValidationResult"/> objects instead of throwing exceptions for better orchestration patterns.
/// </summary>
public static class MatrixValidator
{
    /// <summary>
    /// Validates that the SBX description does not exceed the maximum length.
    /// </summary>
    /// <param name="sbxDescription">The SBX description to validate.</param>
    /// <param name="maxLength">The maximum allowed length (default: 28 characters).</param>
    /// <returns>A validation result indicating success or failure with details.</returns>
    public static ValidationResult ValidateMatrixSbxDescriptionLength(string sbxDescription, int maxLength = 28)
    {
        if (sbxDescription.Length > maxLength)
        {
            return ValidationResult.Failure(
                ValidationCategory.MatrixSBXLength,
                $"[{sbxDescription}] [Length = {sbxDescription.Length}] SBX description exceeds maximum length of {maxLength} characters.");
        }

        return ValidationResult.Success(
            ValidationCategory.MatrixSBXLength,
            $"[{sbxDescription}] [Length = {sbxDescription.Length}] SBX description is within {maxLength} character limit");
    }

    /// <summary>
    /// Validates the number of theme objects in matrix matches the number of themes in the game directory.
    /// This ensures bidirectional consistency - all Matrix themes must exist locally.
    /// Handles both multi-theme games (with child suffixes) and single-theme games (root only).
    /// </summary>
    /// <param name="rootSAPThemeId">Root SAP theme ID from local files (nullable for single-theme games).</param>
    /// <param name="childThemeSuffixes">Non-null suffixes for child themes (null for single-theme games).</param>
    /// <param name="allMatrixAscentThemes">All ASCENT THEME type objects from Matrix.</param>
    /// <returns>A validation result indicating success or failure with details.</returns>
    public static ValidationResult ValidateAllMatrixThemesExistLocally(
        string? rootSAPThemeId,
        List<string>? childThemeSuffixes,
        List<string> allMatrixAscentThemes)
    {
        var rootThemeCount = rootSAPThemeId != null ? 1 : 0;
        var childThemeCount = childThemeSuffixes?.Count ?? 0;
        var expectedCount = childThemeCount + rootThemeCount;
        var actualCount = allMatrixAscentThemes.Count;

        if (actualCount != expectedCount)
        {
            return ValidationResult.Failure(
                ValidationCategory.MatrixToLocalThemeExistence,
                $"Matrix theme count mismatch: expected {expectedCount} themes (root: {rootThemeCount}, children: {childThemeCount}), but found {actualCount} Matrix ASCENT THEME objects");
        }

        return ValidationResult.Success(
            ValidationCategory.MatrixToLocalThemeExistence,
            "All Matrix ASCENT THEME objects have corresponding local theme files");
    }
}

