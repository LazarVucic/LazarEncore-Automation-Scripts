namespace Tests.Features.PGO.Utilities;

using System;
using System.Drawing;
using System.Drawing.Drawing2D;

/// <summary>
/// Provides image processing utilities such as cropping, resizing, and combining images.
/// </summary>
public static class PGOImageProcessor
{
    /// <summary>
    /// Resizes the image to the specified height, maintaining aspect ratio.
    /// </summary>
    /// <param name="source">The source Bitmap image.</param>
    /// <param name="targetHeight">The desired height.</param>
    /// <returns>A new Bitmap resized to the target height.</returns>
    public static Bitmap ResizeImageHeight(Bitmap source, int targetHeight)
    {
        var width = source.Width * targetHeight / source.Height;
        var resized = new Bitmap(width, targetHeight);
        using (var g = Graphics.FromImage(resized))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(source, 0, 0, width, targetHeight);
        }
        return resized;
    }

    /// <summary>
    /// Resizes the image to the specified width and height.
    /// </summary>
    /// <param name="source">The source Bitmap image.</param>
    /// <param name="targetWidth">The desired width.</param>
    /// <param name="targetHeight">The desired height.</param>
    /// <returns>A new Bitmap resized to the target dimensions.</returns>
    public static Bitmap ResizeImageToWidth(Bitmap source, int targetWidth, int targetHeight)
    {
        var resized = new Bitmap(targetWidth, targetHeight);
        using (var g = Graphics.FromImage(resized))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(source, 0, 0, targetWidth, targetHeight);
        }
        return resized;
    }

    /// <summary>
    /// Combines two images vertically, centering the second image below the first.
    /// </summary>
    /// <param name="imageA">The top Bitmap image.</param>
    /// <param name="imageB">The bottom Bitmap image.</param>
    /// <returns>A new Bitmap with both images combined vertically.</returns>
    public static Bitmap CombineImagesVertically(Bitmap imageA, Bitmap imageB)
    {
        var width = Math.Max(imageA.Width, imageB.Width);
        var height = imageA.Height + imageB.Height;

        var combined = new Bitmap(width, height);
        using (var g = Graphics.FromImage(combined))
        {
            g.Clear(Color.White);
            g.DrawImage(imageA, 0, 0);

            var bannerX = (width - imageB.Width) / 2;
            g.DrawImage(imageB, bannerX, imageA.Height);
        }

        return combined;
    }
}