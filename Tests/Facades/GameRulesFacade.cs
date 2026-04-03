namespace Tests.Facades;

using Interfaces;
using Utilities.UtpCommonStudio;

/// <summary>
/// Facade for interacting with the GameRules UTP module.
/// Provides methods to control and query the GameRules window on the EGM.
/// </summary>
public class GameRulesFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "GameRules";

    //Commands
    private const string OpenCmd = "Open";
    private const string CloseCmd = "Close";
    private const string IsVisibleCmd = "IsVisible";
    private const string ActivatePageCmd = "ActivatePage";
    private const string ReinitializeCmd = "Reinitialize";
    
    //Parameters
    private const string IndexParam = "Index";

    #endregion

    #region Public Methods

    /// <summary>
    /// Opens the GameRules window on the EGM.
    /// </summary>
    public async Task OpenAsync()
    {
        await SendCommandAsync(OpenCmd);
    }

    /// <summary>
    /// Closes the GameRules window on the EGM.
    /// </summary>
    public async Task CloseAsync()
    {
        await SendCommandAsync(CloseCmd);
    }

    /// <summary>
    /// Checks if the GameRules window is currently visible.
    /// </summary>
    /// <returns>True if the GameRules window is visible; otherwise, false.</returns>
    public async Task<bool> IsVisibleAsync()
    {
        var response = await SendCommandGetResponseAsync(IsVisibleCmd);
        return response.GetBooleanResult();
    }

    /// <summary>
    /// Opens the GameRules window at a specific page index.
    /// </summary>
    /// <param name="pageIndex">The zero-based page number to activate.</param>
    /// <returns>True if the page was successfully activated; otherwise, false.</returns>
    public async Task<bool> ActivatePageAsync(int pageIndex)
    {
        var parameters = new Dictionary<string, object>
        {
            { IndexParam, pageIndex }
        };
        var response = await SendCommandGetResponseAsync(ActivatePageCmd, parameters);
        return response.GetBooleanResult();
    }

    /// <summary>
    /// Reinitializes the GameRules module.
    /// </summary>
    /// <returns>True if the module was successfully reinitialized; otherwise, false.</returns>
    public async Task<bool> ReinitializeAsync()
    {
        var response = await SendCommandGetResponseAsync(ReinitializeCmd);
        return response.GetBooleanResult();
    }

    #endregion
}