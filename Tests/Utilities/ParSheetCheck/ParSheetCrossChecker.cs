namespace Tests.Utilities.ParSheetCheck;

using System.Text.RegularExpressions;
using Models;

/// <summary>
/// Cross-checks item counts across all PAR-sheet results
/// and downgrades any file with fewer items than the batch
/// maximum to PARTIAL.
/// </summary>
public static class ParSheetCrossChecker
{
    public static void CrossCheck(List<ParSheetFileResult> results)
    {
        foreach (var sec in ParSheetChecker.SectionKeys)
        {
            var counts = new Dictionary<string, int>();
            foreach (var entry in results)
            {
                if (!entry.Sections.TryGetValue(sec, out var sr)) continue;
                if (sr.Status == SectionStatus.Missing) continue;
                var n = ExtractCount(sr.Detail);
                if (n.HasValue)
                {
                    counts[entry.FileName] = n.Value;
                }
            }

            if (counts.Count < 2) continue;
            int maxCount = counts.Values.Max();

            foreach (var entry in results)
            {
                if (!counts.TryGetValue(entry.FileName, out int n)
                    || n >= maxCount)
                {
                    continue;
                }

                var sr = entry.Sections[sec];
                var warning = $"[!] {n} vs max {maxCount}";
                var detail = string.IsNullOrEmpty(sr.Detail)
                    ? warning
                    : $"{sr.Detail}\n{warning}";
                var status = sr.Status == SectionStatus.Present
                    ? SectionStatus.Partial
                    : sr.Status;
                entry.Sections[sec] = new SectionResult(status, detail);
            }
        }
    }

        private static int? ExtractCount(string detail)
    {
        var m = Regex.Match(detail, @"\b(\d+)\b");
        return m.Success ? int.Parse(m.Groups[1].Value) : null;
    }
}
