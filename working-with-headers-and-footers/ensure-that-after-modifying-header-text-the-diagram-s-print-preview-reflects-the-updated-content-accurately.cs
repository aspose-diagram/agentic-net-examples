using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output files for print preview (PDF) and image preview (PNG)
        string outputPdfPath = "output.pdf";
        string previewPngPath = "preview.png";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ----- Modify header text and formatting -----
                // Set the center header text
                diagram.HeaderFooter.HeaderCenter = "Updated Header Text";

                // Configure header/footer font properties
                var headerFont = diagram.HeaderFooter.HeaderFooterFont;
                headerFont.FaceName = "Arial";      // Font family
                headerFont.Height = 12;             // Font size in points (int)
                headerFont.Weight = 700;            // Bold weight
                headerFont.Italic = BOOL.False;    // Not italic
                headerFont.Underline = BOOL.False; // No underline
                headerFont.StrikeOut = BOOL.False; // No strikeout

                // Set header/footer text color
                diagram.HeaderFooter.HeaderFooterColor = Color.Black;

                // ----- Export to PDF as a print‑preview substitute -----
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.HorizontalResolution = 300; // DPI X
                pdfOptions.VerticalResolution = 300;   // DPI Y
                pdfOptions.JpegQuality = 100;          // Maximum image quality
                pdfOptions.ExportHiddenPage = false;   // Do not export hidden pages
                pdfOptions.SaveFormat = SaveFileFormat.Pdf; // Explicitly set format

                diagram.Save(outputPdfPath, pdfOptions);

                // ----- Export first page as PNG for quick visual preview -----
                ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                imgOptions.PageIndex = 0;   // First page (zero‑based)
                imgOptions.PageCount = 1;   // Export only one page
                imgOptions.ExportHiddenPage = false; // Do not export hidden pages

                diagram.Save(previewPngPath, imgOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}