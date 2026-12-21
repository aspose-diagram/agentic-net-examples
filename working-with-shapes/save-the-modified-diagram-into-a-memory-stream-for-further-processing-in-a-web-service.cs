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
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Example modification: set the first page as a background page
                if (diagram.Pages.Count > 0)
                {
                    diagram.Pages[0].Background = BOOL.True;
                }

                // Save the diagram into a memory stream in VSDX format
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    diagram.Save(memoryStream, SaveFileFormat.Vsdx);

                    // Reset the stream position for downstream processing
                    memoryStream.Position = 0;

                    // Demonstrate that the stream contains data
                    Console.WriteLine($"Diagram saved to memory stream. Size: {memoryStream.Length} bytes.");

                    // The memoryStream can now be passed to a web service or further processing
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}