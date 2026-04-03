namespace Tests.Utilities.ParSheetCheck;

using System.Text.RegularExpressions;
using Models;

/// <summary>
/// V2 PAR-sheet checker. Extracts tables from PDF text,
/// then walks every row Ã— column checking for empty cells.
/// </summary>
public static partial class ParSheetChecker
{
    // Same keys and labels as the original checker so the
    // writer, test harness, and cross-check logic can be
    // reused without changes.

    public static readonly string[] SectionKeys =
    [
        "game_summary",
        "hit_frequency",
        "volatility_index",
        "symbol_set",
        "bet_config",
        "progressive",
        "pay_combos",
        "ci_95",
        "ci_99",
        "pulls_to_hit",
        "max_liability_ranges",
        "sim_overall_max_liability",
    ];

    public static readonly IReadOnlyDictionary<string, string>
        SectionLabels = new Dictionary<string, string>
        {
            ["game_summary"] = "Game Summary",
            ["hit_frequency"] = "Hit Frequency",
            ["volatility_index"] = "Volatility Index",
            ["symbol_set"] = "Symbol Set",
            ["bet_config"] = "Bet Configuration",
            ["progressive"] = "Progressive Handling",
            ["pay_combos"] = "Pay Combos",
            ["ci_95"] = "CI 95%",
            ["ci_99"] = "CI 99%",
            ["pulls_to_hit"] = "Pulls to Hit",
            ["max_liability_ranges"] =
                "Max Liability Ranges",
            ["sim_overall_max_liability"] =
                "Sim. Overall Max Liability",
        };

    // =================================================================
    // Public entry point
    // =================================================================

    /// <summary>
    /// Checks a PDF PAR-sheet and returns section results.
    /// </summary>
    public static Dictionary<string, SectionResult>
        CheckPdf(string path)
    {
        var raw =
            ParSheetDocumentReader.ExtractFromPdf(path);
        if (raw.Count == 0)
        {
            return SectionKeys.ToDictionary(
                k => k, _ => SectionResult.Missing);
        }

        var lines = CleanLines(raw);
        return CheckAll(lines);
    }

    /// <summary>
    /// Checks an Excel PAR-sheet (.xlsx) and returns
    /// section results using the same section keys as
    /// <see cref="CheckPdf"/>. Extracts text lines from
    /// cells and feeds them through the same CheckAll
    /// pipeline used for PDFs.
    /// </summary>
    public static Dictionary<string, SectionResult>
        CheckXlsx(string path)
    {
        var raw =
            ParSheetDocumentReader
                .ExtractFromXlsx(path);
        if (raw.Count == 0)
        {
            return SectionKeys.ToDictionary(
                k => k, _ => SectionResult.Missing);
        }

        var lines = CleanLines(raw);
        return CheckAll(lines);
    }

    // =================================================================
    // Line cleaning â€” strip page breaks, footers, footnotes
    // =================================================================

    /// <summary>
    /// Removes Confidential/AVV footer lines, blank lines,
    /// and footnote superscript lines. Returns a clean list
    /// of content lines in original order.
    /// </summary>
    private static List<string> CleanLines(
        IReadOnlyList<string> raw)
    {
        var clean = new List<string>(raw.Count);
        foreach (var line in raw)
        {
            var s = line.Trim();
            if (s.Length == 0) continue;
            if (s.StartsWith("Confidential")) continue;
            if (Regex.IsMatch(s, @"^AVV\d")) continue;
            // Superscript footnote refs
            if (Regex.IsMatch(
                    s,
                    @"^[\u207D\u207E\u00B9\u00B2\u00B3]"))
            {
                continue;
            }

            clean.Add(s);
        }

        return clean;
    }

    /// <summary>
    /// Returns true when <paramref name="s"/> is an
    /// Excel calculation error such as #NUM!, #DIV/0!,
    /// #N/A, #REF!, #VALUE!, or #NAME?.
    /// </summary>
    private static bool IsExcelError(string s)
    {
        return s.Contains("#NUM")
               || s.Contains("#DIV")
               || s.Contains("#N/A")
               || s.Contains("#REF")
               || s.Contains("#VALUE")
               || s.Contains("#NAME");
    }

    // =================================================================
    // Master dispatcher â€” call each section checker
    // =================================================================

    private static Dictionary<string, SectionResult>
        CheckAll(List<string> lines)
    {
        return new Dictionary<string, SectionResult>
        {
            ["game_summary"] =
                CheckGameSummary(lines),
            ["hit_frequency"] =
                CheckHitFrequency(lines),
            ["volatility_index"] =
                CheckVolatilityIndex(lines),
            ["symbol_set"] =
                CheckSymbolSet(lines),
            ["bet_config"] =
                CheckBetConfig(lines),
            ["progressive"] =
                CheckProgressive(lines),
            ["pay_combos"] =
                CheckPayCombos(lines),
            ["ci_95"] = CheckCI(lines, "95%"),
            ["ci_99"] = CheckCI(lines, "99%"),
            ["pulls_to_hit"] =
                CheckPullsToHit(lines),
            ["max_liability_ranges"] =
                CheckMaxLiabilityRanges(lines),
            ["sim_overall_max_liability"] =
                CheckSimOverallMaxLiability(lines),
        };
    }
}
