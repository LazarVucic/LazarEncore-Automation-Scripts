namespace Tests;

using Configuration.ParSheetCheck;
using Microsoft.Extensions.Configuration;
using Models;
using Utilities.ParSheetCheck;

/// <summary>
/// Checks IGT AVV PAR-sheet documents for required
/// sections and writes a colour-coded completeness report.
/// </summary>
/// <remarks>
/// <para>
/// This test is an offline utility — it does not require
/// an EGM or UTP connection. It reads all supported
/// PAR-sheet files (.pdf, .xlsx) from the directory
/// configured in
/// <c>Configuration/ParSheetCheck/ParSheetCheckSettings.json</c>
/// and writes a colour-coded Excel workbook with a
/// PRESENT / PARTIAL / MISSING status for each of
/// the 12 required sections.
/// </para>
/// <para>
/// Set <c>ParSheetDirectory</c> in
/// <c>Configuration/ParSheetCheck/ParSheetCheckSettings.json</c>
/// to the folder containing the PAR-sheet files, then run:
/// <c>dotnet run --project Tests -- --where "cat==ParSheetCheck"</c>
/// </para>
/// </remarks>
[TestFixture]
[Category("ParSheetCheck")]
internal class ParSheetCheckTest
{
    private static readonly string[] SupportedExtensions =
        [".pdf", ".xlsx", ".xls"];

    private ParSheetCheckSettings settings = null!;

    /// <summary>
    /// Loads and validates configuration before
    /// the test runs.
    /// </summary>
    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        settings = LoadSettings();

        Assert.That(
            settings.ParSheetDirectory,
            Is.Not.Null.And.Not.Empty,
            "ParSheetDirectory is not set in "
            + "Configuration/ParSheetCheck/"
            + "ParSheetCheckSettings.json.");

        Assert.That(
            Directory.Exists(settings.ParSheetDirectory),
            Is.True,
            "ParSheetDirectory does not exist: "
            + $"'{settings.ParSheetDirectory}'");
    }

    /// <summary>
    /// Checks every supported PAR-sheet file in
    /// <see cref="ParSheetCheckSettings.ParSheetDirectory"/>,
    /// writes a colour-coded results workbook, and fails
    /// only if any file could not be read at all.
    /// </summary>
    [Test]
    public void CheckAllParSheets()
    {
        var outputFileName =
            Path.GetFileName(settings.ResolveOutputFile());

        var files = Directory
            .GetFiles(settings.ParSheetDirectory)
            .Where(f => SupportedExtensions.Contains(
                Path.GetExtension(f).ToLowerInvariant()))
            .Where(f => Path.GetFileName(f).StartsWith(
                "AVV", StringComparison.OrdinalIgnoreCase))
            .Where(f => !Path.GetFileName(f).Equals(
                outputFileName,
                StringComparison.OrdinalIgnoreCase))
            .OrderBy(f => f)
            .ToList();

        Assert.That(
            files,
            Is.Not.Empty,
            "No supported files found in "
            + $"'{settings.ParSheetDirectory}'.");

        var results = new List<ParSheetFileResult>();

        foreach (var path in files)
        {
            var fileName = Path.GetFileName(path);
            TestContext.Out.WriteLine(
                $"\nChecking: {fileName}");

            var ext = Path.GetExtension(path)
                .ToLowerInvariant();
            var sections = ext switch
            {
                ".pdf" =>
                    ParSheetChecker.CheckPdf(path),
                _ =>
                    ParSheetChecker.CheckXlsx(path),
            };

            results.Add(
                new ParSheetFileResult(
                    fileName, sections));

            bool allPresent = sections.Values.All(
                sr => sr.Status == SectionStatus.Present);
            TestContext.Out.WriteLine(
                "  Overall: "
                + (allPresent ? "PASS" : "FAIL"));

            foreach (var key in ParSheetChecker.SectionKeys)
            {
                var sr = sections.GetValueOrDefault(
                    key,
                    new SectionResult(
                        SectionStatus.Missing));
                var ind = sr.Status switch
                {
                    SectionStatus.Present => "OK",
                    SectionStatus.Partial => "~~",
                    _ => "XX",
                };
                var det =
                    string.IsNullOrEmpty(sr.Detail)
                        ? ""
                        : $" [{sr.Detail}]";
                TestContext.Out.WriteLine(
                    $"  [{ind}] "
                    + $"{ParSheetChecker.SectionLabels[key],-30} "
                    + $"{sr.Status.ToString().ToUpperInvariant()}"
                    + det);
            }
        }

        if (results.Count > 0)
        {
            var outPath = settings.ResolveOutputFile();
            Console.WriteLine(
                $"Writing {results.Count} result(s) to: "
                + outPath);
            ParSheetCheckWriter.Write(results, outPath);
            TestContext.Out.WriteLine(
                $"\nResults saved to: {outPath}");
        }
    }

    private static ParSheetCheckSettings LoadSettings()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(
                TestContext.CurrentContext.TestDirectory)
            .AddJsonFile(
                Path.Combine(
                    "Configuration",
                    "ParSheetCheck",
                    "ParSheetCheckSettings.json"),
                optional: false)
            .Build();

        return configuration
                   .Get<ParSheetCheckSettings>()
               ?? throw new InvalidOperationException(
                   "Failed to load "
                   + "ParSheetCheckSettings.");
    }
}
