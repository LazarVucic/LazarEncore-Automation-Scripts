namespace Tests.Interfaces;

using System.Drawing;

/// <summary>
/// Defines a contract for capturing screenshots from an EGM.
/// Implementations may use different mechanisms (UTP modules, direct EGM API, etc.)
/// to capture the screen images.
/// </summary>
public interface IScreenshotCapture
{
    /// <summary>
    /// Captures screenshots from the EGM display.
    /// </summary>
    /// <returns>
    /// An array of <see cref="Image"/> objects representing the captured screenshots.
    /// The first image is typically the main display, additional images may include topper displays.
    /// </returns>
    Task<Image[]> CaptureAsync();
}
