namespace Tests.Providers.StatusDatabase;

using Facades;
using Interfaces;

/// <summary>
/// Base class for providers that query the StatusDatabase.
/// Provides common functionality for retrieving typed status values.
/// </summary>
/// <param name="statusDatabaseFacade">Facade for querying game status properties.</param>
public abstract class StatusDatabaseProviderBase(StatusDatabaseFacade statusDatabaseFacade)
    : IProvider
{
    /// <summary>
    /// Gets the StatusDatabase facade used for querying game status properties.
    /// </summary>
    protected StatusDatabaseFacade StatusDatabaseFacade { get; } = statusDatabaseFacade 
        ?? throw new ArgumentNullException(nameof(statusDatabaseFacade));

    /// <summary>
    /// Helper method to retrieve a typed value from the StatusDatabase.
    /// </summary>
    /// <typeparam name="T">The type of value to retrieve.</typeparam>
    /// <param name="path">The StatusDatabase path.</param>
    /// <returns>The typed value.</returns>
    protected async Task<T> GetStatusValueAsync<T>(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path cannot be null or empty.", nameof(path));

        // Extract property name from path (after last '.')
        var lastDot = path.LastIndexOf('.');
        var propertyName = lastDot >= 0 ? path[(lastDot + 1)..] : path;

        return await StatusDatabaseFacade.GetStatusValueAsync<T>(path, propertyName);
    }
}
