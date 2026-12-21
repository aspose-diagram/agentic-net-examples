using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF file
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Modify each page's dimensions (example: A4 size in inches)
                foreach (Page page in diagram.Pages)
                {
                    page.PageSheet.PageProps.PageWidth.Value = 8.27;   // Width in inches
                    page.PageSheet.PageProps.PageHeight.Value = 11.69; // Height in inches
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;          // Ensure format tracking
                pdfOptions.ExportHiddenPage = false;                // Do not export hidden pages
                pdfOptions.HorizontalResolution = 300;              // High DPI for raster images
                pdfOptions.VerticalResolution = 300;
                pdfOptions.JpegQuality = 100;                       // Maximum JPEG quality
                pdfOptions.TextCompression = PdfTextCompression.Flate; // Compress text streams

                // Save the modified diagram as PDF
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}