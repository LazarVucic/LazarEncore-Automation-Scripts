using PenppchkAuto;

// ── Argument parsing ─────────────────────────────────────────────────────────
var debug   = false;
var outFile = "penppchk_results.xlsx";
var fileArgs = new List<string>();

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--debug":
            debug = true;
            break;

        case "--out" when i + 1 < args.Length:
            outFile = args[++i];
            break;

        default:
            if (!args[i].StartsWith("--", StringComparison.Ordinal))
            {
                fileArgs.Add(args[i]);
            }

            break;
    }
}

// ── Collect input files ──────────────────────────────────────────────────────
var files = fileArgs.Count > 0
    ? fileArgs
    : [.. Directory.GetFiles(Directory.GetCurrentDirectory(), "AVV*.pdf")];

if (files.Count == 0)
{
    Console.WriteLine(
        "Usage: PenppchkAuto [AVV*.pdf ...] [--out results.xlsx] [--debug]");
    Console.WriteLine(
        "  No files provided and no AVV*.pdf found in the current directory.");
    return;
}

Console.WriteLine($"Processing {files.Count} file(s)...\n");

// ── Parse each PDF ───────────────────────────────────────────────────────────
var rows = new List<ParSheetResult>();

foreach (var f in files)
{
    if (!File.Exists(f))
    {
        Console.WriteLine($"[WARN] File not found: {f}");
        continue;
    }

    try
    {
        var result = ParSheetParser.ParseDoc(f, debug);
        rows.Add(result);

        Console.WriteLine(
            $"{result.DatatableId}: "
            + $"Payout% Min={result.PayoutMin:F4} (Key {result.MinKey}), "
            + $"Payout% Max={result.PayoutMax:F4} (Key {result.MaxKey}), "
            + $"MaxOdds={result.MaxOdds?.ToString() ?? "N/A"}, "
            + $"{result.NumberOfReels?.ToString() ?? "?"} Reels, "
            + $"{result.NumberOfLines?.ToString() ?? "?"} Lines, "
            + $"MaxBet={result.MaxBet?.ToString() ?? "?"}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[ERROR] {Path.GetFileName(f)}: {ex.Message}");

        if (debug)
        {
            Console.WriteLine(ex.StackTrace);
        }
    }
}

if (rows.Count == 0)
{
    Console.WriteLine("\nNo results compiled.");
    return;
}

// ── Write output ─────────────────────────────────────────────────────────────
ExcelWriter.Write(rows, outFile);
