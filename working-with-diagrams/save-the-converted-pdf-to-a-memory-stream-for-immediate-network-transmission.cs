using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a memory stream to hold the PDF output
                using (MemoryStream pdfStream = new MemoryStream())
                {
                    // Save the diagram as PDF into the memory stream
                    diagram.Save(pdfStream, SaveFileFormat.Pdf);

                    // Reset stream position for reading/transmission
                    pdfStream.Position = 0;

                    // Example output: report the size of the generated PDF
                    Console.WriteLine($"PDF saved to memory stream, size: {pdfStream.Length} bytes.");

                    // At this point, pdfStream can be sent over the network
                    // (e.g., write to a network socket, HTTP response, etc.)
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}