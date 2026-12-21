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
        string outputPdfPath = "output.pdf";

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

            // Set a custom document title (PDF title will be taken from this property)
            diagram.DocumentProps.Title = "Custom Document Title";

            // Create PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // NOTE: Aspose.Diagram does not provide a direct property to embed all fonts.
            // The closest alternative is to rely on the default behavior or set a fallback font.
            pdfOptions.DefaultFont = "Arial";

            // Enable export of hidden pages
            pdfOptions.ExportHiddenPage = true;

            // Optional: apply text compression to reduce file size
            pdfOptions.TextCompression = PdfTextCompression.Flate;

            // Explicitly set the format tracker
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;

            // Save the diagram as PDF with the configured options
            diagram.Save(outputPdfPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}