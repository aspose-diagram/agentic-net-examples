using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options for high‑resolution (print quality) output.
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Set the target format explicitly.
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // High DPI settings for raster images embedded in the PDF.
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;

                // Maximum JPEG quality for image compression.
                pdfOptions.JpegQuality = 100;

                // Do not export hidden pages.
                pdfOptions.ExportHiddenPage = false;

                // Optional: specify a default font to use when a font is missing.
                pdfOptions.DefaultFont = "Arial";

                // Save the diagram as a PDF using the configured options.
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"Diagram successfully exported to PDF: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error during PDF export: {ex.Message}");
        }
    }
}