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

        // Load the diagram inside a using block to ensure proper disposal
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Set the footer text to display the current date using Visio placeholder &d
                diagram.HeaderFooter.FooterCenter = "&d";

                // Optionally adjust the footer margin (in inches)
                diagram.HeaderFooter.FooterMargin.Value = 0.5;

                // Prepare PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Explicitly set the format tracker as required
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Save the diagram as PDF with the configured footer
                diagram.Save(outputPath, pdfOptions);
            }
            catch (Exception ex)
            {
                // Output any errors that occur during processing
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}