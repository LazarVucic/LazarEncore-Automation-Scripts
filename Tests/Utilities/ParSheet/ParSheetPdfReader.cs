namespace Tests.Utilities.ParSheet;

using System.Text;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

/// <summary>
/// Extracts plain text from IGT PAR-sheet PDF files.
/// </summary>
/// <remarks>
/// Separated from <see cref="ParSheetParser"/> so that PDF I/O and text
/// parsing each have a single reason to change (SRP). Swapping the PDF
/// library only requires changing this class.
/// </remarks>
public static class ParSheetPdfReader
{
    /// <summary>
    /// Reads every page of the PDF at <paramref name="path"/> and returns
    /// the concatenated plain-text content.
    /// </summary>
    /// <param name="path">Absolute path to the PDF file.</param>
    /// <returns>All page text joined by newlines.</returns>
    public static string ExtractText(string path)
    {
        var sb = new StringBuilder();

        using var reader = new PdfReader(path);
        using var doc    = new PdfDocument(reader);

        for (int i = 1; i <= doc.GetNumberOfPages(); i++)
        {
            sb.AppendLine(PdfTextExtractor.GetTextFromPage(
                doc.GetPage(i),
                new SimpleTextExtractionStrategy()));
        }

        return sb.ToString();
    }
}
