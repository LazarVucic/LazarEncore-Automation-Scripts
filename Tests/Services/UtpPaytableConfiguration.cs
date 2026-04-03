namespace Tests.Services;

using Interfaces;
using Providers.StatusDatabase;

/// <summary>
/// UTP-based implementation of paytable configuration retrieval.
/// Uses StatusDatabase queries through ConfigurationStatusProvider.
/// </summary>
/// <param name="configurationProvider">Provider for EGM configuration data via UTP.</param>
public class UtpPaytableConfiguration(ConfigurationStatusProvider configurationProvider) : IPaytableConfiguration
{
    /// <inheritdoc/>
    public async Task<List<string>> GetEnabledPaytablesAsync()
    {
        return await configurationProvider.GetEnabledPaytablesAsync();
    }
}