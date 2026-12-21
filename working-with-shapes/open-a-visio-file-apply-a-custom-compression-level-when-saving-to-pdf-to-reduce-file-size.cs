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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options with compression settings
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // Reduce image quality inside PDF to lower file size
            pdfOptions.JpegQuality = 50; // 0-100, lower = higher compression

            // Reduce resolution of raster images embedded in PDF
            pdfOptions.HorizontalResolution = 150; // DPI
            pdfOptions.VerticalResolution = 150;   // DPI

            // Optional: set a default font to avoid missing font issues
            pdfOptions.DefaultFont = "Arial";

            // Save the diagram as PDF with the specified options
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}