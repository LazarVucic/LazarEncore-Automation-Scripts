namespace Tests.Interfaces;

/// <summary>
/// Defines a contract for retrieving paytable configuration information from an EGM.
/// Implementations may use different mechanisms (UTP modules, direct EGM API, etc.)
/// to retrieve paytable data.
/// </summary>
public interface IPaytableConfiguration
{
    /// <summary>
    /// Gets all enabled paytable identifiers (EGV/AVV) for the current theme.
    /// </summary>
    /// <returns>A list of enabled paytable identifiers.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the paytable information cannot be retrieved.
    /// </exception>
    Task<List<string>> GetEnabledPaytablesAsync();
}
