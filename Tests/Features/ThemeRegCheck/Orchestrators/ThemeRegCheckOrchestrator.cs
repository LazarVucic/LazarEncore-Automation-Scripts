namespace Tests.Features.ThemeRegCheck.Orchestrators;

using System.Threading.Tasks;
using Features.ThemeRegCheck.Services;
using Features.ThemeRegCheck.Validators;
using Features.ThemeRegCheck.Models;

#region Orchestrator

/// <summary>
/// Orchestrates the ThemeRegCheck workflow, coordinating validation and Matrix API queries for theme compliance.
/// Validates that theme names match SBX descriptions, Matrix data matches localization files, and SBX descriptions do not exceed 28 characters.
/// </summary>
/// <remarks>
/// This orchestrator is responsible for running the full theme registration compliance workflow, including 
/// SAP ID checks, localization consistency, Matrix API validation, and SBX length enforcement.
/// </remarks>
/// <param name="themeRegContextService">Service for accessing game directory data and Matrix API.</param>
public class ThemeRegCheckOrchestrator(
    ThemeRegValidationContextService themeRegContextService)
{
    /// <summary>
    /// Executes the full theme registration compliance workflow.
    /// This method retrieves game IDs, localization theme data, and Matrix theme data, then performs a comprehensive series of validations:
    /// SAP Theme ID Validation: Ensures all SAP theme IDs match across theme registration files and correspond to Matrix root and sub-theme objects.
    /// Localization Consistency: Validates that THEME_NAME matches SBX:SHORT_DESCRIPTION within each localization file and matches corresponding Matrix SBX Product Descriptions.
    /// Matrix SBX Length: Validates that each Matrix SBX Product Description does not exceed 28 characters.
    /// Matrix to Local Theme Existence: Ensures all Matrix ASCENT THEME objects have corresponding local theme files (bidirectional validation).
    /// Theme ID Uniqueness: Ensures all theme IDs are unique and that all base theme IDs (portion before underscore) are the same.
    /// </summary>
    /// <returns>
    /// A task representing the asynchronous operation, containing a <see cref="ValidationReport"/> object with all validation errors.
    /// If no errors are found, the result will indicate success.
    /// </returns>
    /// <exception cref="Exception">Thrown if an unexpected error occurs during data retrieval or validation coordination.</exception>
    public async Task<ValidationReport> ExecuteThemeRegCheckWithReportAsync()
    {
        var result = new ValidationReport();

        try
        {
            // Load all validation contexts from files and Matrix API
            var contexts = await themeRegContextService.GetValidationContextAsync();

            // Execute all validation categories using the specialized contexts
            ExecuteSAPChecks(contexts.ThemeRegContext, contexts.MatrixContext, result);
            ExecuteLocalizationChecks(contexts.LocalizationContext, contexts.MatrixContext, result);
            ExecuteMatrixSBXLengthChecks(contexts.MatrixContext, result);
            ExecuteMatrixToLocalChecks(contexts.ThemeRegContext, contexts.MatrixContext, result);
            ExecuteThemeIdChecks(contexts.ThemeRegContext, result);
        }
        catch (Exception ex)
        {
            // Catch any unexpected errors during data retrieval or validation coordination
            var errorResult = ValidationResult.Failure(
                ValidationCategory.UnexpectedError,
                ex.Message);
            RecordResult(result, errorResult);
        }

        return result;
    }

    /// <summary>
    /// Executes SAP theme ID validation checks.
    /// Validates that all SAP IDs match across theme registration files and that they match Matrix root and sub-theme objects.
    /// </summary>
    /// <param name="themeRegContext">The theme registration validation context containing SAP theme data from local files.</param>
    /// <param name="matrixContext">The Matrix validation context containing Matrix API data.</param>
    /// <param name="result">The test results object to accumulate validation results.</param>
    /// <remarks>
    /// Performs three checks:
    /// verifies all local SAP theme IDs are identical to ensure association with the same root theme,
    /// validates the local root SAP theme ID matches the Matrix root object's SAP theme ID, and for multi-theme games,
    /// confirms that local sub-theme SAP IDs match Matrix connected sub-theme objects.
    /// </remarks>
    private static void ExecuteSAPChecks(ThemeRegValidationContext themeRegContext, MatrixValidationContext matrixContext, ValidationReport result)
    {
        // Validate that all SAP theme IDs in the theme registration files are consistent
        var sapMatchResult = ThemeRegValidator.ValidateAllSAPThemeIdsMatch(themeRegContext.SAPThemeIds);
        RecordResult(result, sapMatchResult);

        // Validate that the SAP theme ID matches the Matrix root object's SAP theme ID
        if (themeRegContext.RootSAPThemeId != null && matrixContext.MatrixRootSAPThemeId != null)
        {
            var rootMatchResult = ThemeRegValidator.ValidateSAPsMatchMatrixRootObject(
                themeRegContext.RootSAPThemeId,
                matrixContext.MatrixRootSAPThemeId);
            RecordResult(result, rootMatchResult);
        }
        else
        {
            var skippedResult = ValidationResultFormatter.CreateSkippedResult(
                ValidationCategory.SAPRootThemeMatch,
                $"UniqueSAPThemeId: {themeRegContext.RootSAPThemeId ?? "null"}, MatrixRootSAPThemeId: {matrixContext.MatrixRootSAPThemeId ?? "null"}");
            RecordResult(result, skippedResult);
        }

        // Validate sub-theme SAP IDs match Matrix connected objects (multi-theme games only)
        if (matrixContext.MatrixSubThemeSAPIds != null && matrixContext.MatrixSubThemeSAPIds.Count > 0 &&
            themeRegContext.SubThemeSuffixes != null && themeRegContext.SubThemeSuffixes.Count > 0)
        {
            var matrixSAPDictionary = matrixContext.MatrixSubThemeSAPIds.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
            var subThemeSAPDictionary = themeRegContext.SubThemeSuffixes.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());

            var subThemeMatchResult = ThemeRegValidator.ValidateSAPsMatchMatrixSubThemeObjects(
                matrixSAPDictionary,
                subThemeSAPDictionary);
            RecordResult(result, subThemeMatchResult);
        }
    }

    /// <summary>
    /// Validates that THEME_NAME and SBX:SHORT_DESCRIPTION match within each localization file and are consistent across languages.
    /// Also validates that localization theme names match their corresponding Matrix SBX Product Descriptions.
    /// </summary>
    /// <param name="localizationContext">The localization validation context containing theme localization data.</param>
    /// <param name="matrixContext">The Matrix validation context containing Matrix theme data.</param>
    /// <param name="result">The test results object to accumulate validation results.</param>
    /// <remarks>
    /// Validates internal localization file consistency (THEME_NAME = SBX:SHORT_DESCRIPTION), then compares against Matrix data.
    /// For multi-theme games, validates localization sub-theme names match Matrix child theme SBX descriptions.
    /// For single-theme games, validates the localization root theme name matches Matrix root theme SBX description.
    /// </remarks>
    private static void ExecuteLocalizationChecks(ThemeLocalizationValidationContext localizationContext, MatrixValidationContext matrixContext, ValidationReport result)
    {
        // Validate internal localization file consistency
        var results = ThemeLocalizationValidator.ValidateLocalizationThemeNameSbxConsistency(localizationContext.LocalizationDataList);

        foreach (var returnedResult in results)
            RecordResult(result, returnedResult);

        // Validate against Matrix data
        if (matrixContext.MatrixChildThemeData != null && matrixContext.MatrixChildThemeData.Count > 0)
        {
            var subThemeMatchResult = ThemeLocalizationValidator.ValidateSubLocalizationThemesMatchMatrix(
                localizationContext.LocalizationDataList,
                matrixContext.MatrixChildThemeData);
            RecordResult(result, subThemeMatchResult);
        }
        else if (matrixContext.MatrixRootThemeData != null)
        {
            var rootThemeMatchResult = ThemeLocalizationValidator.ValidateRootLocalizationThemeMatchesMatrix(
                localizationContext.LocalizationDataList,
                matrixContext.MatrixRootThemeData);
            RecordResult(result, rootThemeMatchResult);
        }
        else
        {
            var skippedResult = ValidationResultFormatter.CreateSkippedResult(
                ValidationCategory.MatrixLocalizationMatch,
                "No Matrix theme data available");
            RecordResult(result, skippedResult);
        }
    }

    /// <summary>
    /// Validates that each Matrix SBX Product Description does not exceed 28 characters (regulatory requirement).
    /// </summary>
    /// <param name="matrixContext">The Matrix validation context containing Matrix theme data.</param>
    /// <param name="result">The test results object to accumulate validation results.</param>
    /// <remarks>
    /// Checks all Matrix theme SBX descriptions (child themes if present, otherwise root theme).
    /// The 28-character limit is a regulatory requirement for theme display names.
    /// </remarks>
    private static void ExecuteMatrixSBXLengthChecks(MatrixValidationContext matrixContext, ValidationReport result)
    {
        // Prefer validating all child theme SBX lengths if present, otherwise root theme; if neither, record skipped
        if (matrixContext.MatrixChildThemeData != null && matrixContext.MatrixChildThemeData.Count > 0)
        {
            foreach (var matrixTheme in matrixContext.MatrixChildThemeData)
            {
                if (matrixTheme.SbxDescription != null)
                {
                    var lengthResult = MatrixValidator.ValidateMatrixSbxDescriptionLength(matrixTheme.SbxDescription);
                    RecordResult(result, lengthResult);
                }
            }
        }
        else if (matrixContext.MatrixRootThemeData != null && matrixContext.MatrixRootThemeData.SbxDescription != null)
        {
            var lengthResult = MatrixValidator.ValidateMatrixSbxDescriptionLength(matrixContext.MatrixRootThemeData.SbxDescription);
            RecordResult(result, lengthResult);
        }
        else
        {
            var skippedResult = ValidationResultFormatter.CreateSkippedResult(
                ValidationCategory.MatrixSBXLength,
                "No Matrix theme data available");
            RecordResult(result, skippedResult);
        }
    }

    /// <summary>
    /// Validates that all Matrix ASCENT THEME objects have corresponding local theme files by comparing counts.
    /// </summary>
    /// <param name="themeRegContext">The theme registration validation context containing local theme data.</param>
    /// <param name="matrixContext">The Matrix validation context containing Matrix ASCENT THEME objects.</param>
    /// <param name="result">The test results object to accumulate validation results.</param>
    /// <remarks>
    /// This bidirectional validation ensures Matrix and local files are in sync by comparing theme counts.
    /// For multi-theme games, validates the count of Matrix themes matches the count of local child theme suffixes.
    /// For single-theme games, validates the Matrix theme count equals 1 (root theme only).
    /// </remarks>
    private static void ExecuteMatrixToLocalChecks(ThemeRegValidationContext themeRegContext, MatrixValidationContext matrixContext, ValidationReport result)
    {
        // Only validate if Matrix ASCENT THEME objects are present; otherwise, record error and return
        if (matrixContext.AllMatrixAscentThemes == null || matrixContext.AllMatrixAscentThemes.Count == 0)
        {
            var noMatrixDataResult = ValidationResult.Failure(
                ValidationCategory.MatrixToLocalThemeExistence,
                "No Matrix ASCENT THEME objects found for root theme");
            RecordResult(result, noMatrixDataResult);
            return;
        }

        // Filter out null suffixes (single-theme games return null from ParseG2SThemeIdSuffix)
        var validSuffixes = themeRegContext.SubThemeSuffixes?.Where(s => s != null).Cast<string>().ToList();

        // Validate that all Matrix ASCENT THEME objects exist in local files
        var existenceResult = MatrixValidator.ValidateAllMatrixThemesExistLocally(
            themeRegContext.RootSAPThemeId,
            validSuffixes,
            matrixContext.AllMatrixAscentThemes);
        RecordResult(result, existenceResult);
    }

    /// <summary>
    /// Validates that all theme IDs are unique and that all base theme IDs (portion before underscore) are the same.
    /// </summary>
    /// <param name="themeRegContext">The theme registration validation context containing theme ID data from local theme registration files.</param>
    /// <param name="result">The test results object to accumulate validation results.</param>
    /// <remarks>
    /// Ensures all theme IDs are distinct with no duplicates across theme registration files,
    /// and verifies all base theme IDs (portion before underscore separator) are identical to ensure all themes belong to the same game object.
    /// </remarks>
    private static void ExecuteThemeIdChecks(ThemeRegValidationContext themeRegContext, ValidationReport result)
    {
        // Validate theme ID uniqueness
        var distinctResult = ThemeRegValidator.ValidateAllThemeIdsDistinct(themeRegContext.ThemeIds);
        RecordResult(result, distinctResult);

        // Validate base theme ID consistency
        var baseIdResult = ThemeRegValidator.ValidateUniqueBaseThemeIdExists(themeRegContext.BaseThemeIds);
        RecordResult(result, baseIdResult);
    }

    /// <summary>
    /// Records a validation result to the test results object, formatting it appropriately based on success/warning/failure status.
    /// </summary>
    /// <param name="testResults">The test results object to add the result to.</param>
    /// <param name="validationResult">The validation result to record.</param>
    private static void RecordResult(ValidationReport testResults, ValidationResult validationResult)
    {
        // Store structured result for programmatic access
        testResults.AddValidationResult(validationResult);

        // Also store formatted message for backward compatibility and reporting
        var formattedMessage = ValidationResultFormatter.Format(validationResult);

        if (validationResult.IsWarning)
            testResults.AddWarning(formattedMessage);

        else if (validationResult.IsSuccess)
            testResults.AddSuccess(formattedMessage);

        else
            testResults.AddError(formattedMessage);
    }
}

#endregion