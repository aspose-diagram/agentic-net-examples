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

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block to guarantee disposal.
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Create PDF save options.
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Example option: export hidden pages (set as needed).
                pdfOptions.ExportHiddenPage = false;

                // Save the diagram as PDF using the specified options.
                diagram.Save(outputPath, pdfOptions);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
            catch (Exception ex)
            {
                // Write any errors that occur during processing.
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            }
        }
    }
}