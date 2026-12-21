using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;
        FileStream outputStream = null;

        try
        {
            // Load the Visio diagram from the input file
            diagram = new Diagram(inputPath);

            // Configure PDF save options (high quality settings)
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.JpegQuality = 100;
            pdfOptions.HorizontalResolution = 300;
            pdfOptions.VerticalResolution = 300;
            pdfOptions.Compliance = PdfCompliance.PdfA1b;

            // Open a FileStream for the output PDF
            outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write);

            // Perform the conversion and save the diagram to the stream
            diagram.Save(outputStream, pdfOptions);
        }
        catch (Exception ex)
        {
            // Log any errors that occur during loading or conversion
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
        finally
        {
            // Ensure the FileStream is properly closed
            if (outputStream != null)
            {
                try
                {
                    outputStream.Close();
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Error closing output stream: {ex.Message}");
                }
            }
        }
    }
}