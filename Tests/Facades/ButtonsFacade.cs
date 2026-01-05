namespace Tests.Facades;

using Interfaces;
using IGT.Utp.Framework.Client;

/// <summary>
/// Facade for interacting with the Buttons UTP module.
/// Provides methods to emulate button presses and query button states on the EGM.
/// </summary>
public class ButtonsFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "Buttons";

    //Commands
    private const string EmulateButtonPressByNameCmd = "EmulateButtonPressByName";
    private const string EmulateButtonPressByIdCmd = "EmulateButtonPressById";
    
    //Parameters
    private const string ButtonNameParam = "ButtonName";
    private const string ButtonIdParam = "ButtonId";
    private const string ResultParam = "Result";

    #endregion
    
    #region Public Methods

    /// <summary>
    /// Emulates a button press by button name on the EGM.
    /// </summary>
    /// <param name="buttonName">The name of the button to press (e.g., "StartGame", "BetUp").</param>
    /// <returns>The result message from the button press.</returns>
    /// <exception cref="InvalidDataException">Thrown if the response is not a string result.</exception>
    public async Task<string> EmulateButtonPressByNameAsync(string buttonName)
    {
        var parameters = new Dictionary<string, object>
        {
            { ButtonNameParam, buttonName }
        };
        var response = await SendCommandGetResponseAsync(EmulateButtonPressByNameCmd, parameters);
        return CommandHelper.GetParameterValue(response, ResultParam) ?? 
            throw new InvalidDataException($"Failed to emulate button press for '{buttonName}'. Response was not a string result.");
    }

    /// <summary>
    /// Emulates a button press by button ID on the EGM.
    /// </summary>
    /// <param name="buttonId">The numeric ID of the button to press.</param>
    /// <returns>The result message from the button press.</returns>
    /// <exception cref="InvalidDataException">Thrown if the response is not a string result.</exception>
    public async Task<string> EmulateButtonPressByIdAsync(int buttonId)
    {
        var parameters = new Dictionary<string, object>
        {
            { ButtonIdParam, buttonId }
        };
        var response = await SendCommandGetResponseAsync(EmulateButtonPressByIdCmd, parameters);
        return CommandHelper.GetParameterValue(response, ResultParam) ?? 
            throw new InvalidDataException($"Failed to emulate button press for ID '{buttonId}'. Response was not a string result.");
    }

    #endregion
}