namespace Tests.Features.PGO.Services;

using System.Drawing;
using System.Threading.Tasks;

/// <summary>
/// Orchestrates PGO screenshot capture workflow by coordinating simulation control,
/// screenshot capture, image processing, and file storage.
/// Provides a unified method for capturing screenshots with banner attachments.
/// </summary>
/// <param name="saeFacade">Facade for SAE Utp module to manage simulation mode.</param>
/// <param name="screenshotFacade">Facade for capturing screenshots from the EGM.</param>
/// <param name="bannerService">Service for attaching banners to screenshots.</param>
public class PGOScreenshotService(
    SaeFacade saeFacade, 
    ScreenshotFacade screenshotFacade,
    BannerAttachmentService bannerService
    )
{
    #region Constants

    // Timing delays for screenshot capture
    private const int SimulationDisableDelayMs = 2000;
    private const int RetryDelayMs = 1000;
    private const int MaxRetries = 3;

    #endregion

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
        // Increased delay to allow EGM to stabilize after simulation mode change
        await Task.Delay(SimulationDisableDelayMs);

        Image[]? images = null;
        try
        {
            // Retry logic to handle transient screenshot capture failures
            images = await GetScreenshotsWithRetryAsync();
    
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
    /// Attempts to capture screenshots with retry logic for transient failures.
    /// </summary>
    /// <returns>An array of captured Image objects.</returns>
    private async Task<Image[]> GetScreenshotsWithRetryAsync()
    {
        for (var attempt = 0; attempt < MaxRetries; attempt++)
        {
            try
            {
                return await screenshotFacade.GetScreenshotsAsync();
            }
            catch (InvalidOperationException ex) when (attempt < MaxRetries - 1)
            {
                // Log and retry with increasing delay
                await Task.Delay(RetryDelayMs * (attempt + 1));
            }
        }

        // Final attempt without catch - will throw if it fails
        return await screenshotFacade.GetScreenshotsAsync();
    }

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