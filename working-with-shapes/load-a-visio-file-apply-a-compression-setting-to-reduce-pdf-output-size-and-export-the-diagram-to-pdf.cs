using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output PDF file paths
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
            // Load the Visio diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options with compression settings
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Explicitly set the format tracker
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Apply flate text compression to reduce PDF size
                pdfOptions.TextCompression = PdfTextCompression.Flate;

                // Reduce image quality and resolution for additional compression
                pdfOptions.JpegQuality = 80;
                pdfOptions.HorizontalResolution = 150;
                pdfOptions.VerticalResolution = 150;

                // Save the diagram as a compressed PDF
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"Diagram successfully exported to PDF: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error during PDF export: {ex.Message}");
        }
    }
}