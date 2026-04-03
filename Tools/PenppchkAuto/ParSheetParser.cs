using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace PenppchkAuto;

/// <summary>
/// Parses IGT PAR-sheet PDF files to extract payout percentages, maximum odds,
/// and game configuration data required for the PENPPCHK regulatory document.
/// </summary>
public static class ParSheetParser
{
    // ── RTP "without Progressive" lines ─────────────────────────────────────────
    // Matches: "RTP without Progressive at Bet 1 : 86.23%"
    private static readonly Regex RtpNoProgBet = new(
        @"RTP\s+without\s+Progressive\s+at\s+Bet\s+(\d+)\s*[:\s]*([\d]+\.[\d]+)\s*%",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    // Matches: "RTP without Progressive at Bet Configuration 11 : 86.23%"
    private static readonly Regex RtpNoProgCfg = new(
        @"RTP\s+without\s+Progressive\s+at\s+Bet\s+Configuration\s+(\d+)\s*[:\s]*([\d]+\.[\d]+)\s*%",
        RegexOptions.IgnoreCase | RegexOptions.Singleline | RegexOptions.Compiled);

    // ── Base%  /  Inc%  /  Total% triples keyed by Bet or Bet Configuration ────
    // Matches: "Bet 1 87.73% 0.32% 88.05%" or "Bet Configuration 11 87.29% 0.91% 88.20%"
    private static readonly Regex TriplePatKeyed = new(
        @"(?:Bet\s+(\d+)|Bet\s+Configuration\s+(\d+))\s+([\d]+\.[\d]+)%\s+([\d]+\.[\d]+)%\s+([\d]+\.[\d]+)%",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // ── Game metadata ────────────────────────────────────────────────────────────
    private static readonly Regex GameTypeLine = new(
        @"Game\s*Type\s*:\s*(.+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex ReelsRe = new(
        @"(\d+)\s*Reels",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex LinesRe = new(
        @"(\d+)\s*Lines",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex MaxBetRe = new(
        @"Maximum\s+Bet\s*:\s*(\d+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // ── Pulls-to-Hit / Maximum Odds extraction ───────────────────────────────────
    private static readonly Regex PullsHdr = new(
        @"Pulls\s+to\s+Hit",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex BetLabel = new(
        @"Bet\s+(\d+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex CfgLabel = new(
        @"Bet\s+Configuration\s+(\d+)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // Generic number (possibly with thousands separators)
    private static readonly Regex NumPat = new(
        @"[0-9][0-9,]*(?:\.[0-9]+)?",
        RegexOptions.Compiled);

    // Full row matches inside a Pulls-to-Hit table
    private static readonly Regex RowBetRe = new(
        @"Bet\s+(\d+)\D+([0-9,]+)\s+([0-9]+(?:\.[0-9]+)?)%\s+([0-9,]+(?:\.[0-9]+)?)\s+([0-9]+(?:\.[0-9]+)?)%\s+([0-9]+(?:\.[0-9]+)?)%",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex RowCfgRe = new(
        @"Bet\s+Configuration\s+(\d+)\D+([0-9,]+)\s+([0-9]+(?:\.[0-9]+)?)%\s+([0-9,]+(?:\.[0-9]+)?)\s+([0-9]+(?:\.[0-9]+)?)%\s+([0-9]+(?:\.[0-9]+)?)%",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex MaxBaseValues = new(
        @"Maximum\s+Base\s+Values",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    // ── Public entry point ───────────────────────────────────────────────────────

    /// <summary>
    /// Parses the PAR-sheet PDF at <paramref name="path"/> and returns the
    /// extracted <see cref="ParSheetResult"/>.
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// Thrown when required data cannot be found in the document.
    /// </exception>
    public static ParSheetResult ParseDoc(string path, bool debug = false)
    {
        var text  = PdfToText(path);
        var rtpNo = ParseRtpNoProgressive(text);

        if (rtpNo.Count == 0)
        {
            throw new InvalidDataException(
                "No 'RTP without Progressive' values found.");
        }

        var minKey = rtpNo.MinBy(kv => kv.Value).Key;
        var maxKey = rtpNo.MaxBy(kv => kv.Value).Key;

        var triplesByKey = ParseTriplesByKey(text);
        if (triplesByKey.Count == 0)
        {
            throw new InvalidDataException("No Base/Inc/Total triples found.");
        }

        if (!triplesByKey.TryGetValue(minKey, out var minTriples)
            || minTriples.Count == 0)
        {
            throw new InvalidDataException(
                $"No triples for minimum key ({minKey}).");
        }

        var minBaseAtKey = minTriples.Min(t => t.Base);
        var payoutMin    = Math.Round(rtpNo[minKey] + minBaseAtKey, 4);

        if (!triplesByKey.TryGetValue(maxKey, out var maxTriples)
            || maxTriples.Count == 0)
        {
            throw new InvalidDataException(
                $"No triples for maximum key ({maxKey}).");
        }

        var baseHigh  = maxTriples.Max(t => t.Base);
        // Use max Inc when the document has a "Maximum Base Values" section,
        // otherwise use min Inc (mirrors the original Python logic).
        var incChoice = MaxBaseValues.IsMatch(text)
                        ? maxTriples.Max(t => t.Inc)
                        : maxTriples.Min(t => t.Inc);
        var payoutMax = Math.Round(rtpNo[maxKey] + baseHigh + incChoice, 4);

        var maxOdds = ComputeMaximumOdds(text, debug);

        var gtMatch  = GameTypeLine.Match(text);
        var typeLine = gtMatch.Success ? gtMatch.Groups[1].Value : string.Empty;

        var reelsMatch  = ReelsRe.Match(typeLine);
        var linesMatch  = LinesRe.Match(typeLine);
        var maxBetMatch = MaxBetRe.Match(text);

        int? reels  = reelsMatch.Success  ? int.Parse(reelsMatch.Groups[1].Value)  : null;
        int? lines  = linesMatch.Success  ? int.Parse(linesMatch.Groups[1].Value)  : null;
        int? maxBet = maxBetMatch.Success ? int.Parse(maxBetMatch.Groups[1].Value) : null;

        if (debug)
        {
            Console.WriteLine($"\n[DEBUG] {Path.GetFileName(path)}");
            Console.WriteLine(
                $" - RTP(no-prog): {string.Join(", ", rtpNo.Select(kv => $"{kv.Key}={kv.Value}"))}");
            Console.WriteLine(
                $" - MIN key: {minKey}, lowest Base% at min key = {minBaseAtKey} → Payout MIN = {payoutMin}");
            Console.WriteLine(
                $" - MAX key: {maxKey}, highest Base% at max key = {baseHigh},"
                + $" inc% choice = {incChoice} → Payout MAX = {payoutMax}");
            Console.WriteLine(
                $" - Reels/Lines: {reels}/{lines}; MaxBet={maxBet}");
            Console.WriteLine($" - Maximum Odds (rounded): {maxOdds}");
        }

        return new ParSheetResult(
            DatatableId:   Path.GetFileNameWithoutExtension(path),
            PayoutMin:     payoutMin,
            PayoutMax:     payoutMax,
            MinKey:        minKey,
            MaxKey:        maxKey,
            MaxOdds:       maxOdds,
            NumberOfReels: reels,
            NumberOfLines: lines,
            MaxBet:        maxBet,
            SourceFile:    Path.GetFileName(path));
    }

    // ── Private helpers ──────────────────────────────────────────────────────────

    /// <summary>Extracts all text content from every page of a PDF file.</summary>
    private static string PdfToText(string path)
    {
        var sb = new StringBuilder();
        using var reader = new PdfReader(path);
        using var doc    = new PdfDocument(reader);

        for (int i = 1; i <= doc.GetNumberOfPages(); i++)
        {
            var strategy = new SimpleTextExtractionStrategy();
            sb.AppendLine(
                PdfTextExtractor.GetTextFromPage(doc.GetPage(i), strategy));
        }

        return sb.ToString();
    }

    /// <summary>
    /// Parses all "RTP without Progressive at Bet N : XX.XXXX%" lines,
    /// returning a mapping of bet-key → RTP value.
    /// Falls back to "Bet Configuration N" form if the plain-bet form is absent.
    /// </summary>
    private static Dictionary<int, double> ParseRtpNoProgressive(string text)
    {
        var result = new Dictionary<int, double>();

        foreach (Match m in RtpNoProgBet.Matches(text))
        {
            result[int.Parse(m.Groups[1].Value)] =
                double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
        }

        if (result.Count == 0)
        {
            foreach (Match m in RtpNoProgCfg.Matches(text))
            {
                result[int.Parse(m.Groups[1].Value)] =
                    double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            }
        }

        return result;
    }

    private sealed record Triple(double Base, double Inc, double Total);

    /// <summary>
    /// Parses Base%/Inc%/Total% triples grouped by their bet key.
    /// Both "Bet N" and "Bet Configuration N" forms are handled.
    /// </summary>
    private static Dictionary<int, List<Triple>> ParseTriplesByKey(string text)
    {
        var result = new Dictionary<int, List<Triple>>();

        foreach (Match m in TriplePatKeyed.Matches(text))
        {
            var keyStr = m.Groups[1].Success
                         ? m.Groups[1].Value
                         : m.Groups[2].Value;

            var key    = int.Parse(keyStr);
            var triple = new Triple(
                Base:  double.Parse(m.Groups[3].Value, CultureInfo.InvariantCulture),
                Inc:   double.Parse(m.Groups[4].Value, CultureInfo.InvariantCulture),
                Total: double.Parse(m.Groups[5].Value, CultureInfo.InvariantCulture));

            if (!result.TryGetValue(key, out var list))
            {
                result[key] = list = [];
            }

            list.Add(triple);
        }

        return result;
    }

    /// <summary>
    /// Locates the first "Pulls to Hit" row anywhere in the document and
    /// returns the odds value (column 4 of the row). Returns null if not found.
    /// </summary>
    private static double? FindFirstPullsAnywhere(string text)
    {
        // Replace non-breaking spaces so they don't break token matching.
        var s           = text.Replace('\u00A0', ' ');
        var headerMatch = PullsHdr.Match(s);

        if (headerMatch.Success)
        {
            var start  = headerMatch.Index + headerMatch.Length;
            var len    = Math.Min(8000, s.Length - start);
            var window = s.Substring(start, len);

            // Try a full structured row first (most reliable).
            var mb = RowBetRe.Match(window);
            if (mb.Success)
            {
                return ToFloat(mb.Groups[4].Value);
            }

            var mc = RowCfgRe.Match(window);
            if (mc.Success)
            {
                return ToFloat(mc.Groups[4].Value);
            }

            // Fall back to the 3rd number after the first bet label.
            var mbl = BetLabel.Match(window);
            if (mbl.Success)
            {
                var chunk = window.Substring(
                    mbl.Index, Math.Min(2000, window.Length - mbl.Index));
                var nums = NumPat.Matches(chunk);
                if (nums.Count >= 3)
                {
                    return ToFloat(nums[2].Value);
                }
            }

            var mcl = CfgLabel.Match(window);
            if (mcl.Success)
            {
                var chunk = window.Substring(
                    mcl.Index, Math.Min(2000, window.Length - mcl.Index));
                var nums = NumPat.Matches(chunk);
                if (nums.Count >= 3)
                {
                    return ToFloat(nums[2].Value);
                }
            }
        }

        // Fallback: search from the very start of the document.
        var mblFb = BetLabel.Match(s);
        if (mblFb.Success)
        {
            var chunk = s.Substring(
                mblFb.Index, Math.Min(2000, s.Length - mblFb.Index));
            var mb = RowBetRe.Match(chunk);
            if (mb.Success)
            {
                return ToFloat(mb.Groups[4].Value);
            }

            var nums = NumPat.Matches(chunk);
            if (nums.Count >= 3)
            {
                return ToFloat(nums[2].Value);
            }
        }

        var mclFb = CfgLabel.Match(s);
        if (mclFb.Success)
        {
            var chunk = s.Substring(
                mclFb.Index, Math.Min(2000, s.Length - mclFb.Index));
            var mc = RowCfgRe.Match(chunk);
            if (mc.Success)
            {
                return ToFloat(mc.Groups[4].Value);
            }

            var nums = NumPat.Matches(chunk);
            if (nums.Count >= 3)
            {
                return ToFloat(nums[2].Value);
            }
        }

        return null;
    }

    private static int? ComputeMaximumOdds(string text, bool debug)
    {
        var pulls = FindFirstPullsAnywhere(text);
        if (pulls is null)
        {
            if (debug)
            {
                Console.WriteLine(
                    "  [ODDS] Could not find first 'Pulls to Hit' row → MaxOdds=null");
            }

            return null;
        }

        return (int)Math.Round(pulls.Value);
    }

    private static double? ToFloat(string s)
    {
        return double.TryParse(
            s.Replace(",", string.Empty),
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out var v)
            ? v
            : null;
    }
}
