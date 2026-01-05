namespace Tests.Facades;

using IGT.Utp.Framework;
using Interfaces;
using System.Text.Json.Nodes;
using Utilities.UtpCommonStudio;

/// <summary>
/// Facade for interacting with the StatusDatabase UTP module.
/// Provides methods to query and retrieve game state and configuration data from the EGM.
/// </summary>
public class StatusDatabaseFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "StatusDatabase";

    //Parameters
    private const string PathParam = "Path";
    private const string TypeParam = "Type";
    private const string ValueParam = "Value";
    private const string SubscribeParam = "Subscribe";
    private const string SendCurrentParam = "SendCurrent";

    //Commands
    private const string GetStatusItemPropertyValueCmd = "GetStatusItemPropertyValue";
    private const string GetAvailableStatusItemsCmd = "GetAvailableStatusItems";
    private const string SetStatusItemValueCmd = "SetStatusItemValue";
    private const string RegisterForChangeEventCmd = "RegisterForChangeEvent";
    private const string GetCurrentTotalBetCreditsCmd = "GetCurrentTotalBetCredits";
    private const string GetCurrentAvailableCreditsCmd = "GetCurrentAvailableCredits";
    private const string IsGameCycleActiveCmd = "IsGameCycleActive";
    private const string GetRunningFeatureCmd = "GetRunningFeature";
    private const string DumpStatusDatabaseCmd = "DumpStatusDatabase";
    private const string DumpStatusDatabaseToLogFolderCmd = "DumpStatusDatabaseToLogFolder";
    private const string TestDumpOnErrorCmd = "TestDumpOnError";
    private const string ReinitializeCmd = "Reinitialize";

    #endregion

    #region Public Methods

    /// <summary>
    /// Gets the typed value of a specific status item property from the EGM.
    /// </summary>
    /// <typeparam name="T">The type of the value to retrieve (e.g., int, bool).</typeparam>
    /// <param name="path">The path of the status item property to query.</param>
    /// <param name="propertyName">The name of the property within the JSON response.</param>
    /// <returns>The property value cast to the specified type.</returns>
    public async Task<T> GetStatusValueAsync<T>(string path, string propertyName)
    {
        var json = await GetStatusItemPropertyValueAsync(path);
        var value = json[propertyName]
            ?? throw new InvalidOperationException($"{propertyName} property not found.");
    
        if (value is JsonValue jsonValue)
        {
            return jsonValue.GetValue<T>();
        }
        else if (value is T typedValue)
        {
            return typedValue;
        }
        else
        {
            throw new InvalidCastException($"Cannot convert {value.GetType()} to {typeof(T)}.");
        }
    }

    /// <summary>
    /// Gets the value of a specific status item property from the EGM.
    /// </summary>
    /// <param name="path">The path of the status item property to query (e.g., ".GameStatus.GameCycleActive").</param>
    /// <returns>The parsed JSON response containing the property value.</returns>
    public async Task<JsonNode> GetStatusItemPropertyValueAsync(string path)
    {
        var parameters = new Dictionary<string, object>
        {
            { PathParam, path }
        };
        var response = await SendCommandGetResponseAsync(GetStatusItemPropertyValueCmd, parameters);
        return response.GetJsonNodeResult();
    }

    /// <summary>
    /// Gets all available status items from the EGM.
    /// </summary>
    /// <returns>The parsed JSON response containing all available status items.</returns>
    public async Task<JsonNode> GetAvailableStatusItemsAsync()
    {
        var response = await SendCommandGetResponseAsync(GetAvailableStatusItemsCmd);
        return response.GetJsonNodeResult();
    }

    /// <summary>
    /// Sets the value of a specific status item property on the EGM.
    /// </summary>
    /// <param name="path">The path of the status item property to set.</param>
    /// <param name="type">Type of Value (bool, int, float, double, string).</param>
    /// <param name="value">New value for the status item.</param>
    /// <returns>True if the value was successfully set; otherwise, false.</returns>
    public async Task<bool> SetStatusItemValueAsync(string path, string type, object value)
    {
        var parameters = new Dictionary<string, object>
        {
            { PathParam, path },
            { TypeParam, type },
            { ValueParam, value }
        };
        var response = await SendCommandGetResponseAsync(SetStatusItemValueCmd, parameters);
        return response.GetBooleanResult();
    }

    /// <summary>
    /// Registers or unregisters for change events on a specific status item.
    /// </summary>
    /// <param name="path">The path of the status item property to monitor (e.g., ".GameStatus.GameCycleActive").</param>
    /// <param name="subscribe">True to subscribe; false to unsubscribe.</param>
    /// <param name="sendCurrent">If true, immediately sends an event with the current value.</param>
    public async Task RegisterForChangeEventAsync(string path, bool subscribe, bool sendCurrent = false)
    {
        var parameters = new Dictionary<string, object>
        {
            { PathParam, path },
            { SubscribeParam, subscribe },
            { SendCurrentParam, sendCurrent }
        };
        await SendCommandAsync(RegisterForChangeEventCmd, parameters);
    }

    /// <summary>
    /// Gets the current total bet credits from the EGM.
    /// </summary>
    /// <returns>The current total bet credits as a long integer.</returns>
    /// <remarks>
    /// The full MptStatus TotalBet Credit amount without any subCredits (no rounding).
    /// This is the equivalent to the value shown by the ascent interface.
    /// </remarks>
    public async Task<long> GetCurrentTotalBetCreditsAsync()
    {
        var response = await SendCommandGetResponseAsync(GetCurrentTotalBetCreditsCmd);
        return response.GetResult<long>();
    }

    /// <summary>
    /// Gets the current available credits (playable money) from the EGM.
    /// </summary>
    /// <returns>The current available credits as a long integer.</returns>
    /// <remarks>
    /// The full BankStatus PlayableMoney Credit amount without any subCredits (no rounding).
    /// This is the equivalent to the value shown by the ascent interface.
    /// </remarks>
    public async Task<long> GetCurrentAvailableCreditsAsync()
    {
        var response = await SendCommandGetResponseAsync(GetCurrentAvailableCreditsCmd);
        return response.GetResult<long>();
    }

    /// <summary>
    /// Checks if a game cycle is currently active.
    /// </summary>
    /// <returns>True if the game cycle is active; otherwise, false.</returns>
    public async Task<bool> IsGameCycleActiveAsync()
    {
        var response = await SendCommandGetResponseAsync(IsGameCycleActiveCmd);
        return response.GetBooleanResult();
    }

    /// <summary>
    /// Gets the current running feature state from the EGM.
    /// </summary>
    /// <returns>The parsed JSON response containing the running feature information.</returns>
    public async Task<JsonNode> GetRunningFeatureAsync()
    {
        var response = await SendCommandGetResponseAsync(GetRunningFeatureCmd);
        return response.GetJsonNodeResult();
    }

    /// <summary>
    /// Dumps the whole content of the StatusDatabase into a JSON string of Key/Values.
    /// </summary>
    /// <returns>The parsed JSON response containing the entire StatusDatabase content.</returns>
    public async Task<JsonNode> DumpStatusDatabaseAsync()
    {
        var response = await SendCommandGetResponseAsync(DumpStatusDatabaseCmd);
        return response.GetJsonNodeResult();
    }

    /// <summary>
    /// Dumps the StatusDatabase content into the log directory.
    /// </summary>
    public async Task DumpStatusDatabaseToLogFolderAsync()
    {
        await SendCommandAsync(DumpStatusDatabaseToLogFolderCmd);
    }

    /// <summary>
    /// Logs a fatal error which should result in a dump of StatusDatabase into the log directory.
    /// </summary>
    /// <remarks>This is a test method to verify dump-on-error functionality.</remarks>
    public async Task TestDumpOnErrorAsync()
    {
        await SendCommandAsync(TestDumpOnErrorCmd);
    }

    /// <summary>
    /// Reinitializes the StatusDatabase module.
    /// </summary>
    /// <returns>True if the module was successfully reinitialized; otherwise, false.</returns>
    public async Task<bool> ReinitializeAsync()
    {
        var response = await SendCommandGetResponseAsync(ReinitializeCmd);
        return response.GetBooleanResult();
    }

    #endregion
}
