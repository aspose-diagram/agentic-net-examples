using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options for high‑resolution, print‑quality output
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.HorizontalResolution = 300; // DPI horizontally
                pdfOptions.VerticalResolution = 300;   // DPI vertically
                pdfOptions.JpegQuality = 100;          // Maximum JPEG quality for raster images
                pdfOptions.SaveFormat = SaveFileFormat.Pdf; // Explicitly set format tracking

                // Save the diagram as a PDF using the configured options
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error during PDF export: {ex.Message}");
        }
    }
}