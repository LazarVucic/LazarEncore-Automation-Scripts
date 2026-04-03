namespace Tests.Utilities.ParSheetCheck;

using System.Globalization;
using System.Text.RegularExpressions;
using Models;

/// <summary>
/// V2 PAR-sheet checker. Extracts tables from PDF text,
/// then walks every row Ã— column checking for empty cells.
/// </summary>
public static class ParSheetCheckerNew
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

    // =================================================================
    // Section 1: Game Summary  (key: value pairs)
    // =================================================================

    private static SectionResult CheckGameSummary(
        List<string> lines)
    {
        int start = lines.FindIndex(
            l => l == "Game Summary");
        if (start < 0)
            return SectionResult.Missing;

        int rows = 0;
        int empty = 0;

        for (int i = start + 1; i < lines.Count; i++)
        {
            var s = lines[i];
            // Stop at next section
            if (IsNextSection(s, "GameSummary"))
                break;
            // Footnote text lines (start with special
            // chars after cleaning) â€” skip
            if (!s.Contains(':')) continue;

            rows++;
            // Value is everything after the last ':'
            var val = s[(s.LastIndexOf(':') + 1)..].Trim();
            // Strip garbled footnote / superscript chars
            // keeping only alphanumerics, dots, dashes,
            // spaces, percent, slashes, parens
            val = Regex.Replace(
                val,
                @"[^a-zA-Z0-9.\-\s%/()]",
                "").Trim();
            if (val.Length == 0
                || val.Contains("#DIV")
                || val.Contains("#NUM"))
            {
                empty++;
            }
        }

        if (rows == 0)
            return SectionResult.Partial("0 rows");

        var detail = $"{rows} rows";
        if (empty > 0)
            detail += $" ({empty} missing value"
                      + $"{(empty > 1 ? "s" : "")})";
        return empty > 0
            ? SectionResult.Partial(detail)
            : SectionResult.Present(detail);
    }

    // =================================================================
    // Section 2: Hit Frequency  (key: value lines)
    // =================================================================

    private static SectionResult CheckHitFrequency(
        List<string> lines)
    {
        var hits = lines.Where(
            l => l.StartsWith("Hit Frequency")).ToList();
        if (hits.Count == 0)
            return SectionResult.Missing;

        int empty = hits.Count(
            l =>
            {
                var val =
                    l[(l.LastIndexOf(':') + 1)..].Trim();
                return val.Length == 0
                       || val.Contains("#DIV")
                       || val.Contains("#NUM");
            });

        var detail = $"{hits.Count} bet"
                     + $"{(hits.Count != 1 ? "s" : "")}";
        if (empty > 0)
            detail += $" ({empty} missing value"
                      + $"{(empty > 1 ? "s" : "")})";
        return empty > 0
            ? SectionResult.Partial(detail)
            : SectionResult.Present(detail);
    }

    // =================================================================
    // Section 3: Volatility Index  (key: value lines)
    // =================================================================

    private static SectionResult CheckVolatilityIndex(
        List<string> lines)
    {
        var vols = lines.Where(
            l => l.StartsWith("Volatility Index"))
            .ToList();
        if (vols.Count == 0)
            return SectionResult.Missing;

        int empty = vols.Count(
            l =>
            {
                var val =
                    l[(l.LastIndexOf(':') + 1)..].Trim();
                // Strip footnote chars
                val = Regex.Replace(val, @"[^\d.\s%]", "")
                    .Trim();
                return val.Length == 0
                       || val.Contains("#DIV")
                       || val.Contains("#NUM");
            });

        var detail = $"{vols.Count} rows";
        if (empty > 0)
            detail += $" ({empty} missing value"
                      + $"{(empty > 1 ? "s" : "")})";
        return empty > 0
            ? SectionResult.Partial(detail)
            : SectionResult.Present(detail);
    }

    // =================================================================
    // Section 4: Symbol Set  (table with typed columns)
    // =================================================================

    private static SectionResult CheckSymbolSet(
        List<string> lines)
    {
        // Check primary symbol table
        int hdr = lines.FindIndex(
            l => l.Contains("Symbol Enum")
                 && l.Contains("Abstract"));
        if (hdr < 0) return SectionResult.Missing;

        var (rows, missing, hasTitle) =
            CheckOneSymbolTable(lines, hdr);

        // Check bonus symbol table if present
        int bonusTitle = lines.FindIndex(
            l => l.Contains(
                "Bonus Symbol conversion table"));
        int bonusRows = 0;
        int bonusMissing = 0;
        bool hasBonus = false;
        if (bonusTitle >= 0)
        {
            // Find the header line after the title
            int bonusHdr = -1;
            for (int i = bonusTitle + 1;
                 i < lines.Count
                 && i < bonusTitle + 3;
                 i++)
            {
                if (lines[i].Contains("Symbol Enum")
                    && lines[i].Contains("Abstract"))
                {
                    bonusHdr = i;
                    break;
                }
            }

            if (bonusHdr >= 0)
            {
                hasBonus = true;
                var bonus = CheckOneSymbolTable(
                    lines, bonusHdr);
                bonusRows = bonus.Rows;
                bonusMissing = bonus.Missing;
            }
        }

        int totalRows = rows + bonusRows;
        int totalMissing = missing + bonusMissing;

        var missingCols = FindMissingColumns(
            lines[hdr],
            ["Symbol Name"]);
        var issues = new List<string>();
        if (!hasTitle) issues.Add("no title");
        if (totalMissing > 0)
            issues.Add(
                $"{totalMissing} empty cell(s)");
        if (missingCols.Count > 0)
            issues.Add(
                "missing columns: "
                + string.Join(", ", missingCols));
        var suffix = issues.Count > 0
            ? $" ({string.Join(", ", issues)})"
            : "";
        var bonusLabel = hasBonus
            ? $"+{bonusRows} bonus"
            : "";
        var detail = $"{rows} symbol"
                     + (rows != 1 ? "s" : "")
                     + (hasBonus
                         ? $" {bonusLabel}"
                         : "")
                     + suffix;

        if (!hasTitle || totalMissing > 0
            || missingCols.Count > 0)
            return SectionResult.Partial(detail);
        return totalRows >= 5
            ? SectionResult.Present(detail)
            : SectionResult.Partial(detail);
    }

    /// <summary>
    /// Checks a single symbol conversion table starting
    /// at the given header line index. Returns row count,
    /// missing cell count, and whether a title was found.
    /// </summary>
    private static (int Rows, int Missing, bool HasTitle)
        CheckOneSymbolTable(
            List<string> lines, int hdr)
    {
        bool hasTitle = hdr > 0
            && lines[hdr - 1]
                .Contains("Symbol conversion table");

        bool hasComment =
            lines[hdr].Contains("Comment")
            || lines[hdr].Contains("Win Category");

        // Collect data rows + continuation flags
        var rows = new List<string[]>();
        var hasCont = new HashSet<int>();

        for (int i = hdr + 1; i < lines.Count; i++)
        {
            var s = lines[i];
            if (IsNextSection(s, "SymbolSet")) break;
            if (s.Contains("Symbol Enum")
                && s.Contains("Abstract"))
            {
                break;
            }
            // Stop at bonus table title so primary
            // table doesn't consume bonus rows
            if (s.Contains(
                    "Bonus Symbol conversion table"))
                break;

            if (IsSymbolDataRow(s))
            {
                rows.Add(s.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries));
            }
            else if (rows.Count > 0)
            {
                hasCont.Add(rows.Count - 1);
            }
        }

        int missing = 0;
        if (hasComment)
        {
            // 4-column mode: Enum, Abstract(Code),
            // Symbol(Code), Comment(Text)
            for (int r = 0; r < rows.Count; r++)
            {
                var tkn = rows[r];
                bool cont = hasCont.Contains(r);
                int idx = 0;

                // Enum column
                if (idx < tkn.Length
                    && Regex.IsMatch(
                        tkn[idx], @"^\d+$"))
                    idx++;
                else
                    missing++;

                // 2 Code columns
                int codes = 0;
                while (idx < tkn.Length
                       && codes < 2
                       && Regex.IsMatch(
                           tkn[idx],
                           @"^[_A-Z][A-Z0-9_]*$"))
                {
                    codes++;
                    idx++;
                }

                missing += Math.Max(0, 2 - codes);

                // Comment text
                if (idx >= tkn.Length && !cont)
                    missing++;
            }
        }
        else
        {
            // 3-column mode: Enum, Abstract, Symbol
            for (int r = 0; r < rows.Count; r++)
            {
                var tkn = rows[r];
                bool cont = hasCont.Contains(r);

                if (tkn.Length == 0
                    || !Regex.IsMatch(
                        tkn[0], @"^\d+$"))
                {
                    missing++;
                    continue;
                }

                int nameTokens = tkn.Length - 1;
                if (nameTokens < 2 && !cont)
                    missing += 2 - nameTokens;
            }
        }

        return (rows.Count, missing, hasTitle);
    }

    // =================================================================
    // Section 5: Bet Configuration  (column-counted table)
    // =================================================================

    private static SectionResult CheckBetConfig(
        List<string> lines)
    {
        int hdr = lines.FindIndex(
            l => l.StartsWith("Bet Configuration")
                 && l.Contains("Lines")
                 && l.Contains("Credits"));
        if (hdr < 0) return SectionResult.Missing;

        bool hasTitle = hdr > 0
            && lines[hdr - 1]
                == "Bet Configuration Table";

        // Collect data rows (start with a digit)
        var dataRows = new List<string>();
        bool betCfgHasErrors = false;
        for (int i = hdr + 1; i < lines.Count; i++)
        {
            var s = lines[i];
            if (IsNextSection(s, "Bet Configuration"))
                break;
            if (s.StartsWith("TotalBet")
                || s.Contains("Total bets"))
                break;
            if (IsExcelError(s))
            {
                betCfgHasErrors = true;
                continue;
            }

            if (!Regex.IsMatch(s, @"^\d")) continue;
            dataRows.Add(s);
        }

        // Count expected columns from header
        // Known column keywords in the header line
        string[] colKeywords =
        [
            "Lines", "Line Credits",
            "Side Bet", "Bet Multiplier",
            "Extra Credits", "Total Bet",
            "Games Simulated"
        ];
        var headerLine = lines[hdr];
        // +1 for the row-number column
        // (labelled "Bet Configuration")
        int expCols = 1 + colKeywords.Count(
            kw => headerLine.Contains(kw));
        bool hasMissing = betCfgHasErrors
            || dataRows.Any(r =>
            r.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries)
                .Length < expCols);

        var missingCols = FindMissingColumns(
            headerLine, ["Total Bet"]);
        var issues = new List<string>();
        if (!hasTitle) issues.Add("no title");
        if (hasMissing)
            issues.Add("has missing values");
        if (missingCols.Count > 0)
            issues.Add(
                "missing columns: "
                + string.Join(", ", missingCols));
        var suffix = issues.Count > 0
            ? $" ({string.Join(", ", issues)})"
            : "";
        var detail =
            $"{dataRows.Count} config"
            + (dataRows.Count != 1 ? "s" : "")
            + suffix;
        if (!hasTitle || hasMissing
            || missingCols.Count > 0)
            return SectionResult.Partial(detail);
        return dataRows.Count > 0
            ? SectionResult.Present(detail)
            : SectionResult.Partial(detail);
    }

    // =================================================================
    // Section 6: Progressive Handling (3 sub-tables)
    // =================================================================

    private static SectionResult CheckProgressive(
        List<string> lines)
    {
        var progHeaders = new List<int>();
        var titles = new List<string>();
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i] == "Progressive Configuration")
            {
                progHeaders.Add(i);
                var title = i > 0
                    && lines[i - 1].Contains(
                        "Progressive Handling")
                        ? lines[i - 1] : "";
                titles.Add(title);
            }
        }

        if (progHeaders.Count == 0)
            return SectionResult.Missing;

        var parts = new List<string>();
        bool anyMissing = false;
        string? firstProgHdr = null;

        for (int p = 0; p < progHeaders.Count; p++)
        {
            int start = progHeaders[p] + 1;
            // Collect data rows for level sub-tables
            // AND the RTP Totals summary sub-table
            var dataRows = new List<string>();
            var rtpTotalRows = new List<string>();
            string? progHdrLine = null;
            string? rtpTotalsHdr = null;
            bool inRtpTotals = false;
            for (int i = start;
                 i < lines.Count;
                 i++)
            {
                var s = lines[i];
                if (s == "Progressive Configuration"
                    || IsNextSection(
                        s, "Progressive"))
                    break;
                if (s.Contains("RTP Totals"))
                {
                    inRtpTotals = true;
                    continue;
                }

                // Capture column header (has both
                // "Base value" and "Increments")
                if (s.Contains("Base value")
                    && s.Contains("Increments"))
                {
                    if (inRtpTotals)
                    {
                        rtpTotalsHdr ??= s;
                    }
                    else
                    {
                        progHdrLine ??= s;
                    }

                    continue;
                }

                // RTP Totals header without
                // "Increments" (e.g., "Base value
                // RTP Increments RTP ...")
                if (inRtpTotals
                    && s.Contains("Base value")
                    && s.Contains("RTP"))
                {
                    rtpTotalsHdr ??= s;
                    continue;
                }

                if (s.Contains("Base value")
                    || s.Contains("Level ")
                    || s.Contains("Progressives are")
                    || s.Contains(
                        "Progressive Level")
                    || s.Contains(
                        "progressive reset"))
                {
                    inRtpTotals = false;
                    continue;
                }

                if (IsExcelError(s))
                {
                    anyMissing = true;
                    continue;
                }

                if (!Regex.IsMatch(s, @"\d"))
                    continue;

                if (inRtpTotals)
                    rtpTotalRows.Add(s);
                else
                    dataRows.Add(s);
            }

            var counts = dataRows.Select(
                r => r.Split(' ',
                        StringSplitOptions
                            .RemoveEmptyEntries)
                    .Length).ToList();
            // Header-based: standard progressive
            // format has 7 data tokens per row
            // (Bet N + 5 value columns)
            int progHdrExp =
                progHdrLine is not null ? 7 : 0;
            int expCols = Math.Max(
                progHdrExp,
                InferExpectedCols(counts));
            if (counts.Any(c => c < expCols))
                anyMissing = true;

            // Check RTP Totals sub-table if present
            if (rtpTotalRows.Count > 0)
            {
                // RTP Totals header has 4 data tokens:
                // Bet N + Base RTP + Incr + RTP(total)
                int rtpExp = 4;
                var rtpCounts = rtpTotalRows.Select(
                    r => r.Split(' ',
                            StringSplitOptions
                                .RemoveEmptyEntries)
                        .Length).ToList();
                int rtpExpCols = Math.Max(
                    rtpExp,
                    InferExpectedCols(rtpCounts));
                if (rtpCounts.Any(
                        c => c < rtpExpCols))
                    anyMissing = true;
            }
            else if (dataRows.Count > 0)
            {
                // Data rows exist but no RTP Totals
                anyMissing = true;
            }

            firstProgHdr ??= progHdrLine;
            var label = titles[p] switch
            {
                var t when t.Contains("Minimum") =>
                    "Min",
                var t when t.Contains("Default") =>
                    "Default",
                var t when t.Contains("Maximum") =>
                    "Max",
                _ => $"#{p + 1}",
            };
            parts.Add(label);
        }

        // If not all 3 types are present,
        // the section is incomplete
        bool missingType =
            !parts.Contains("Min")
            || !parts.Contains("Default")
            || !parts.Contains("Max");

        var joined = string.Join("\u00B7", parts);
        var missingCols = firstProgHdr is not null
            ? FindMissingColumns(
                firstProgHdr,
                ["Base value RTP"])
            : [];
        if (anyMissing)
            joined += " (has missing values)";
        if (missingType)
            joined += " (incomplete set)";
        if (missingCols.Count > 0)
            joined += " (missing columns: "
                + string.Join(", ", missingCols)
                + ")";
        return anyMissing || missingType
            || missingCols.Count > 0
            ? SectionResult.Partial(joined)
            : SectionResult.Present(joined);
    }

    // =================================================================
    // Section 7: Pay Combos â€” all pay table formats
    // =================================================================

    private static SectionResult CheckPayCombos(
        List<string> lines)
    {
        // Collect ALL pay sub-table entry points:
        //  (index, label, type)
        //  type: "stats" (7-col), "simple" (3-col)
        var tables = new List<(int Idx, string Label,
            string Type)>();

        for (int i = 0; i < lines.Count; i++)
        {
            var s = lines[i];

            // "Symbol Win Category Prob. ... Distr."
            // â†’ stats format, 7 cols
            if (s.Contains("Win Category")
                && s.Contains("Pays")
                && s.Contains("Prob."))
            {
                var lbl = FindPayTableLabel(
                    lines, i);
                tables.Add((i, lbl, "stats"));
                continue;
            }

            // "Symbol Win Category Pays"
            // â†’ simple format, 3 cols
            if (s.Contains("Win Category")
                && s.Contains("Pays")
                && !s.Contains("Prob."))
            {
                var lbl = FindPayTableLabel(
                    lines, i);
                tables.Add((i, lbl, "simple"));
                continue;
            }

            // "Pay Combinations" title â†’
            // simple 3-col (Symbol Params Pay)
            if (s == "Pay Combinations")
            {
                tables.Add(
                    (i, "Pay Combinations",
                        "paycomb"));
                continue;
            }

            // "Scatter Pays" title â†’
            // simple 3-col (Symbol Count Mult)
            if (s == "Scatter Pays")
            {
                tables.Add(
                    (i, "Scatter Pays",
                        "scatter"));
            }
        }

        if (tables.Count == 0)
            return SectionResult.Missing;

        int totalRows = 0;
        bool anyMissing = false;
        bool noTitle = false;
        var labels = new List<string>();
        var missingColSet = new HashSet<string>();

        foreach (var (idx, label, type) in tables)
        {
            // "Classic" fallback on a stats/simple
            // table means no title line was found
            if ((type == "stats" || type == "simple")
                && label == "Classic")
            {
                noTitle = true;
            }

            // Check stats header for required columns
            if (type == "stats")
            {
                var hdrLine = lines[idx];
                if (!hdrLine.Contains(
                        "Avg. Multiplier"))
                    missingColSet.Add(
                        "Avg. Multiplier");
            }
            var (rows, missing) = type switch
            {
                "stats" =>
                    CheckPayTableData(
                        lines, idx + 1, 7),
                "simple" =>
                    CheckPayTableData(
                        lines, idx + 1, 3),
                "paycomb" =>
                    CheckPayCombinationsData(
                        lines, idx),
                "scatter" =>
                    CheckScatterPaysData(
                        lines, idx),
                _ => (0, false),
            };
            totalRows += rows;
            if (missing) anyMissing = true;
            labels.Add(label);
        }

        var joined = labels.Count > 0
            ? string.Join("\u00B7",
                labels.Distinct())
            : "Classic";
        var detail =
            $"{joined}\u00B7{totalRows} combos";
        if (anyMissing)
            detail += " (has missing values)";
        if (noTitle)
            detail += " (no title)";
        if (missingColSet.Count > 0)
            detail += " (missing columns: "
                + string.Join(", ", missingColSet)
                + ")";
        return anyMissing || noTitle
            || missingColSet.Count > 0
            ? SectionResult.Partial(detail)
            : SectionResult.Present(detail);
    }

    /// <summary>
    /// Finds a display label for a pay table by looking
    /// at the 1-2 lines preceding the header.
    /// </summary>
    private static string FindPayTableLabel(
        List<string> lines, int hdrIdx)
    {
        for (int i = hdrIdx - 1;
             i >= 0 && i >= hdrIdx - 2;
             i--)
        {
            var p = lines[i];
            if (p.Contains("Line Wins"))
                return "Line Wins";
            if (p.Contains("Multiway Wins"))
                return "Multiway Wins";
            if (p.Contains("Scatter Wins"))
                return "Scatter Wins";
            if (p.Contains("Way Wins"))
                return "Way Wins";
            if (p.Contains("Base Game pays"))
                return "Base Game";
            if (p.Contains("Free Game pays"))
                return "Free Game";
            if (p.Contains("Regular Wins"))
                return "Regular Wins";
            if (p.Contains("sorted by payout"))
                return p.Split('(')[0].Trim();
        }

        return "Classic";
    }

    /// <summary>
    /// Checks data rows for a stats or simple
    /// "Win Category" table starting at dataStart.
    /// </summary>
    private static (int Rows, bool Missing)
        CheckPayTableData(
            List<string> lines,
            int dataStart,
            int expectedCols)
    {
        var dataRows = new List<string>();
        int endIdx = dataStart;
        for (int i = dataStart;
             i < lines.Count;
             i++)
        {
            var s = lines[i];
            // Stop at section boundaries
            if (s.Contains("Win distribution")
                || s.Contains("Win Amount")
                || IsNextSection(s, "PayCombos"))
                break;
            if (s.Contains("Multiple line")
                || s.Contains("Progressive base"))
                break;
            if (s.Contains("Maximum Liability"))
                break;
            if (s.StartsWith("Notes:")) break;
            // Stop at next pay sub-table title
            if (s == "Scatter Wins"
                || s == "Way Wins"
                || s == "Line Wins"
                || s == "Multiway Wins"
                || s.Contains("sorted by payout"))
                break;
            // Stop at next "Win Category" header
            if (s.Contains("Win Category")
                && s.Contains("Pays"))
                break;
            if (IsExcelError(s))
            {
                dataRows.Add(s);
                endIdx = i;
                continue;
            }

            if (!Regex.IsMatch(s, @"[\d.]"))
                continue;
            if (!s.Contains(' ')) continue;
            dataRows.Add(s);
            endIdx = i;
        }

        var counts = dataRows.Select(
            r => r.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries)
                .Length).ToList();
        int expCols = Math.Max(
            expectedCols,
            InferExpectedCols(counts));
        bool hasMissing =
            counts.Any(c => c < expCols);

        // Stats-format tables (7-col) have a Distr.
        // total line after the last data row â€” a
        // single percentage value like "30.8144%".
        bool hasDistrTotal = false;
        if (expectedCols >= 7
            && dataRows.Count > 0)
        {
            for (int i = endIdx + 1;
                 i < lines.Count && i <= endIdx + 3;
                 i++)
            {
                var s = lines[i].Trim();
                if (Regex.IsMatch(
                        s, @"^\d+\.\d+%$"))
                {
                    hasDistrTotal = true;
                    break;
                }
                if (s.Contains(' ')) break;
            }

            if (!hasDistrTotal) hasMissing = true;
        }

        return (dataRows.Count, hasMissing);
    }

    /// <summary>
    /// Checks a "Pay Combinations" table (simple
    /// Symbol/Parameters/Pay format with sub-headers).
    /// </summary>
    private static (int Rows, bool Missing)
        CheckPayCombinationsData(
            List<string> lines, int titleIdx)
    {
        var dataRows = new List<string>();
        for (int i = titleIdx + 1;
             i < lines.Count;
             i++)
        {
            var s = lines[i];
            if (s == "Scatter Pays"
                || s.Contains("Maximum Liability")
                || IsNextSection(s, "PayCombos"))
                break;
            if (s.StartsWith("Notes:")) break;
            if (s.Contains("Multiple line")
                || s.Contains("Progressive base"))
                break;
            // Skip sub-headers
            if (s == "Pay"
                || s.Contains("Symbol Parameters")
                || s.Contains("at min bet")
                || s.Contains("times bet"))
                continue;
            // Data: Symbol + digits
            if (IsExcelError(s))
            {
                dataRows.Add(s);
                continue;
            }

            if (!Regex.IsMatch(s, @"^[A-Z].+\d"))
                continue;
            if (!s.Contains(' ')) continue;
            dataRows.Add(s);
        }

        var counts = dataRows.Select(
            r => r.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries)
                .Length).ToList();
        int expCols = Math.Max(
            3, InferExpectedCols(counts));
        bool hasMissing =
            counts.Any(c => c < expCols);
        return (dataRows.Count, hasMissing);
    }

    /// <summary>
    /// Checks a "Scatter Pays" table.
    /// </summary>
    private static (int Rows, bool Missing)
        CheckScatterPaysData(
            List<string> lines, int titleIdx)
    {
        var dataRows = new List<string>();
        for (int i = titleIdx + 1;
             i < lines.Count;
             i++)
        {
            var s = lines[i];
            if (IsNextSection(s, "PayCombos")) break;
            if (s.StartsWith("Notes:")) break;
            if (s.Contains("Maximum Liability"))
                break;
            if (s.Contains("Multiple line")
                || s.Contains("Progressive base"))
                break;
            // Skip sub-headers
            if (s == "Pay"
                || s.Contains("Symbol Parameters")
                || s.Contains("times bet"))
                continue;
            // Data: Symbol + digits
            if (IsExcelError(s))
            {
                dataRows.Add(s);
                continue;
            }

            if (!Regex.IsMatch(s, @"^[A-Z].+\d"))
                continue;
            if (!s.Contains(' ')) continue;
            dataRows.Add(s);
        }

        var counts = dataRows.Select(
            r => r.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries)
                .Length).ToList();
        int expCols = Math.Max(
            3, InferExpectedCols(counts));
        bool hasMissing =
            counts.Any(c => c < expCols);
        return (dataRows.Count, hasMissing);
    }

    /// <summary>
    /// Checks a Win Distribution table.
    /// </summary>
    private static (int Rows, bool Missing)
        CheckWinDistributionData(
            List<string> lines, int hdrIdx)
    {
        var wdData = new List<string>();
        for (int i = hdrIdx + 1;
             i < lines.Count;
             i++)
        {
            var s = lines[i];
            if (s.Contains("Multiple line")
                || s.Contains("Progressive base")
                || IsNextSection(s, "PayCombos"))
                break;
            if (IsExcelError(s))
            {
                wdData.Add(s);
                continue;
            }

            if (!Regex.IsMatch(s, @"[\d.]"))
                continue;
            if (!s.Contains(' ')) continue;
            var first = s.Split(' ',
                StringSplitOptions
                    .RemoveEmptyEntries)[0];
            if (!int.TryParse(first, out _))
                continue;
            wdData.Add(s);
        }

        var wdCounts = wdData.Select(
            r => r.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries)
                .Length).ToList();
        int wdExp = InferExpectedCols(wdCounts);
        bool wdMissing =
            wdCounts.Any(c => c < wdExp);
        return (wdData.Count, wdMissing);
    }

    // =================================================================
    // Section 8 & 9: Confidence Interval tables
    // =================================================================

    private static SectionResult CheckCI(
        List<string> lines, string level)
    {
        // Find all CI tables for this level
        var tables = new List<int>();
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Contains(
                    $"{level} Confidence Interval"))
                tables.Add(i);
        }

        if (tables.Count == 0)
            return SectionResult.Missing;

        bool anyMissing = false;
        var missingColSet = new HashSet<string>();
        foreach (var tStart in tables)
        {
            // Find "Games Min % [Max %]" header
            int dataHdr = -1;
            for (int i = tStart;
                 i < lines.Count && i < tStart + 10;
                 i++)
            {
                if (lines[i].Contains("Games")
                    && lines[i].Contains("Min"))
                {
                    dataHdr = i;
                    break;
                }
            }

            if (dataHdr < 0) continue;

            bool ciHasMax =
                lines[dataHdr].Contains("Max");
            if (!ciHasMax)
                missingColSet.Add("Max %");

            // Check header key:value pairs between
            // CI title and data header. Keys are:
            // "Theoretical RTP:", "Standard Deviation:",
            // "Confidence:". Value may be on the same
            // line or on the next line. If the value
            // after ':' is empty AND the next line is
            // also a key or the data header, the value
            // is missing.
            for (int i = tStart + 1;
                 i < dataHdr;
                 i++)
            {
                var s = lines[i];
                if (!s.Contains(':')) continue;
                var val =
                    s[(s.LastIndexOf(':') + 1)..]
                        .Trim();
                // Strip footnote superscripts
                val = Regex.Replace(
                    val,
                    @"[^a-zA-Z0-9.\-\s%]",
                    "").Trim();
                if (val.Length > 0) continue;
                // Value might be on next line
                if (i + 1 < dataHdr)
                {
                    var next = lines[i + 1];
                    // If next line is another key
                    // or the data header, value is
                    // missing
                    if (next.Contains(':')
                        || (next.Contains("Games")
                            && next.Contains("Min")))
                    {
                        anyMissing = true;
                    }
                    // else: value is on next line, OK
                }
                else
                {
                    // Last line before data header
                    // and it has no value
                    anyMissing = true;
                }
            }

            // Expected: Games, Min%, maybe Max%
            int ciExpCols = ciHasMax ? 3 : 2;
            for (int i = dataHdr + 1;
                 i < lines.Count;
                 i++)
            {
                var s = lines[i];
                // Excel error values count as missing
                if (IsExcelError(s))
                {
                    anyMissing = true;
                    continue;
                }

                if (!Regex.IsMatch(s, @"^\d"))
                    break;
                var tokens = s.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries);
                if (tokens.Length < ciExpCols)
                    anyMissing = true;
            }
        }

        var detail =
            $"{tables.Count} table"
            + (tables.Count != 1 ? "s" : "");
        if (anyMissing)
            detail += " (has missing values)";
        if (missingColSet.Count > 0)
            detail += " (missing columns: "
                + string.Join(", ", missingColSet)
                + ")";
        return anyMissing || missingColSet.Count > 0
            ? SectionResult.Partial(detail)
            : SectionResult.Present(detail);
    }

    // =================================================================
    // Section 10: Pulls to Hit
    // =================================================================

    private static SectionResult CheckPullsToHit(
        List<string> lines)
    {
        int start = lines.FindIndex(
            l => l.Contains(
                "Pulls to Hit for the highest"));
        if (start < 0)
            return SectionResult.Missing;

        // Find data header
        int hdr = -1;
        for (int i = start;
             i < lines.Count && i < start + 5;
             i++)
        {
            if (lines[i].Contains("Win in Credits")
                || lines[i].Contains("Pulls to Hit"))
            {
                hdr = i;
            }
        }

        if (hdr < 0) hdr = start + 1;

        var dataRows = new List<string>();
        for (int i = hdr + 1; i < lines.Count; i++)
        {
            var s = lines[i];
            if (IsNextSection(s, "PullsToHit")) break;
            if (s.Contains("Progressive base")
                || s.Contains("Probabilities")
                || s.Contains("Max Sim")
                || s.Contains("Higher amounts"))
                break;
            if (IsExcelError(s))
            {
                dataRows.Add(s);
                continue;
            }

            if (!Regex.IsMatch(s, @"\d")) continue;
            if (!s.Contains(' ')) continue;
            dataRows.Add(s);
        }

        var counts = dataRows.Select(
            r => r.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries)
                .Length).ToList();
        // Header-based: Bet(2 tokens) + Win(1)
        // + base Pulls(1) + one per RTP column
        var ptHdrLine = lines[hdr];
        int ptHdrExp = 0;
        if (ptHdrLine.Contains("Win in Credits")
            || ptHdrLine.Contains("Pulls to Hit")
            || ptHdrLine.Contains("Pulls to hit"))
        {
            int rtpCols = Regex.Matches(
                ptHdrLine,
                "at specified RTP").Count;
            ptHdrExp = 4 + rtpCols;
        }

        int expCols = Math.Max(
            ptHdrExp,
            InferExpectedCols(counts));
        bool hasMissing =
            counts.Any(c => c < expCols);

        var missingCols = FindMissingColumns(
            ptHdrLine, ["Win in Credits"]);

        var detail = $"{dataRows.Count} bet"
                     + (dataRows.Count != 1
                         ? "s" : "");
        if (hasMissing)
            detail += " (has missing values)";
        if (missingCols.Count > 0)
            detail += " (missing columns: "
                + string.Join(", ", missingCols)
                + ")";
        return dataRows.Count == 0
            ? SectionResult.Missing
            : hasMissing || missingCols.Count > 0
                ? SectionResult.Partial(detail)
                : SectionResult.Present(detail);
    }

    // =================================================================
    // Section 11: Max Liability Ranges
    // =================================================================

    private static SectionResult CheckMaxLiabilityRanges(
        List<string> lines)
    {
        var tables = new List<int>();
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].Contains(
                    "Maximum Liability Ranges"))
                tables.Add(i);
        }

        if (tables.Count == 0)
            return SectionResult.Missing;

        var betLabels = new List<string>();
        bool anyMissing = false;
        var missingColSet = new HashSet<string>();

        // Track thresholds per table for cross-table
        // comparison (detect full-pair deletions)
        var tableThresholds =
            new List<List<long>>();

        foreach (var tStart in tables)
        {
            var hdrLine = lines[tStart];
            var betMatch = Regex.Match(
                hdrLine,
                @"at Bet\s+(?:Configuration\s+)?(\d+)");
            betLabels.Add(
                betMatch.Success
                    ? $"Bet {betMatch.Groups[1].Value}"
                    : "?");

            // Find data start after sub-headers
            int dataStart = tStart + 1;
            bool subHdrHasPullsToHit = false;
            for (int i = tStart + 1;
                 i < lines.Count && i < tStart + 5;
                 i++)
            {
                if (lines[i].Contains("Pulls to Hit")
                    || lines[i].Contains(
                        "Max Overall Win"))
                {
                    dataStart = i + 1;
                    if (lines[i].Contains(
                            "Pulls to Hit"))
                        subHdrHasPullsToHit = true;
                }
            }

            if (!subHdrHasPullsToHit)
                missingColSet.Add("Pulls to Hit");

            // Flatten all data tokens (threshold +
            // value pairs may span multiple lines)
            var allTokens = new List<string>();
            for (int i = dataStart;
                 i < lines.Count;
                 i++)
            {
                var s = lines[i];
                if (s.Contains(
                        "Maximum Liability Ranges")
                    || s.Contains(
                        "Pulls to Hit for")
                    || IsNextSection(
                        s, "MaxLiability"))
                    break;
                if (s.Contains("Progressive base")
                    || s.Contains("These amounts"))
                    break;
                // Include lines with digits or N/A
                if (IsExcelError(s))
                {
                    anyMissing = true;
                    continue;
                }

                if (!Regex.IsMatch(s, @"\d")
                    && !s.Contains("N/A"))
                    continue;
                var tokens = s.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries);
                allTokens.AddRange(tokens);
            }

            // Walk tokens: each threshold (integer
            // >= 10 000, no decimal) must be followed
            // by a non-threshold value. Two consecutive
            // thresholds means a value was deleted.
            var thresholds = new List<long>();
            for (int t = 0;
                 t < allTokens.Count;
                 t++)
            {
                if (IsLiabilityThreshold(
                        allTokens[t]))
                {
                    thresholds.Add(long.Parse(
                        allTokens[t]
                            .Replace(",", "")));
                    // Next must be a non-threshold
                    if (t + 1 >= allTokens.Count
                        || IsLiabilityThreshold(
                            allTokens[t + 1]))
                    {
                        anyMissing = true;
                    }
                    else
                    {
                        t++; // skip paired value
                    }
                }
            }

            tableThresholds.Add(thresholds);
        }

        // Cross-table: every table should contain the
        // same set of thresholds. If any table is
        // missing a threshold that other tables have,
        // entire threshold+value pairs were removed.
        if (tableThresholds.Count > 1)
        {
            var union = tableThresholds
                .SelectMany(t => t)
                .Distinct()
                .ToHashSet();
            foreach (var ts in tableThresholds)
            {
                var set = new HashSet<long>(ts);
                if (union.Any(u => !set.Contains(u)))
                {
                    anyMissing = true;
                    break;
                }
            }
        }

        var label = string.Join(
            "\u00B7", betLabels);
        var detail = $"{tables.Count} bet"
                     + (tables.Count != 1 ? "s" : "")
                     + $": {label}";
        if (anyMissing)
            detail += " (has missing values)";
        if (missingColSet.Count > 0)
            detail += " (missing columns: "
                + string.Join(", ", missingColSet)
                + ")";
        return anyMissing || missingColSet.Count > 0
            ? SectionResult.Partial(detail)
            : SectionResult.Present(detail);
    }

    /// <summary>
    /// Returns true if the token is a Max Liability
    /// threshold: a pure integer >= 10 000 with no
    /// decimal point.
    /// </summary>
    private static bool IsLiabilityThreshold(
        string token)
    {
        if (token.Contains('.')) return false;
        return long.TryParse(
            token.Replace(",", ""),
            out var n) && n >= 10000;
    }

    // =================================================================
    // Section 12: Simulated Overall Maximum Liability
    // =================================================================

    private static SectionResult
        CheckSimOverallMaxLiability(List<string> lines)
    {
        int start = lines.FindIndex(
            l => l.Contains(
                "Simulated Overall Maximum Liability"));
        if (start < 0)
            return SectionResult.Missing;

        // Check column header area for "Credits"
        var missingCols = new List<string>();
        bool foundCredits = false;
        for (int i = start + 1;
             i < lines.Count && i < start + 5;
             i++)
        {
            if (lines[i].Contains("Max Sim."))
                break;
            if (lines[i].Contains("Credits"))
                foundCredits = true;
        }

        if (!foundCredits)
            missingCols.Add("Credits");

        int rows = 0;
        bool anyMissing = false;
        for (int i = start + 1; i < lines.Count; i++)
        {
            var s = lines[i];
            if (IsNextSection(s, "SimOverall")) break;
            if (s.Contains("Progressive base")) break;
            if (IsExcelError(s))
            {
                anyMissing = true;
                continue;
            }

            if (!s.Contains("Max Sim.")) continue;
            rows++;

            // Try to find credits + hits after
            // "(Bet N)" or "(Bet Configuration N)"
            var betMatch = Regex.Match(
                s,
                @"\(Bet\s+(?:Configuration\s+)?\d+\)");
            if (!betMatch.Success)
            {
                anyMissing = true;
                continue;
            }

            var rest = s[(betMatch.Index
                + betMatch.Length)..].Trim();
            // Strip garbled footnote chars
            rest = Regex.Replace(
                rest, @"[^\d\s.\-,]", "").Trim();
            var nums = rest.Split(' ',
                    StringSplitOptions
                        .RemoveEmptyEntries)
                .Count(t => Regex.IsMatch(
                    t, @"^\d"));
            if (nums >= 2) continue;

            // Values may be on the next line
            if (i + 1 < lines.Count
                && !lines[i + 1].Contains("Max Sim.")
                && !lines[i + 1].Contains(
                    "Progressive base")
                && !IsNextSection(
                    lines[i + 1], "SimOverall"))
            {
                var next = lines[i + 1];
                var nextNums = next.Split(' ',
                        StringSplitOptions
                            .RemoveEmptyEntries)
                    .Count(t => Regex.IsMatch(
                        t, @"^\d"));
                if (nextNums >= 2)
                {
                    i++;
                    continue;
                }
            }

            anyMissing = true;
        }

        var detail = $"{rows} bet"
                     + (rows != 1 ? "s" : "");
        if (anyMissing)
            detail += " (has missing values)";
        if (missingCols.Count > 0)
            detail += " (missing columns: "
                + string.Join(", ", missingCols)
                + ")";
        return rows == 0
            ? SectionResult.Missing
            : anyMissing || missingCols.Count > 0
                ? SectionResult.Partial(detail)
                : SectionResult.Present(detail);
    }

    // =================================================================
    // Shared helpers
    // =================================================================

    /// <summary>
    /// Checks a header line for required column keywords
    /// and returns the names of any that are missing.
    /// </summary>
    private static List<string> FindMissingColumns(
        string headerLine,
        string[] requiredKeywords)
    {
        var missing = new List<string>();
        foreach (var kw in requiredKeywords)
        {
            if (!headerLine.Contains(kw))
            {
                missing.Add(kw);
            }
        }

        return missing;
    }

    /// <summary>
    /// Infers the expected column count from data rows
    /// by taking the max token count. The longest row
    /// defines the "complete" width â€” shorter rows have
    /// missing values.
    /// </summary>
    private static int InferExpectedCols(
        List<int> tokenCounts)
    {
        if (tokenCounts.Count == 0) return 0;
        // Ignore single-token overflow lines
        var valid = tokenCounts
            .Where(c => c >= 2).ToList();
        if (valid.Count == 0) return 0;
        return valid.Max();
    }

    /// <summary>
    /// Returns true if the line looks like the start of
    /// a different section, so callers know to stop.
    /// </summary>
    private static bool IsNextSection(
        string line, string currentSection)
    {
        // General section boundary markers
        if (line == "Game Summary"
            && currentSection != "GameSummary")
            return true;
        if (line.Contains("Symbol conversion table")
            && currentSection != "SymbolSet")
            return true;
        if ((line.Contains("Symbol Enum")
             && line.Contains("Abstract"))
            && currentSection != "SymbolSet")
            return true;
        if (line == "Bet Configuration Table"
            && currentSection != "Bet Configuration")
            return true;
        if (line.StartsWith("Bet Configuration")
            && line.Contains("Lines")
            && line.Contains("Credits")
            && currentSection != "Bet Configuration")
            return true;
        if (line.Contains("Progressive Handling:")
            && currentSection != "Progressive")
            return true;
        if (line.Contains("Confidence Interval")
            && currentSection != "CI")
            return true;
        if (line.Contains("Regular Wins sorted")
            && currentSection != "PayCombos")
            return true;
        if (line.Contains(
                "Maximum Liability Ranges")
            && currentSection != "MaxLiability")
            return true;
        if (line.Contains("Pulls to Hit for")
            && currentSection != "PullsToHit")
            return true;
        if ((line.Contains(
                    "Simulated Overall Maximum")
                || line.Contains("Max Sim."))
            && currentSection != "SimOverall")
            return true;

        return false;
    }

    /// <summary>
    /// Parses column types from the Symbol Set header.
    /// E=Enum, C=Code, T=Text
    /// </summary>
    private static List<char> ParseSymColTypes(
        string headerLine)
    {
        var cols = new List<char>();
        if (Regex.IsMatch(
                headerLine, @"Symbol\s+Enum"))
            cols.Add('E');
        if (Regex.IsMatch(
                headerLine, @"Abstract(\s+Name)?"))
            cols.Add('C');
        if (Regex.IsMatch(
                headerLine, @"Symbol\s+Name"))
            cols.Add('C');
        if (headerLine.Contains("Comment"))
            cols.Add('T');
        if (headerLine.Contains("Win Category"))
            cols.Add('T');
        return cols;
    }

    /// <summary>
    /// Returns true if the line looks like a Symbol Set
    /// data row (starts with digits or uppercase codes).
    /// </summary>
    private static bool IsSymbolDataRow(string s)
    {
        return Regex.IsMatch(s, @"^\d+\s+\w")
               || Regex.IsMatch(
                   s,
                   @"^\w[\w\d_]+\s+\d+\s+\w")
               || Regex.IsMatch(
                   s,
                   @"^[A-Z][A-Z0-9_]{0,5}"
                   + @"\s+[A-Z][A-Z0-9_]{0,5}$");
    }
}
