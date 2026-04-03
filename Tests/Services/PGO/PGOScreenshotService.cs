namespace Tests.Services.PGO;

using Facades;
using Interfaces;
using System.Drawing;
using System.Threading.Tasks;

/// <summary>
/// Orchestrates PGO screenshot capture workflow by coordinating simulation control,
/// screenshot capture, image processing, and file storage.
/// Provides a unified method for capturing screenshots with banner attachments.
/// </summary>
/// <param name="saeFacade">Facade for SAE Utp module to manage simulation mode.</param>
/// <param name="screenshotCapture">Screenshot capture implementation (UTP or EGM-based).</param>
/// <param name="bannerService">Service for attaching banners to screenshots.</param>
public class PGOScreenshotService(
    SaeFacade saeFacade, 
    IScreenshotCapture screenshotCapture,
    BannerAttachmentService bannerService
    )
{
    #region Public Methods

    /// <summary>
    /// Captures screenshots, attaches the main banner to the primary screenshot,
    /// and optionally attaches a topper banner to topper screenshot if specified.
    /// Temporarily disables simulation mode, captures images, processes them with banners,
    /// saves to the specified paths, and re-enables simulation mode.
    /// </summary>
    /// <param name="mainFilePath">The file path where the main screenshot with banner will be saved.</param>
    /// <param name="topperFilePath">The file path where the topper screenshot with banner will be saved (optional).</param>
    public async Task CaptureAsync(string mainFilePath, string? topperFilePath = null)
    {
        await saeFacade.EnsureSimulationDisabledAsync();
        await Task.Delay(100);

        Image[]? images = null;
        try
        {
            images = await screenshotCapture.CaptureAsync();
    
            using var mainWithBanner = bannerService.AttachMainBanner(images[0]);
            mainWithBanner.Save(mainFilePath);

            if (topperFilePath != null && images.Length > 1)
            {
                using var topperWithBanner = bannerService.AttachTopperBanner(images[^1]);
                topperWithBanner.Save(topperFilePath);
            }
        }
        finally
        {
            if (images != null)
                DisposeAllImages(images);

            await saeFacade.EnsureSimulationEnabledAsync();
        }
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Disposes all Image objects in the provided array to release unmanaged resources.
    /// </summary>
    /// <param name="images">The array of Image objects to dispose.</param>
    private static void DisposeAllImages(Image[] images)
    {
        foreach (var img in images)
        {
            img.Dispose();
        }
    }

    #endregion
}
