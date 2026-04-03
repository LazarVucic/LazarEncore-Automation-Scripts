namespace Tests.Facades;

using Interfaces;
using Utilities.UtpCommonStudio;

/// <summary>
/// Facade for interacting with the UtpController UTP module.
/// Provides methods to query information about available UTP modules.
/// </summary>
public class UtpControllerFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "UtpController";

    //Command
    private const string GetModuleInfosCmd = "GetModuleInfos";

    #endregion

    #region Public Methods

    /// <summary>
    /// Gets information about all UTP modules.
    /// </summary>
    /// <returns>List of XML strings, each containing a ModuleInfo element with module name, version, and enabled status.</returns>
    public async Task<List<string>> GetModuleInfosAsync()
    {
        var response = await SendCommandGetResponseAsync(GetModuleInfosCmd);
        return response.GetStringArrayResult();
    }

    #endregion
}