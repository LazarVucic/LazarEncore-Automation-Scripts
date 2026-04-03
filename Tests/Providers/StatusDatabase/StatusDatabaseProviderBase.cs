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

    /// <summary>
    /// Retrieves a typed value from the StatusDatabase by trying multiple paths in sequence.
    /// This method supports different UTP versions where the same property may exist at different paths.
    /// Paths are tried in order until one succeeds.
    /// </summary>
    /// <typeparam name="T">The type of value to retrieve.</typeparam>
    /// <param name="paths">Array of StatusDatabase paths to try in order.</param>
    /// <returns>The typed value from the first successful path.</returns>
    /// <exception cref="ArgumentException">Thrown if no paths are provided.</exception>
    /// <exception cref="InvalidOperationException">Thrown if none of the paths contain the requested value.</exception>
    protected async Task<T> GetStatusValueWithFallbackAsync<T>(params string[] paths)
    {
        if (paths is null || paths.Length == 0)
            throw new ArgumentException("At least one path must be provided.", nameof(paths));

        List<Exception> exceptions = [];

        foreach (var path in paths)
        {
            try
            {
                return await GetStatusValueAsync<T>(path);
            }
            catch (Exception ex)
            {
                exceptions.Add(ex);
            }
        }

        var pathList = string.Join(", ", paths);
        var detailedMessage = $"Failed to retrieve value from any of the provided paths: {pathList}";
        throw new InvalidOperationException(detailedMessage, 
            new AggregateException("All path attempts failed.", exceptions));
    }
}