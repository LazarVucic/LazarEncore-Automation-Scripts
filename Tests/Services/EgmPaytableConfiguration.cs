namespace Tests.Services;

using EgmClientsLite.Ascent;
using Interfaces;

/// <summary>
/// EGM-based implementation of paytable configuration retrieval.
/// Uses direct EGM API to retrieve enabled paytables from the active theme.
/// </summary>
/// <param name="egm">The EGM instance to query for paytable information.</param>
public class EgmPaytableConfiguration(AscentEgm egm) : IPaytableConfiguration
{
    /// <inheritdoc/>
    public Task<List<string>> GetEnabledPaytablesAsync()
    {
        var paytables = new List<string>();

        foreach (var theme in egm.ActiveTheme.EnabledGameVariations)
        {
            paytables.Add(theme.PaytableInfo.Paytable);
        }

        return Task.FromResult(paytables);
    }
}
