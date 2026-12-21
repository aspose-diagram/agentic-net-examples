using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio VDX file path
        string inputPath = "input.vdx";

        // Guard against missing input file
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
                // Verify that the diagram contains at least one page
                if (diagram.Pages == null || diagram.Pages.Count == 0)
                {
                    throw new Exception("Diagram loaded but contains no pages.");
                }

                // Report successful initialization
                Console.WriteLine($"Diagram loaded successfully. Page count: {diagram.Pages.Count}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occurred during loading or verification
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}