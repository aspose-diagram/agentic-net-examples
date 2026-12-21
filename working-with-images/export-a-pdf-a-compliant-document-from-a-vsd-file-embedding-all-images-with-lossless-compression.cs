using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (VSD) and output PDF/A file paths
        string inputPath = "input.vsd";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram using a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF/A export options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Set PDF/A compliance (PDF/A-1b)
                pdfOptions.Compliance = PdfCompliance.PdfA1b;

                // Use high resolution and maximum JPEG quality for embedded raster images
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                pdfOptions.JpegQuality = 100;

                // Save the diagram as a PDF/A compliant document
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"PDF/A document saved successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error during PDF/A export: {ex.Message}");
        }
    }
}