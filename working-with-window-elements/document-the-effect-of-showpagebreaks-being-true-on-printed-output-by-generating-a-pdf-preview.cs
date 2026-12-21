using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist in the working directory)
        string inputPath = "input.vsdx";
        // Output PDF preview file
        string outputPdfPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Enable page break visibility in all windows
                for (int i = 0; i < diagram.Windows.Count; i++)
                {
                    diagram.Windows[i].ShowPageBreaks = BOOL.True;
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Explicitly set the format tracker
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Apply flate text compression to reduce file size
                pdfOptions.TextCompression = PdfTextCompression.Flate;

                // Save the diagram as a PDF preview
                diagram.Save(outputPdfPath, pdfOptions);
            }

            Console.WriteLine($"PDF preview generated successfully: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}