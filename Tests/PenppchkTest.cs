namespace Tests;

using Configuration.Penppchk;
using Microsoft.Extensions.Configuration;
using Models;
using Utilities.ParSheet;

/// <summary>
/// Parses IGT PAR-sheet PDFs and writes a PENPPCHK results workbook.
/// </summary>
/// <remarks>
/// <para>
/// This test is an offline utility — it does not require an EGM or UTP connection.
/// It reads all <c>AVV*.pdf</c> files from the directory configured in
/// <c>Configuration/Penppchk/PenppchkSettings.json</c> and writes an Excel file
/// containing Payout % Min/Max, Maximum Odds, Number of Reels, Lines, and Max Bet
/// for each datatable.
/// </para>
/// <para>
/// Set <c>ParSheetDirectory</c> in <c>Configuration/Penppchk/PenppchkSettings.json</c>
/// to the folder containing the PAR-sheet PDFs, then run <c>ParseAllParSheets</c>
/// from Test Explorer or with:
/// <c>dotnet run --project Tests -- --where "cat==Penppchk"</c>
/// </para>
/// </remarks>
[TestFixture]
[Category("Penppchk")]
internal class PenppchkTest
{
    #region Fields

    private PenppchkSettings settings = null!;

    #endregion

    #region Setup / Teardown

    /// <summary>Loads and validates configuration before the test runs.</summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        settings = LoadSettings();

        Assert.That(
            settings.ParSheetDirectory,
            Is.Not.Null.And.Not.Empty,
            "ParSheetDirectory is not set in Configuration/Penppchk/PenppchkSettings.json.");

        Assert.That(
            Directory.Exists(settings.ParSheetDirectory),
            Is.True,
            $"ParSheetDirectory does not exist: '{settings.ParSheetDirectory}'");
    }

    #endregion

    #region Test Methods

    /// <summary>
    /// Parses every <c>AVV*.pdf</c> in <see cref="PenppchkSettings.ParSheetDirectory"/>,
    /// logs each result, and writes the combined workbook to
    /// <see cref="PenppchkSettings.OutputFile"/>.
    /// </summary>
    [Test]
    public void ParseAllParSheets()
    {
        var pdfs = Directory
            .GetFiles(settings.ParSheetDirectory, "AVV*.pdf")
            .OrderBy(p => p)
            .ToList();

        Assert.That(
            pdfs,
            Is.Not.Empty,
            $"No AVV*.pdf files found in '{settings.ParSheetDirectory}'.");

        var results = new List<ParSheetResult>();
        var errors  = new List<string>();

        foreach (var pdfPath in pdfs)
        {
            try
            {
                var result = ParSheetParser.ParseDoc(pdfPath);
                results.Add(result);

                TestContext.Out.WriteLine(
                    $"{result.DatatableId}: "
                    + $"Payout% Min={result.PayoutMin:F4} (Key {result.MinKey})  "
                    + $"Payout% Max={result.PayoutMax:F4} (Key {result.MaxKey})  "
                    + $"MaxOdds={result.MaxOdds?.ToString() ?? "N/A"}  "
                    + $"Reels={result.NumberOfReels?.ToString() ?? "?"}  "
                    + $"Lines={(result.IsMultiway ? "Multiway" : result.NumberOfLines?.ToString() ?? "?")}  "
                    + $"MaxBet={result.MaxBet?.ToString() ?? "?"}");
            }
            catch (Exception ex)
            {
                var msg = $"[ERROR] {Path.GetFileName(pdfPath)}: {ex.Message}";
                errors.Add(msg);
                TestContext.Out.WriteLine(msg);
            }
        }

        if (results.Count > 0)
        {
            var resolvedOutput = settings.ResolveOutputFile();
            Console.WriteLine(
                $"[Penppchk] Writing {results.Count} result(s) to: "
                + Path.GetFullPath(resolvedOutput));
            ParSheetExcelWriter.Write(results, resolvedOutput);
        }

        Assert.That(
            errors,
            Is.Empty,
            $"{errors.Count} file(s) failed to parse:\n{string.Join("\n", errors)}");
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Loads <see cref="PenppchkSettings"/> from
    /// <c>Configuration/Penppchk/PenppchkSettings.json</c> in the test output
    /// directory.
    /// </summary>
    private static PenppchkSettings LoadSettings()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile(
                Path.Combine("Configuration", "Penppchk", "PenppchkSettings.json"),
                optional: false)
            .Build();

        return configuration.Get<PenppchkSettings>()
            ?? throw new InvalidOperationException(
                "Failed to load PenppchkSettings from PenppchkSettings.json.");
    }

    #endregion
}
