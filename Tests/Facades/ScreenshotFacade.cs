namespace Tests.Facades;

using Interfaces;
using System.Drawing;
using Utilities.UtpCommonStudio;

/// <summary>
/// Facade for interacting with the Screenshot UTP module.
/// Provides methods to capture screenshots of the EGM display.
/// </summary>
public class ScreenshotFacade(IUtpCommandService utpService) : ModuleFacadeBase(utpService)
{
    #region Constants

    //Module
    protected override string ModuleName => "Screenshot";

    //Commands
    private const string GetScreenshotCommand = "GetScreenshot";

    //Parameters
    private const string QualityParam = "Quality";
    private const string SuperSizeParam = "SuperSize";

    #endregion

    #region Public Methods

    /// <summary>
    /// Gets screenshots of the current EGM view with specified quality and resolution.
    /// </summary>
    /// <param name="quality">JPEG image quality compression (0-100, default is 80).</param>
    /// <param name="superSize">Factor by which to increase resolution (default is 1).</param>
    /// <returns>An array of <see cref="Image"/> objects in JPEG format.</returns>
    public async Task<Image[]> GetScreenshotsAsync(int quality = 80, int superSize = 1)
    {
        var parameters = new Dictionary<string, object>
        {
            { QualityParam, quality },
            { SuperSizeParam, superSize }
        };
        var response = await SendCommandGetResponseAsync(GetScreenshotCommand, parameters);
        return response.GetImageArrayResult();
    }

    #endregion
}