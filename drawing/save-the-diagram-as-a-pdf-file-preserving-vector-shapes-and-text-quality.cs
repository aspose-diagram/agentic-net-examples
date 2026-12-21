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
            // Load the Visio diagram using a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options for high-quality vector output
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Explicitly set the format tracker
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Set high resolution for any raster images embedded in the PDF
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;

                // Preserve maximum image quality (affects raster images only)
                pdfOptions.JpegQuality = 100;

                // Do not export hidden pages
                pdfOptions.ExportHiddenPage = false;

                // Save the diagram as PDF using the configured options
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"Diagram successfully saved as PDF: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error during PDF conversion: {ex.Message}");
        }
    }
}