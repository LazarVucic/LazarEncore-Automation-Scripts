namespace Tests.Features.ThemeRegCheck.Validators;

/// <summary>
/// Provides static methods to validate theme registration compliance requirements, including uniqueness, SAP ID consistency, localization file structure, and Matrix API cross-checks.
/// Returns <see cref="ValidationResult"/> objects instead of throwing exceptions for better orchestration patterns.
/// </summary>
public static class ThemeRegValidator
{
    /// <summary>
    /// Validates that the list of theme IDs does not contain any duplicates.
    /// </summary>
    /// <param name="themeIds">List of theme IDs to validate.</param>
    /// <returns>A validation result indicating success or failure with details.</returns>
    public static ValidationResult ValidateAllThemeIdsDistinct(List<string> themeIds)
    {
        var duplicates = themeIds
            .GroupBy(id => id)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicates.Count != 0)
        {
            return ValidationResult.Failure(
                ValidationCategory.ThemeIdValidation,
                $"Duplicate game IDs found: {string.Join(", ", duplicates)}");
        }

        return ValidationResult.Success(
            ValidationCategory.ThemeIdValidation,
            $"All theme IDs are unique: [{string.Join(", ", themeIds)}]");
    }

    /// <summary>
    /// Validates that all base theme IDs are the same.
    /// </summary>
    /// <param name="baseThemeIds">List of base theme IDs.</param>
    /// <returns>A validation result indicating success or failure with details.</returns>
    public static ValidationResult ValidateUniqueBaseThemeIdExists(List<string> baseThemeIds)
    {
        if (baseThemeIds.Distinct().Count() > 1)
        {
            return ValidationResult.Failure(
                ValidationCategory.ThemeIdValidation,
                $"Not all Base Theme IDs are the same: {string.Join(", ", baseThemeIds.Distinct())}");
        }

        return ValidationResult.Success(
            ValidationCategory.ThemeIdValidation,
            "All base theme IDs are consistent");
    }

    /// <summary>
    /// Validates that all SAP theme IDs are the same.
    /// </summary>
    /// <param name="sapThemeIds">List of SAP theme IDs.</param>
    /// <returns>A validation result indicating success or failure with details. Returns a warning if not all SAP IDs match.</returns>
    public static ValidationResult ValidateAllSAPThemeIdsMatch(List<string> sapThemeIds)
    {
        if (sapThemeIds.Distinct().Count() > 1)
        {
            return ValidationResult.Warning(
                ValidationCategory.ThemeIdValidation,
                $"Not all SAP Theme IDs are the same: {string.Join(", ", sapThemeIds.Distinct())}");
        }

        return ValidationResult.Success(
            ValidationCategory.ThemeIdValidation,
            $"All SAP theme IDs match. [{string.Join(", ", sapThemeIds)}]");
    }

    /// <summary>
    /// Validates that the root SAP theme ID matches the Matrix SAP theme ID.
    /// </summary>
    /// <param name="rootSAPThemeId">The SAP theme ID from the local files.</param>
    /// <param name="matrixSAPThemeId">The SAP theme ID from the Matrix root object.</param>
    /// <returns>A validation result indicating success or failure with details.</returns>
    public static ValidationResult ValidateSAPsMatchMatrixRootObject(string rootSAPThemeId, string matrixSAPThemeId)
    {
        if (rootSAPThemeId != matrixSAPThemeId)
        {
            return ValidationResult.Failure(
                ValidationCategory.SAPRootThemeMatch,
                $"Matrix root SAP Theme ID mismatch: expected '{rootSAPThemeId}', but found '{matrixSAPThemeId}'.");
        }

        return ValidationResult.Success(
            ValidationCategory.SAPRootThemeMatch,
            $"The SAP Theme ID: [{rootSAPThemeId}] matches its respective ID in Matrix: [{matrixSAPThemeId}]");
    }

    /// <summary>
    /// Validates that the SAP theme IDs for sub-themes match those from Matrix connected objects by comparing frequency distributions.
    /// </summary>
    /// <param name="matrixSAPCounts">Frequency map of SAP theme IDs from Matrix connected objects.</param>
    /// <param name="subThemeSAPCounts">Frequency map of SAP theme IDs from local sub-theme files.</param>
    /// <returns>A validation result indicating success or failure with details.</returns>
    public static ValidationResult ValidateSAPsMatchMatrixSubThemeObjects(Dictionary<string, int> matrixSAPCounts, Dictionary<string, int> subThemeSAPCounts)
    {
        if (!matrixSAPCounts.OrderBy(kv => kv.Key).SequenceEqual(subThemeSAPCounts.OrderBy(kv => kv.Key)))
        {
            var matrixSAPs = string.Join(", ", matrixSAPCounts.SelectMany(kv => Enumerable.Repeat(kv.Key, kv.Value)));
            var subThemeSAPs = string.Join(", ", subThemeSAPCounts.SelectMany(kv => Enumerable.Repeat(kv.Key, kv.Value)));
            return ValidationResult.Failure(
                ValidationCategory.SAPSubThemeMatch,
                $"Sub-theme SAPs do not match Matrix SAPs. Matrix: [{matrixSAPs}], Sub-themes: [{subThemeSAPs}]");
        }

        var matrixSAPsSuccess = string.Join(", ", matrixSAPCounts.SelectMany(kv => Enumerable.Repeat(kv.Key, kv.Value)));
        var subThemeSAPsSuccess = string.Join(", ", subThemeSAPCounts.SelectMany(kv => Enumerable.Repeat(kv.Key, kv.Value)));
        return ValidationResult.Success(
            ValidationCategory.SAPSubThemeMatch,
            $"All sub-theme SAP IDs [{subThemeSAPsSuccess}] match their respective Matrix connected objects [{matrixSAPsSuccess}]");
    }
}

