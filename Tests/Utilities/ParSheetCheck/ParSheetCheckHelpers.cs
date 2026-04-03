namespace Tests.Utilities.ParSheetCheck;

using System.Text.RegularExpressions;

// Shared utility methods used by multiple section checkers.
public static partial class ParSheetChecker
{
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
