using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PDF file path
        string outputPath = "output.pdf";
        // Index of the page to export (0‑based)
        int pageIndex = 0;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram
            Diagram sourceDiagram = new Diagram(inputPath);

            // Validate requested page index
            if (pageIndex < 0 || pageIndex >= sourceDiagram.Pages.Count)
            {
                Console.Error.WriteLine($"Page index {pageIndex} is out of range. Diagram contains {sourceDiagram.Pages.Count} pages.");
                return;
            }

            // Retrieve the page to be exported
            Page sourcePage = sourceDiagram.Pages[pageIndex];

            // Create a new diagram that will contain only the selected page
            Diagram exportDiagram = new Diagram();

            // Copy all masters from the source diagram (required for shapes on the page)
            foreach (Master master in sourceDiagram.Masters)
            {
                exportDiagram.Masters.Add(master);
            }

            // Copy the selected page into the new diagram
            Page newPage = new Page();
            newPage.Copy(sourcePage);
            exportDiagram.Pages.Add(newPage);

            // Configure PDF save options to preserve vector graphics and text quality
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;          // Explicitly set the format tracker
            pdfOptions.TextCompression = PdfTextCompression.Flate; // Apply flate compression to text streams
            pdfOptions.JpegQuality = 100;                       // Maximum quality for any raster images
            pdfOptions.HorizontalResolution = 300;              // High DPI for raster content
            pdfOptions.VerticalResolution = 300;
            pdfOptions.ExportHiddenPage = false;                // Do not export hidden pages

            // Save the new diagram as a PDF file
            exportDiagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}