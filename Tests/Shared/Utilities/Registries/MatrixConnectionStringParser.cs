namespace Tests.Shared.Utilities.Registries;

using System.Text.RegularExpressions;

/// <summary>
/// Utility class for extracting specific data from Matrix connection strings.
/// </summary>
public static class MatrixConnectionStringParser
{
    /// <summary>
    /// Extracts the theme name from a Matrix connection string.
    /// </summary>
    /// <param name="connectionString">
    /// The Matrix connection string to parse. Example: <c>"1  ASCENT THEME To ASCENT  from  ASCENT THEME  RED HOTTIE GRAND 3R9L DRS (RDZ)"</c>.
    /// </param>
    /// <returns>
    /// The extracted theme name, which is typically the last segment of the connection string. Example: <c>"RED HOTTIE GRAND 3R9L DRS (RDZ)"</c>.
    /// </returns>
    /// <exception cref="System.ArgumentException">Thrown if the connection string is null or empty.</exception>
    public static string ExtractThemeNameFromConnectionString(string connectionString)
    {
        var parts = connectionString.Trim().Split("  ", StringSplitOptions.RemoveEmptyEntries);
        return parts[^1];
    }

    /// <summary>
    /// Extracts the paytable code (AVV number) from a Matrix connection string.
    /// </summary>
    /// <param name="connectionString">
    /// The Matrix connection string to parse. Example: <c>"1  BASE PGM To PTBL  to  AVP_SLOT  AVV071064  C"</c>.
    /// </param>
    /// <returns>
    /// The AVV paytable code (e.g., <c>"AVV071064"</c>) if found; otherwise, an empty string.
    /// </returns>
    public static string ExtractPaytableNameFromConnectionString(string connectionString)
    {
        var match = Regex.Match(connectionString, @"AVV\d{6}");
        return match.Value;
    }
}
