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
            // Load the diagram within a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Set the global header margin to 0.5 inches
                diagram.HeaderFooter.HeaderMargin.Value = 0.5;

                // Prepare PDF save options and explicitly set the format tracker
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Save the diagram as a PDF file with the configured options
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}