namespace Tests.Utilities.ParSheet;

using Models;
using ClosedXML.Excel;
using System.Globalization;
using System.Text;

/// <summary>
/// Writes a collection of <see cref="ParSheetResult"/> rows to an Excel workbook (.xlsx).
/// Falls back to CSV when the Excel write fails.
/// </summary>
public static class ParSheetExcelWriter
{
    private static readonly string[] Headers =
    [
        "Datatable I.D.",
        "Payout % Minimum",
        "Payout % Maximum",
        "Min Key (used)",
        "Max Key (used)",
        "Maximum Odds",
        "Number of Reels",
        "Number of Lines",
        "Max Bet",
        "Source File",
    ];

    /// <summary>
    /// Saves all results to <paramref name="outPath"/> as an .xlsx workbook.
    /// If the Excel write fails, a .csv fallback is written instead.
    /// </summary>
    /// <param name="rows">Results to serialize.</param>
    /// <param name="outPath">Destination file path (should end with .xlsx).</param>
    public static void Write(
        IReadOnlyList<ParSheetResult> rows, string outPath)
    {
        try
        {
            // Ensure the destination directory exists.
            var dir = Path.GetDirectoryName(outPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            WriteExcel(rows, outPath);
            Console.WriteLine($"[Penppchk] Saved Excel: {Path.GetFullPath(outPath)}");
            TestContext.Out.WriteLine($"Saved Excel: {Path.GetFullPath(outPath)}");
        }
        catch (Exception ex)
        {
            var warn = $"[WARN] Could not write Excel ({ex.Message}). Falling back to CSV.";
            Console.WriteLine(warn);
            TestContext.Out.WriteLine(warn);

            var csvPath = Path.ChangeExtension(outPath, ".csv");
            WriteCsv(rows, csvPath);

            Console.WriteLine($"[Penppchk] Saved CSV: {Path.GetFullPath(csvPath)}");
            TestContext.Out.WriteLine($"Saved CSV: {Path.GetFullPath(csvPath)}");
        }
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private static void WriteExcel(
        IReadOnlyList<ParSheetResult> rows, string outPath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Results");

        // Header row
        for (int c = 0; c < Headers.Length; c++)
        {
            ws.Cell(1, c + 1).Value = Headers[c];
        }

        ws.Row(1).Style.Font.Bold = true;

        // Data rows
        for (int r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            int xl  = r + 2;

            ws.Cell(xl, 1).Value  = row.DatatableId;
            ws.Cell(xl, 2).Value  = row.PayoutMin;
            ws.Cell(xl, 3).Value  = row.PayoutMax;
            ws.Cell(xl, 4).Value  = row.MinKey;
            ws.Cell(xl, 5).Value  = row.MaxKey;

            if (row.MaxOdds.HasValue)
            {
                ws.Cell(xl, 6).Value = row.MaxOdds.Value;
            }

            if (row.NumberOfReels.HasValue)
            {
                ws.Cell(xl, 7).Value = row.NumberOfReels.Value;
            }

            if (row.IsMultiway)
            {
                ws.Cell(xl, 8).Value = "Multiway";
            }
            else if (row.NumberOfLines.HasValue)
            {
                ws.Cell(xl, 8).Value = row.NumberOfLines.Value;
            }

            if (row.MaxBet.HasValue)
            {
                ws.Cell(xl, 9).Value = row.MaxBet.Value;
            }

            ws.Cell(xl, 10).Value = row.SourceFile;
        }

        // Format payout columns to 4 decimal places
        ws.Column(2).Style.NumberFormat.Format = "0.0000";
        ws.Column(3).Style.NumberFormat.Format = "0.0000";
        ws.Columns().AdjustToContents();

        wb.SaveAs(outPath);
    }

    private static void WriteCsv(
        IReadOnlyList<ParSheetResult> rows, string csvPath)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", Headers));

        foreach (var r in rows)
        {
            sb.AppendLine(string.Join(",",
            [
                r.DatatableId,
                r.PayoutMin.ToString("F4", CultureInfo.InvariantCulture),
                r.PayoutMax.ToString("F4", CultureInfo.InvariantCulture),
                r.MinKey.ToString(CultureInfo.InvariantCulture),
                r.MaxKey.ToString(CultureInfo.InvariantCulture),
                r.MaxOdds?.ToString()       ?? string.Empty,
                r.NumberOfReels?.ToString() ?? string.Empty,
                r.NumberOfLines?.ToString() ?? string.Empty,
                r.MaxBet?.ToString()        ?? string.Empty,
                r.SourceFile,
            ]));
        }

        File.WriteAllText(csvPath, sb.ToString(), Encoding.UTF8);
    }
}
