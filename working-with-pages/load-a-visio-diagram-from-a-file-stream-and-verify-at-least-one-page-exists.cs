using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Open a file stream for the Visio document.
            using (FileStream stream = new FileStream(inputPath, FileMode.Open))
            {
                // Load the diagram from the stream.
                using (Diagram diagram = new Diagram(stream))
                {
                    // Verify that the diagram contains at least one page.
                    if (diagram.Pages.Count > 0)
                    {
                        Console.WriteLine($"Diagram loaded successfully. Page count: {diagram.Pages.Count}");
                    }
                    else
                    {
                        Console.Error.WriteLine("Diagram loaded but contains no pages.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading or verification.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}