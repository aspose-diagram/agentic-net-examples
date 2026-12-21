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

        // Load the diagram inside a using block to ensure proper disposal
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options for high resolution and quality
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.HorizontalResolution = 300; // DPI for horizontal axis
                pdfOptions.VerticalResolution = 300;   // DPI for vertical axis
                pdfOptions.JpegQuality = 100;          // Maintain image quality

                // Save the diagram as a PDF with the specified options
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}