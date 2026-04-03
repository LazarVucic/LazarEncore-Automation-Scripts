namespace Tests.Services.PGO;

using EgmClientsLite.Ascent;
using Interfaces;
using System.Drawing;

/// <summary>
/// Provides screenshot capture functionality using the AscentEgm direct API.
/// This implementation is used for games that do not support the UTP Screenshot module.
/// </summary>
/// <remarks>
/// Captures both the topper and main screen images from the EGM using the AscentEgm API.
/// </remarks>
/// <param name="egm">The AscentEgm instance used to capture screenshots.</param>
public class EgmScreenshotCapture(AscentEgm egm) : IScreenshotCapture
{
    #region Constants

    private const int TopperHeight = 768;
    private const int MainScreenWidth = 1366;
    private const int CaptureDelay = 500;
    private const string MainScreenName = "MainScreen";
    private const string TopperScreenName = "Topper";

    #endregion

    /// <summary>
    /// Captures screenshots from the EGM using the AscentEgm direct API.
    /// </summary>
    /// <returns>
    /// An array of <see cref="Image"/> objects representing the captured screenshots.
    /// The first image is the main screen, and the second is the topper screen.
    /// </returns>
    /// <exception cref="Exception">Thrown if the EGM image cannot be retrieved after a retry.</exception>
    public async Task<Image[]> CaptureAsync()
    {
        var images = new List<Image>();
        
        var mainScreenBitmap = await CaptureWithRetryAsync(
            () => (Bitmap)egm.Api.GetScreenEgmImage().MainScreen,
            MainScreenName);

        images.Add(CropMainScreen(mainScreenBitmap, TopperHeight));

        await Task.Delay(CaptureDelay);

        var topperBitmap = await CaptureWithRetryAsync(
            () => (Bitmap)egm.Api.GetScreenEgmImage().MainScreen,
            TopperScreenName);
            
        images.Add(CropTopper(topperBitmap, MainScreenWidth, TopperHeight));

        return [.. images];
    }

    /// <summary>
    /// Attempts to capture an image from the EGM with automatic retry logic.
    /// </summary>
    /// <param name="captureFunction">Function that performs the image capture.</param>
    /// <param name="screenName">Name of the screen being captured, used in error messages.</param>
    /// <returns>The captured bitmap image.</returns>
    /// <exception cref="Exception">Thrown if capture fails after retry.</exception>
    private static async Task<Bitmap> CaptureWithRetryAsync(Func<Bitmap> captureFunction, string screenName)
    {
        try
        {
            return captureFunction();
        }
        catch (ArgumentNullException)
        {
            await Task.Delay(1000);
            try
            {
                return captureFunction();
            }
            catch (ArgumentNullException ex)
            {
                throw new Exception($"Failed to get EGM {screenName} image after retry: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Crops the EGM topper screen out of the source image.
    /// </summary>
    /// <param name="source">The source <see cref="Bitmap"/> image containing the full EGM screen.</param>
    /// <param name="cropHorizontalPixels">The width of the topper region to crop, in pixels.</param>
    /// <param name="cropVerticalPixels">The height of the topper region to crop, in pixels.</param>
    /// <returns>
    /// A new <see cref="Bitmap"/> containing only the topper screen, or a clone of the source if parameters are invalid.
    /// </returns>
    private static Bitmap CropTopper(Bitmap source, int cropHorizontalPixels, int cropVerticalPixels)
    {
        if (cropHorizontalPixels <= 0 || cropHorizontalPixels > source.Width || cropVerticalPixels <= 0 || cropVerticalPixels > source.Height)
            return (Bitmap)source.Clone();

        var cropRect = new Rectangle(0, 0, cropHorizontalPixels, cropVerticalPixels);
        return source.Clone(cropRect, source.PixelFormat);
    }

    /// <summary>
    /// Crops the EGM main screen out of the source image, removing the topper region.
    /// </summary>
    /// <param name="source">The source <see cref="Bitmap"/> image containing the full EGM screen.</param>
    /// <param name="cropVerticalPixels">The vertical pixel offset where the topper screen ends and the main screen begins.</param>
    /// <returns>
    /// A new <see cref="Bitmap"/> containing only the main screen, or a clone of the source if parameters are invalid.
    /// </returns>
    private static Bitmap CropMainScreen(Bitmap source, int cropVerticalPixels)
    {
        if (cropVerticalPixels <= 0 || cropVerticalPixels >= source.Height)
            return (Bitmap)source.Clone();

        var cropRect = new Rectangle(0, cropVerticalPixels, source.Width, source.Height - cropVerticalPixels);
        return source.Clone(cropRect, source.PixelFormat);
    }
}
