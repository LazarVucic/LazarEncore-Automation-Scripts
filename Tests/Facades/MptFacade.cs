namespace Tests.Facades;

using Interfaces;
using Utilities.UtpCommonStudio;

/// <summary>
/// Facade for interacting with the MPT UTP module.
/// </summary>
public class MptFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "MPT";

    //Commands
    private const string VerifyReelPictureCmd = "VerifyFinalReelPicture";

    #endregion

    #region Public Methods

    /// <summary>
    /// Sends the VerifyFinalReelPicture command to the MPT module and returns the result string.
    /// </summary>
    /// <returns>The response value string containing state and validation information.</returns>
    public async Task<string> VerifyReelPictureAsync()
    {
        var response = await SendCommandGetResponseAsync(VerifyReelPictureCmd);
        return response.GetStringResult();
    }
    
    #endregion
}