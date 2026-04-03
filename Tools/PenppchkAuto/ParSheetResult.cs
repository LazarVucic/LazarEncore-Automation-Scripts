namespace PenppchkAuto;

/// <summary>Holds all values extracted from a single IGT PAR-sheet PDF.</summary>
public sealed record ParSheetResult(
    string DatatableId,
    double PayoutMin,
    double PayoutMax,
    int MinKey,
    int MaxKey,
    int? MaxOdds,
    int? NumberOfReels,
    int? NumberOfLines,
    int? MaxBet,
    string SourceFile);
