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
            // Load the Visio diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Set high resolution for raster images
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;

                // Use maximum JPEG quality for any JPEG images embedded in the PDF
                pdfOptions.JpegQuality = 100;

                // Apply ZIP (Flate) compression to text and underlying streams
                pdfOptions.TextCompression = PdfTextCompression.Flate;

                // Save the diagram as PDF with the configured options
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"PDF successfully generated: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error during PDF generation: {ex.Message}");
        }
    }
}