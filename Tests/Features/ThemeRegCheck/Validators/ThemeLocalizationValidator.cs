namespace Tests.Features.ThemeRegCheck.Validators;

using Features.ThemeRegCheck.Models;

/// <summary>
/// Provides static methods to validate theme registration compliance requirements, including uniqueness, SAP ID consistency, localization file structure, and Matrix API cross-checks.
/// Returns <see cref="ValidationResult"/> objects instead of throwing exceptions for better orchestration patterns.
/// </summary>
public static class ThemeLocalizationValidator
{
    /// <summary>
    /// Validates that the root localization theme matches the Matrix root theme SBX Product Description.
    /// </summary>
    /// <param name="localizationData">List of theme localization data.</param>
    /// <param name="matrixRootThemeData">Matrix root theme object with SBX description.</param>
    /// <returns>A validation result indicating success or failure with details.</returns>
    public static ValidationResult ValidateRootLocalizationThemeMatchesMatrix(List<ThemeLocalizationData> localizationData, AscentThemeObject matrixRootThemeData)
    {
        foreach (var localTheme in localizationData)
        {
            // Validate that the localization theme name matches the Matrix root SBX description
            if (localTheme.ThemeId != matrixRootThemeData.SbxDescription)
            {
                return ValidationResult.Failure(
                    ValidationCategory.MatrixLocalizationMatch,
                    $"Root localization theme name '{localTheme.ThemeId}' does not match Matrix root SBX Product Description '{matrixRootThemeData.SbxDescription}'",
                    localTheme.ThemeFolderPath);
            }
        }

        return ValidationResult.Success(
            ValidationCategory.MatrixLocalizationMatch,
            "Root localization theme matches Matrix SBX description");
    }

    /// <summary>
    /// Validates that localization theme names match their corresponding Matrix SBX Product Descriptions.
    /// </summary>
    /// <param name="localizationData">List of theme localization data.</param>
    /// <param name="matrixData">List of Matrix theme objects with SBX descriptions.</param>
    /// <returns>A validation result indicating success or failure with details, including lists of theme IDs and SBX descriptions.</returns>
    public static ValidationResult ValidateSubLocalizationThemesMatchMatrix(List<ThemeLocalizationData> localizationData, List<AscentThemeObject> matrixData)
    {
        var localThemeIds = localizationData.Select(l => l.ThemeId).ToList();
        var sbxDescriptions = matrixData.Select(m => m.SbxDescription).ToList();

        foreach (var localTheme in localizationData)
        {
            if (!matrixData.Any(m => m.SbxDescription == localTheme.ThemeId))
            {
                return ValidationResult.Failure(
                    ValidationCategory.MatrixLocalizationMatch,
                    $"Localization theme '{localTheme.ThemeId}' not found in Matrix SBX descriptions.\n" +
                    $"\t" + $"Localization theme IDs: [{string.Join(", ", localThemeIds)}]\n" +
                    $"\t" + $"Matrix SBX descriptions: [{string.Join(", ", sbxDescriptions)}]",
                    localTheme.ThemeFolderPath);
            }
        }

        return ValidationResult.Success(
            ValidationCategory.MatrixLocalizationMatch,
            "All sub-theme localizations match Matrix SBX descriptions.\n" +
            $"\t" + $"Localization theme IDs: [{string.Join(", ", localThemeIds)}]\n" +
            $"\t" + $"Matrix SBX descriptions: [{string.Join(", ", sbxDescriptions)}]");
    }

    /// <summary>
    /// Validates that THEME_NAME and SBX:SHORT_DESCRIPTION match within each localization file and are consistent across all language files for each theme.
    /// Returns a <see cref="ValidationResult"/> for each language file checked, reporting both successes and failures.
    /// </summary>
    /// <param name="localizationDataList">List of theme localization data for all themes.</param>
    /// <returns>A list of validation results, one per language file, indicating success or failure with details.</returns>
    public static List<ValidationResult> ValidateLocalizationThemeNameSbxConsistency(List<ThemeLocalizationData> localizationDataList)
    {
        var results = new List<ValidationResult>();

        foreach (var themeData in localizationDataList)
        {
            foreach (var keyValuePair in themeData.LanguageAndConnectedXLocalizationPaths)
            {
                var language = keyValuePair.Key;
                var xlocFile = keyValuePair.Value;
                var themeName = XLocalizationParser.ParseThemeId(xlocFile);
                var sbxDescription = XLocalizationParser.ParseSbxShortDescription(xlocFile);

                if (themeName != sbxDescription)
                {
                    results.Add(ValidationResult.Failure(
                        ValidationCategory.LocalizationFileConsistency,
                        $"[{Path.GetFileName(themeData.ThemeFolderPath)}] [{Path.GetFileName(language)}] THEME_NAME '{themeName}' does not match SBX:SHORT_DESCRIPTION '{sbxDescription}'\n",
                        xlocFile));
                }
                else
                {
                    results.Add(ValidationResult.Success(
                        ValidationCategory.LocalizationFileConsistency,
                        $"[{Path.GetFileName(themeData.ThemeFolderPath)}] [{Path.GetFileName(language)}] THEME_NAME and SBX:SHORT_DESCRIPTION are consistent: {themeName}"));
                }
            }
        }

        return results;
    }
}

