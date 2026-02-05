namespace Tests.Features.PGO.Services;

using System.Drawing;
using Features.PGO.Utilities;

/// <summary>
/// Handles attaching banners to screenshots for PGO documentation.
/// </summary>
/// <param name="mainBannerPath">Optional path to the main banner image. Defaults to ../../../../../Images/MeterValue_Main.jpg if not provided.</param>
/// <param name="topperBannerPath">Optional path to the topper banner image. Defaults to ../../../../../Images/MeterValue_Topper.jpg if not provided.</param>
public class BannerAttachmentService(
    string? mainBannerPath = null,
    string? topperBannerPath = null)
{
    #region Constants

    // Banner image height
    private const int BannerHeight = 40;

    // Default image paths
    private const string DefaultMainBannerPath = "../../../../../Images/MeterValue_Main.jpg";
    private const string DefaultTopperBannerPath = "../../../../../Images/MeterValue_Topper.jpg";

    #endregion

    #region Fields

    private readonly string mainBannerPath = mainBannerPath ?? DefaultMainBannerPath;
    private readonly string topperBannerPath = topperBannerPath ?? DefaultTopperBannerPath;

    #endregion

    #region Public Methods

    /// <summary>
    /// Attaches the main banner to a screenshot.
    /// </summary>
    /// <param name="screenshot">The screenshot to process.</param>
    /// <returns>Combined image with main banner attached at the bottom.</returns>
    public Bitmap AttachMainBanner(Image screenshot)
    {
        using var screenshotBitmap = new Bitmap(screenshot);
        using var footer = (Bitmap)Image.FromFile(mainBannerPath);
        using var resizedFooter = PGOImageProcessor.ResizeImageHeight(footer, BannerHeight);

        return PGOImageProcessor.CombineImagesVertically(screenshotBitmap, resizedFooter);
    }

    /// <summary>
    /// Attaches the topper banner to a screenshot, resizing to match width.
    /// </summary>
    /// <param name="screenshot">The screenshot to process.</param>
    /// <returns>Combined image with topper banner attached at the bottom.</returns>
    public Bitmap AttachTopperBanner(Image screenshot)
    {
        using var screenshotBitmap = new Bitmap(screenshot);
        using var footer = (Bitmap)Image.FromFile(topperBannerPath);
        using var resizedFooter = PGOImageProcessor.ResizeImageToWidth(footer, screenshotBitmap.Width, BannerHeight);

        return PGOImageProcessor.CombineImagesVertically(screenshotBitmap, resizedFooter);
    }

    #endregion
}
