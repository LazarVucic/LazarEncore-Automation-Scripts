namespace Tests.Facades;

using Interfaces;
using System.Text.Json.Nodes;
using Utilities.UtpCommonStudio;

/// <summary>
/// Facade for interacting with the SAE UTP module.
/// Provides methods to manage snippets, simulation settings, and paytable instances on the EGM.
/// </summary>
public class SaeFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "Sae";

    // Simulation commands
    private const string IsSimulationEnabledCmd = "IsSimulationEnabled";
    private const string EnsureSimulationEnabledCmd = "EnsureSimulationEnabled";
    private const string EnsureSimulationDisabledCmd = "EnsureSimulationDisabled";
    private const string EnableTesterFriendlyCmd = "EnableTesterFriendly";
    private const string DisableTesterFriendlyCmd = "DisableTesterFriendly";
    private const string OpenWindowCmd = "OpenWindow";
    private const string CloseWindowCmd = "CloseWindow";
    private const string SetEntriesTypeCmd = "SetEntriesType";
    private const string GetAvailableSaeSimulatorGroupTypesCmd = "GetAvailableSaeSimulatorGroupTypes";
    private const string ExitFeatureCmd = "ExitFeature";

    // Snippet commands
    private const string UploadSnippetsCmd = "UploadSnippets";
    private const string ClearSnippetsCmd = "ClearSnippets";
    private const string GetAllAvailableSnippetsCmd = "GetAllAvailableSnippets";
    private const string ActivateSnippetByPathCmd = "ActivateSnippetByPath";
    private const string StartActivatedSnippetsCmd = "StartActivatedSnippets";
    private const string AutoClearSelectedSnippetsCmd = "AutoClearSelectedSnippets";

    // Snippet Paramters
    private const string SnippetParam = "Snippet";
    private const string InstanceIdParam = "InstanceId";
    private const string SnippetPathParam = "SnippetPath";
    private const string AutoClearParam = "AutoClear";

    // Paytable commands
    private const string GetActivePaytableInstancesCmd = "GetActivePaytableInstances";

    // SetEntriesType Parameter
    private const string EntryType = "Type";

    #endregion

    #region Simulation Methods

    /// <summary>
    /// Checks if simulation mode is enabled on the EGM.
    /// </summary>
    /// <returns>True if simulation is enabled; otherwise, false.</returns>
    public async Task<bool> IsSimulationEnabledAsync()
    {
        var response = await SendCommandGetResponseAsync(IsSimulationEnabledCmd);
        return response.GetBooleanResult();
    }

    /// <summary>
    /// Enables simulation mode on the EGM, even on Test Environment.
    /// </summary>
    public async Task EnsureSimulationEnabledAsync()
    {
        await SendCommandAsync(EnsureSimulationEnabledCmd);
    }

    /// <summary>
    /// Disables simulation mode on the EGM.
    /// </summary>
    public async Task EnsureSimulationDisabledAsync()
    {
        await SendCommandAsync(EnsureSimulationDisabledCmd);
    }

    /// <summary>
    /// Enables TesterFriendly version of the game.
    /// </summary>
    public async Task EnableTesterFriendlyAsync()
    {
        await SendCommandAsync(EnableTesterFriendlyCmd);
    }

    /// <summary>
    /// Disables TesterFriendly version of the game.
    /// </summary>
    public async Task DisableTesterFriendlyAsync()
    {
        await SendCommandAsync(DisableTesterFriendlyCmd);
    }

    /// <summary>
    /// Shows the GGA Simulator Menu window.
    /// </summary>
    public async Task OpenWindowAsync()
    {
        await SendCommandAsync(OpenWindowCmd);
    }

    /// <summary>
    /// Hides the GGA Simulator Menu window.
    /// </summary>
    public async Task CloseWindowAsync()
    {
        await SendCommandAsync(CloseWindowCmd);
    }

    /// <summary>
    /// Sets simulation entries to a specific type (e.g., Show, Simulation, Automation).
    /// </summary>
    /// <param name="entriesType">The type of simulation entries to set.</param>
    public async Task SetEntriesTypeAsync(string entriesType)
    {
        var parameters = new Dictionary<string, object>
        {
            { EntryType, entriesType }
        };
        await SendCommandAsync(SetEntriesTypeCmd, parameters);
    }

    /// <summary>
    /// Gets a list of available SAE simulation entry groups (e.g., Show, Simulation, Automation).
    /// </summary>
    /// <returns>The parsed JSON response containing available group types.</returns>
    public async Task<JsonNode> GetAvailableSaeSimulatorGroupTypesAsync()
    {
        var response = await SendCommandGetResponseAsync(GetAvailableSaeSimulatorGroupTypesCmd);
        return response.GetJsonNodeResult();
    }

    /// <summary>
    /// Exits a feature if the game is in the feature and in Show mode.
    /// </summary>
    public async Task ExitFeatureAsync()
    {
        await SendCommandAsync(ExitFeatureCmd);
    }

    #endregion

    #region Snippet Methods

    /// <summary>
    /// Uploads snippet XML content to the EGM.
    /// </summary>
    /// <param name="xmlContent">The XML content as a string.</param>
    public async Task UploadSnippetsAsync(string xmlContent)
    {
        var parameters = new Dictionary<string, object>
        {
            { SnippetParam, xmlContent }
        };
        await SendCommandAsync(UploadSnippetsCmd, parameters);
    }

    /// <summary>
    /// Clears all snippets from the EGM.
    /// </summary>
    public async Task ClearSnippetsAsync()
    {
        await SendCommandAsync(ClearSnippetsCmd);
    }

    /// <summary>
    /// Gets all snippets currently available to execute on the EGM.
    /// </summary>
    /// <returns>The parsed JSON response containing available snippets.</returns>
    /// <exception cref="InvalidOperationException">Thrown if no parameters are returned.</exception>
    public async Task<JsonNode> GetAllAvailableSnippetsAsync()
    {
        var response = await SendCommandGetResponseAsync(GetAllAvailableSnippetsCmd);
        return response?.Parameters?.Count > 0
            ? response.GetJsonNodeResult()
            : throw new InvalidOperationException($"{GetAllAvailableSnippetsCmd} returned no parameters.");
    }

    /// <summary>
    /// Activates a snippet by its path on the EGM, but does not play it yet.
    /// </summary>
    /// <param name="snippetPath">The snippet path in format "Type.Category.SnippetName".</param>
    /// <param name="instanceId">The instance ID (default is 0).</param>
    public async Task ActivateSnippetByPathAsync(string snippetPath, int instanceId = 0)
    {
        var parameters = new Dictionary<string, object>
        {
            { InstanceIdParam, instanceId },
            { SnippetPathParam, snippetPath }
        };
        await SendCommandAsync(ActivateSnippetByPathCmd, parameters);
    }

    /// <summary>
    /// Starts all activated snippets on the EGM.
    /// </summary>
    public async Task StartActivatedSnippetsAsync()
    {
        await SendCommandAsync(StartActivatedSnippetsCmd);
    }

    /// <summary>
    /// Enables or disables automatic clearing of selected SAE snippets at simulation end.
    /// </summary>
    /// <param name="autoClear">True to enable auto-clear; false to disable.</param>
    public async Task AutoClearSelectedSnippetsAsync(bool autoClear)
    {
        var parameters = new Dictionary<string, object>
        {
            { AutoClearParam, autoClear }
        };
        await SendCommandAsync(AutoClearSelectedSnippetsCmd, parameters);
    }

    #endregion

    #region Paytable Methods

    /// <summary>
    /// Gets information about the currently active paytable instances on the EGM.
    /// </summary>
    /// <returns>The parsed JSON response containing active paytable instances.</returns>
    public async Task<JsonNode> GetActivePaytableInstancesAsync()
    {
        var response = await SendCommandGetResponseAsync(GetActivePaytableInstancesCmd);
        return response.GetJsonNodeResult();
    }

    #endregion
}