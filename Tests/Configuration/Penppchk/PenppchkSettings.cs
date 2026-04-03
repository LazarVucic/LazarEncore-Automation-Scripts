namespace Tests.Configuration.Penppchk;

/// <summary>
/// Configuration settings for the PENPPCHK PAR-sheet parsing test.
/// Loaded from <c>Configuration/Penppchk/PenppchkSettings.json</c>.
/// </summary>
public record PenppchkSettings
{
    /// <summary>
    /// Absolute path to the folder containing <c>AVV*.pdf</c> PAR-sheet files.
    /// </summary>
    public required string ParSheetDirectory { get; init; }

    /// <summary>
    /// Output file path for the results workbook.
    /// Relative paths are resolved from the test working directory.
    /// Defaults to <c>penppchk_results.xlsx</c> in the working directory.
    /// </summary>
    public string OutputFile { get; init; } = "penppchk_results.xlsx";

    /// <summary>
    /// Returns the fully-resolved output file path.
    /// If <see cref="OutputFile"/> is a relative path, it is resolved
    /// relative to <see cref="ParSheetDirectory"/> so the results file
    /// lands next to the PDFs.
    /// </summary>
    public string ResolveOutputFile() =>
        Path.IsPathRooted(OutputFile)
            ? OutputFile
            : Path.Combine(ParSheetDirectory, OutputFile);
}
