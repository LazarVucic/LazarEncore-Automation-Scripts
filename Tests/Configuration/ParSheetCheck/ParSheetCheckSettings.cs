namespace Tests.Configuration.ParSheetCheck;

/// <summary>
/// Runtime configuration for the PAR-sheet completeness checker.
/// Loaded from <c>Configuration/ParSheetCheck/ParSheetCheckSettings.json</c>.
/// </summary>
public record ParSheetCheckSettings
{
    /// <summary>
    /// Absolute path to the folder that contains the PAR-sheet files
    /// (.pdf, .xlsx, .docx) to be checked.
    /// </summary>
    public required string ParSheetDirectory { get; init; }

    /// <summary>
    /// Path for the colour-coded results workbook.
    /// Relative paths are resolved relative to <see cref="ParSheetDirectory"/>.
    /// </summary>
    public string OutputFile { get; init; } = "parsheet_check_results.xlsx";

    /// <summary>
    /// Returns the fully-qualified output file path, resolving relative paths
    /// against <see cref="ParSheetDirectory"/>.
    /// </summary>
    public string ResolveOutputFile() =>
        Path.IsPathRooted(OutputFile)
            ? OutputFile
            : Path.Combine(ParSheetDirectory, OutputFile);
}
