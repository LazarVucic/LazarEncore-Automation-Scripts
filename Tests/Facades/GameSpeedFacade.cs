namespace Tests.Facades;

using IGT.Utp.Framework;
using Interfaces;
using Utilities.UtpCommonStudio;

/// <summary>
/// Facade for interacting with the Game Speed UTP module.
/// Provides methods to control and query the game's timescale on the EGM.
/// </summary>
public class GameSpeedFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "Game Speed";

    // Commands
    private const string SetTimeScaleCmd = "SetTimeScale";
    private const string GetTimeScaleCmd = "GetTimeScale";
    private const string ReinitializeCmd = "Reinitialize";

    //Parameters
    private const string TimeScaleParam = "TimeScale";
    
    #endregion

    #region Public Methods

    /// <summary>
    /// Sets the game's timescale to control playback speed.
    /// </summary>
    /// <param name="timeScale">The timescale to set (1.0f is default speed, max of 10.0f).</param>
    /// <returns>The timescale value that was set.</returns>
    public async Task<float> SetTimeScaleAsync(float timeScale = 1.0f)
    {
        var parameters = new Dictionary<string, object>
        {
            { TimeScaleParam, timeScale }
        };
        var response = await SendCommandGetResponseAsync(SetTimeScaleCmd, parameters);
        return response.GetResult<float>();
    }

    /// <summary>
    /// Gets the current timescale of the game.
    /// </summary>
    /// <returns>The current timescale as a float value.</returns>
    public async Task<float> GetTimeScaleAsync()
    {
        var response = await SendCommandGetResponseAsync(GetTimeScaleCmd);
        return response.GetResult<float>();
    }

    /// <summary>
    /// Reinitializes the Game Speed module.
    /// </summary>
    /// <returns>True if the module was successfully reinitialized; otherwise, false.</returns>
    public async Task<bool> ReinitializeAsync()
    {
        var response = await SendCommandGetResponseAsync(ReinitializeCmd);
        return response.GetBooleanResult();
    }

    #endregion
}