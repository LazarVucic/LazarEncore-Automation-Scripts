namespace Tests.Controllers;

using Facades;
using System.Text.Json.Nodes;
using Utilities;

/// <summary>
/// Controls snippet upload, validation, activation, and execution operations.
/// </summary>
/// <param name="saeFacade">Facade for SAE operations.</param>
public class SnippetController(SaeFacade saeFacade)
{
    #region Constants

    // JSON property names:
    private const string SnippetsProperty = "Snippets";

    #endregion

    #region Public Methods

    /// <summary>
    /// Uploads snippet XML content to the EGM from a file path.
    /// </summary>
    /// <param name="filePath">The path to the XML snippet file.</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <exception cref="ArgumentException">Thrown when filePath is null or empty.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the file doesn't exist.</exception>
    public async Task UploadSnippetFromFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        ValidateFilePath(filePath);

        var xmlContent = await File.ReadAllTextAsync(filePath, cancellationToken);
        await saeFacade.UploadSnippetsAsync(xmlContent);
    }

    /// <summary>
    /// Activates a snippet by its file path on the EGM.
    /// </summary>
    /// <param name="filePath">The path to the XML snippet file.</param>
    /// <param name="instanceId">The instance ID (default is 0).</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <exception cref="InvalidOperationException">Thrown if the snippet is not found after upload.</exception>
    public async Task ActivateSnippetAsync(
        string filePath, 
        int instanceId = 0,
        CancellationToken cancellationToken = default)
    {
        var snippetName = SnippetXmlParser.ParseSnippetName(filePath);
        
        var availableSnippets = await saeFacade.GetAllAvailableSnippetsAsync();
        ValidateSnippetUploaded(availableSnippets, snippetName, filePath);
        
        await saeFacade.ActivateSnippetByPathAsync(snippetName, instanceId);
    }

    /// <summary>
    /// Starts all activated snippets on the EGM.
    /// </summary>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task StartActivatedSnippetsAsync(CancellationToken cancellationToken = default) =>
        await saeFacade.StartActivatedSnippetsAsync();

    /// <summary>
    /// Activates a snippet by its name and starts it. Use this after uploading an XML file containing multiple snippets.
    /// </summary>
    /// <param name="snippetName">The name of the snippet to activate and start.</param>
    /// <param name="instanceId">The instance ID (default is 0).</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    public async Task ActivateAndStartSnippetByNameAsync(
        string snippetName,
        int instanceId = 0,
        CancellationToken cancellationToken = default)
    {
        await saeFacade.ActivateSnippetByPathAsync(snippetName, instanceId);
        await StartActivatedSnippetsAsync(cancellationToken);
    }

    /// <summary>
    /// Uploads a snippet from file, activates it, and starts it in a single operation.
    /// </summary>
    /// <param name="filePath">The path to the XML snippet file.</param>
    /// <param name="instanceId">The instance ID (default is 0).</param>
    /// <param name="cancellationToken">Optional cancellation token.</param>
    /// <exception cref="ArgumentException">Thrown when filePath is null or empty.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the file doesn't exist.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the snippet is not found after upload.</exception>
    public async Task UploadActivateAndStartSnippetAsync(
        string filePath, 
        int instanceId = 0,
        CancellationToken cancellationToken = default)
    {
        await UploadSnippetFromFileAsync(filePath, cancellationToken);
        await Task.Delay(2000, cancellationToken); // Brief delay to ensure snippet is registered before activation
        await ActivateSnippetAsync(filePath, instanceId, cancellationToken);
        await Task.Delay(2000, cancellationToken); // Brief delay to ensure snippet is activated before starting
        await StartActivatedSnippetsAsync(cancellationToken);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Validates that the file path is not null/empty and the file exists.
    /// </summary>
    /// <param name="filePath">The file path to validate.</param>
    /// <exception cref="ArgumentException">Thrown when filePath is null or empty.</exception>
    /// <exception cref="FileNotFoundException">Thrown when the file doesn't exist.</exception>
    private static void ValidateFilePath(string filePath)
    {
        if (string.IsNullOrEmpty(filePath))
            throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Snippet XML file not found at: {filePath}");
    }

    /// <summary>
    /// Validates that the given snippet name is present in the available snippets list returned by the EGM.
    /// </summary>
    /// <param name="parsedSnippets">The JSON response from GetAllAvailableSnippets.</param>
    /// <param name="snippetName">The name of the snippet to find.</param>
    /// <param name="filePath">The file path for error reporting.</param>
    /// <exception cref="InvalidOperationException">Thrown if the snippet is not found.</exception>
    private static void ValidateSnippetUploaded(JsonNode parsedSnippets, string snippetName, string filePath)
    {
        var allSnippets = new List<string>();

        if (parsedSnippets is JsonArray jsonArray)
        {
            foreach (var entry in jsonArray)
            {
                if (entry?[SnippetsProperty] is JsonArray snippetArray)
                {
                    allSnippets.AddRange(
                        snippetArray
                            .Select(s => s?.ToString())
                            .Where(s => !string.IsNullOrEmpty(s))
                            .Cast<string>());
                }
            }
        }

        if (!allSnippets.Contains(snippetName))
        {
            throw new InvalidOperationException(
                $"Snippet '{snippetName}' from file '{Path.GetFileName(filePath)}' was not found after upload. " +
                $"Available snippets: [{string.Join(", ", allSnippets)}]");
        }
    }

    #endregion
}
