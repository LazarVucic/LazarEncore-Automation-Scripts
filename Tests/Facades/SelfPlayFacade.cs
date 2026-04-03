namespace Tests.Facades;

using Interfaces;

/// <summary>
/// Facade for controlling self-play automation via the UTP SelfPlay module.
/// Provides methods to enable/disable self-play and trigger single game rounds.
/// </summary>
public class SelfPlayFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "SelfPlay";

    //Commands
    private const string PlaySingleGameCmd = "PlaySingleGame";
    private const string EnableSelfPlayCmd = "EnableSelfPlay";

    //Parameters
    private const string SelfPlayEnabledParam = "Enable";

    #endregion

    #region Public Methods


    /// <summary>
    /// Starts a single game round in self-play mode by sending the PlaySingleGame command.
    /// </summary>
    public async Task StartSingleGameAsync() => 
        await SendCommandGetResponseAsync(PlaySingleGameCmd);


    /// <summary>
    /// Enables or disables self-play automation by sending the EnableSelfPlay command.
    /// </summary>
    /// <param name="enabled">True to enable self-play; false to disable.</param>
    public async Task SetSelfPlayAsync(bool enabled)
    {
        var parameters = new Dictionary<string, object>
        {
            { SelfPlayEnabledParam, enabled }
        };
        await SendCommandGetResponseAsync(EnableSelfPlayCmd, parameters);    
    }

    #endregion
}