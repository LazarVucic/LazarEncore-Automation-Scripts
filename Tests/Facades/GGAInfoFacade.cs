namespace Tests.Facades;

using IGT.Utp.Framework;
using Interfaces;
using System.Text.Json.Nodes;
using Utilities.UtpCommonStudio;

/// <summary>
/// Facade for interacting with the GGAInfo UTP module.
/// Provides methods to retrieve game information, package details, and GGA version.
/// </summary>
public class GGAInfoFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "GGAInfo";

    //Commands
    private const string GetGameInfoCmd = "GetGameInfo";
    private const string GetPackagesCmd = "GetPackages";
    private const string GetGGAVersionCmd = "GetGGAVersion";

    #endregion

    #region Public Methods

    /// <summary>
    /// Gets information about the current game.
    /// </summary>
    /// <returns>The parsed JSON response containing game information.</returns>
    public async Task<JsonNode> GetGameInfoAsync()
    {
        var response = await SendCommandGetResponseAsync(GetGameInfoCmd);
        return response.GetJsonNodeResult();
    }

    /// <summary>
    /// Gets information about packages used by the game.
    /// </summary>
    /// <returns>The parsed JSON response containing package information.</returns>
    public async Task<JsonNode> GetPackagesAsync()
    {
        var response = await SendCommandGetResponseAsync(GetPackagesCmd);
        return response.GetJsonNodeResult();
    }

    /// <summary>
    /// Gets the GGA (Game Graphics Architecture) version string.
    /// </summary>
    /// <returns>The GGA version string.</returns>
    /// <exception cref="InvalidDataException">Thrown if the response does not contain a valid string result.</exception>
    public async Task<string> GetGGAVersionAsync()
    {
        var response = await SendCommandGetResponseAsync(GetGGAVersionCmd);
        return response.GetResult<string>() ??
            throw new InvalidDataException("Failed to get GGA version. Response was not a string result.");
    }

    #endregion
}