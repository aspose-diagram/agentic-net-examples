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

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options to export only the second page (index 1).
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.PageIndex = 1;      // Zero‑based index for the second page.
                pdfOptions.PageCount = 1;      // Export only one page.
                pdfOptions.SaveFormat = SaveFileFormat.Pdf; // Explicitly set the format.

                // Save the selected page to PDF.
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}