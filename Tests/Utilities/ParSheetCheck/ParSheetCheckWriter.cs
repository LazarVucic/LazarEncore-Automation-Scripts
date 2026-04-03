namespace Tests.Utilities.ParSheetCheck;

using System.Text.RegularExpressions;
using ClosedXML.Excel;
using Models;

/// <summary>
/// Writes a colour-coded Excel results workbook for the PAR-sheet completeness
/// checker — PRESENT = green, PARTIAL = yellow, MISSING = red.
/// </summary>
public static class ParSheetCheckWriter
{
    private const string Green  = "#00B050";
    private const string Yellow = "#FFFF00";
    private const string Red    = "#FF0000";
    private const string Blue   = "#4472C4";

    /// <summary>
    /// Creates (or overwrites) the output workbook at <paramref name="outputPath"/>.
    /// </summary>
    /// <param name="results">All file results, including cross-check warnings.</param>
    /// <param name="outputPath">Absolute path for the output .xlsx file.</param>

    public static void Write(
        List<ParSheetFileResult> results,
        string outputPath)
    {
        ParSheetCrossChecker.CrossCheck(results);
        var dir = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Results");

        // ── Header row ─────────────────────────────────────────────────────

        var headers = new List<string> { "Filename", "Overall" };
        headers.AddRange(
            ParSheetChecker.SectionKeys.Select(k => ParSheetChecker.SectionLabels[k]));

        for (int c = 0; c < headers.Count; c++)
        {
            var cell = ws.Cell(1, c + 1);
            cell.Value = headers[c];
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml(Blue);
            cell.Style.Font.FontColor       = XLColor.White;
            cell.Style.Font.Bold            = true;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Alignment.WrapText   = true;
        }

        // ── Data rows ──────────────────────────────────────────────────────

        for (int r = 0; r < results.Count; r++)
        {
            var entry = results[r];
            bool allPresent = entry.Sections.Values.All(
                sr => sr.Status == SectionStatus.Present);
            string overall = allPresent ? "PASS" : "FAIL";

            int row = r + 2;
            SetCell(ws.Cell(row, 1), entry.FileName, hexColor: null);
            SetCell(ws.Cell(row, 2), overall, allPresent ? Green : Red);

            for (int c = 0; c < ParSheetChecker.SectionKeys.Length; c++)
            {
                var key = ParSheetChecker.SectionKeys[c];
                var sr = entry.Sections.GetValueOrDefault(
                    key, new SectionResult(SectionStatus.Missing));
                var statusText = sr.Status.ToString().ToUpperInvariant();
                var text = string.IsNullOrEmpty(sr.Detail)
                    ? statusText
                    : $"{statusText}\n{sr.Detail}";

                string? color = sr.Status switch
                {
                    SectionStatus.Present => Green,
                    SectionStatus.Partial => Yellow,
                    SectionStatus.Missing => Red,
                    _ => null,
                };

                SetCell(ws.Cell(row, c + 3), text, color);
            }
        }

        // ── Formatting ─────────────────────────────────────────────────────

        ws.Columns().AdjustToContents(minWidth: 10, maxWidth: 42);
        ws.SheetView.FreezeRows(1);
        ws.SheetView.FreezeColumns(1);
        ws.Row(1).Height = 45;

        wb.SaveAs(outputPath);
        Console.WriteLine($"\nResults saved to: {Path.GetFullPath(outputPath)}");
    }

    private static void SetCell(IXLCell cell, string value, string? hexColor)
    {
        cell.Value = value;
        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        cell.Style.Alignment.Vertical   = XLAlignmentVerticalValues.Top;
        cell.Style.Alignment.WrapText   = true;

        if (hexColor is not null)
        {
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml(hexColor);
            cell.Style.Font.Bold = true;
        }
    }
}
