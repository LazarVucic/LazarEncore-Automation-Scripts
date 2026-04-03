namespace Tests.Providers;

using Facades;
using Interfaces;

/// <summary>
/// Provides paytable and game variation information from the EGM.
/// </summary>
/// <param name="saeFacade">Facade for querying SAE Utp module.</param>
public class PaytableProvider(SaeFacade saeFacade) : IProvider
{
    private const string EgvIdentifierProperty = "EgvIdentifier";

    /// <summary>
    /// Retrieves the currently active paytable identifier (EGV) from the EGM.
    /// </summary>
    /// <returns>The EGV identifier string of the active paytable.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the paytable information cannot be retrieved.
    /// </exception>
    public async Task<string> GetActivePaytableAsync()
    {
        var jsonArray = (await saeFacade.GetActivePaytableInstancesAsync()).AsArray();
        var paytable = jsonArray[0]?[EgvIdentifierProperty]?.GetValue<string>()
            ?? throw new InvalidOperationException("Paytable not found in the response.");
        
        return paytable;
    }
}
