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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            // Export hidden pages for archival purposes
            pdfOptions.ExportHiddenPage = true;
            // Compress raster images by reducing JPEG quality
            pdfOptions.JpegQuality = 75;
            // Set image resolution to reduce file size
            pdfOptions.HorizontalResolution = 150;
            pdfOptions.VerticalResolution = 150;
            // Apply Flate compression to text streams
            pdfOptions.TextCompression = PdfTextCompression.Flate;
            // Explicitly set the target format
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;

            // Save the diagram as a PDF with the configured options
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}