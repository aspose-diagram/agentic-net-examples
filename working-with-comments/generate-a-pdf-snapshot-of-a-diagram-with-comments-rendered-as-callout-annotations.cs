using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF file
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Ensure the options know the target format
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Do not export hidden pages (optional)
                pdfOptions.ExportHiddenPage = false;
                // Set default font to avoid missing font warnings
                pdfOptions.DefaultFont = "Arial";

                // Save the diagram as PDF; comments are rendered as callout annotations by default
                diagram.Save(outputPath, pdfOptions);
            }

            Console.WriteLine($"Diagram successfully saved to PDF: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF export: {ex.Message}");
        }
    }
}