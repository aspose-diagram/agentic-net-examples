using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Ensure the input file exists before attempting to load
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
                    Console.Error.WriteLine("Diagram loaded but contains no pages.");
                    return;
                }

                // Count total shapes across all pages
                int totalShapes = 0;
                foreach (Page page in diagram.Pages)
                {
                    if (page.Shapes != null)
                    {
                        totalShapes += page.Shapes.Count;
                    }
                }

                // Report successful parsing and basic statistics
                Console.WriteLine($"Diagram loaded successfully from '{inputPath}'.");
                Console.WriteLine($"Pages: {diagram.Pages.Count}, Total Shapes: {totalShapes}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during loading
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}