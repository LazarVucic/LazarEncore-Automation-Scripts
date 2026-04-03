namespace Tests.Models;

/// <summary>Completeness status for a single PAR-sheet section.</summary>
public enum SectionStatus
{
    /// <summary>Section header not found in the document.</summary>
    Missing,

    /// <summary>Section found but some data rows are empty or counts differ.</summary>
    Partial,

    /// <summary>Section found with all expected data rows populated.</summary>
    Present,
}

/// <summary>The status and supporting detail for one checked section.</summary>
public sealed record SectionResult(SectionStatus Status, string Detail = "")
{
    /// <summary>Gets a MISSING result with no detail.</summary>
    public static SectionResult Missing { get; } = new(SectionStatus.Missing);

    /// <summary>Gets a PRESENT result with an optional detail string.</summary>
    public static SectionResult Present(string detail = "") =>
        new(SectionStatus.Present, detail);

    /// <summary>Gets a PARTIAL result with an optional detail string.</summary>
    public static SectionResult Partial(string detail = "") =>
        new(SectionStatus.Partial, detail);
}

/// <summary>
/// All section check results for one PAR-sheet document file.
/// </summary>
public sealed record ParSheetFileResult(
    string FileName,
    Dictionary<string, SectionResult> Sections);
