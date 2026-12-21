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

            // Configure PDF save options for high quality output
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            // Set JPEG quality to maximum (lossless for JPEG images)
            pdfOptions.JpegQuality = 100;
            // Set high resolution for raster images embedded in the PDF
            pdfOptions.HorizontalResolution = 300;
            pdfOptions.VerticalResolution = 300;
            // Provide a default font as a fallback (Aspose.Diagram does not support explicit font embedding)
            pdfOptions.DefaultFont = "Arial";

            // Save the diagram as PDF with the configured options
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}