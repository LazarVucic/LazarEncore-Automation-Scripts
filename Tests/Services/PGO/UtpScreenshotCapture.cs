namespace Tests.Services.PGO;

using Facades;
using Interfaces;
using System.Drawing;

/// <summary>
/// Screenshot capture implementation using the UTP Screenshot module.
/// Uses the ScreenshotFacade to capture images through the UTP protocol.
/// </summary>
/// <param name="screenshotFacade">Facade for capturing screenshots from the EGM via UTP.</param>
/// <param name="quality">JPEG compression quality (0–100). Defaults to 80.</param>
/// <param name="superSize">Supersampling multiplier for screenshot resolution. Defaults to 1.</param>
public class UtpScreenshotCapture(ScreenshotFacade screenshotFacade, int quality = 80, int superSize = 1) : IScreenshotCapture
{
    /// <summary>
    /// Captures screenshots using the UTP Screenshot module.
    /// </summary>
    /// <returns>
    /// An array of <see cref="Image"/> objects representing the captured screenshots.
    /// </returns>
    public async Task<Image[]> CaptureAsync()
    {
        return await screenshotFacade.GetScreenshotsAsync(quality, superSize);
    }
}
