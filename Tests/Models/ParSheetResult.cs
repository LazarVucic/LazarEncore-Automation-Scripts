namespace Tests.Models;

/// <summary>
/// Holds all values extracted from a single IGT PAR-sheet PDF, used to
/// populate the PENPPCHK regulatory document.
/// </summary>
public sealed record ParSheetResult(
    string DatatableId,
    double PayoutMin,
    double PayoutMax,
    int MinKey,
    int MaxKey,
    int? MaxOdds,
    int? NumberOfReels,
    int? NumberOfLines,
    bool IsMultiway,
    int? MaxBet,
    string SourceFile);
