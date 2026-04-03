namespace Tests.Utilities.ParSheetCheck;

using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

/// <summary>
/// Extracts plain-text lines from PAR-sheet documents
/// for section checking. Handles PDF, Word (.docx), and
/// Excel (.xlsx) formats.
/// </summary>
public static class ParSheetDocumentReader
{
    /// <summary>
    /// Extracts all text lines from a PDF file, page by page.
    /// Returns an empty list if the file cannot be read.
    /// </summary>
    /// <param name="path">Absolute path to the .pdf file.</param>
    public static List<string> ExtractFromPdf(string path)
    {
        var lines = new List<string>();
        try
        {
            using var reader = new PdfReader(path);
            using var document = new PdfDocument(reader);
            for (int i = 1; i <= document.GetNumberOfPages(); i++)
            {
                var strategy = new LocationTextExtractionStrategy();
                var text = PdfTextExtractor.GetTextFromPage(
                    document.GetPage(i), strategy);
                if (!string.IsNullOrEmpty(text))
                {
                    lines.AddRange(text.Split('\n'));
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ERROR extracting PDF {path}: {ex.Message}");
        }

        return lines;
    }

    /// <summary>
    /// Extracts all text lines from a Word (.docx) file, paragraph by paragraph.
    /// Returns an empty list if the file cannot be read.
    /// </summary>
    /// <param name="path">Absolute path to the .docx file.</param>
    public static List<string> ExtractFromDocx(string path)
    {
        var lines = new List<string>();
        try
        {
            using var doc = WordprocessingDocument.Open(
                path, isEditable: false);
            var body = doc.MainDocumentPart?.Document?.Body;
            if (body is null)
            {
                return lines;
            }

            foreach (var para in body.Descendants<Paragraph>())
            {
                lines.Add(para.InnerText);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ERROR extracting DOCX {path}: {ex.Message}");
        }

        return lines;
    }

    /// <summary>
    /// Extracts text lines from an Excel (.xlsx) file by
    /// reading each row's cells and joining non-empty
    /// values with spaces. Produces output comparable to
    /// <see cref="ExtractFromPdf"/> so the same section
    /// checkers can process either format.
    /// </summary>
    /// <param name="path">
    /// Absolute path to the .xlsx file.
    /// </param>
    public static List<string> ExtractFromXlsx(
        string path)
    {
        var lines = new List<string>();
        try
        {
            using var wb = new XLWorkbook(path);
            foreach (var ws in wb.Worksheets)
            {
                foreach (var row in ws.RowsUsed())
                {
                    var lastCol =
                        row.LastCellUsed()
                            ?.Address.ColumnNumber
                        ?? 0;
                    var parts = new List<string>();
                    for (int c = 1; c <= lastCol; c++)
                    {
                        string val;
                        try
                        {
                            val = row.Cell(c)
                                .GetFormattedString()
                                .Trim();
                        }
                        catch
                        {
                            val = row.Cell(c).Value
                                .ToString().Trim();
                        }

                        if (val.Length > 0)
                            parts.Add(val);
                    }

                    if (parts.Count > 0)
                        lines.Add(
                            string.Join(" ", parts));
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                $"  ERROR extracting XLSX {path}: "
                + ex.Message);
        }

        return lines;
    }
}
