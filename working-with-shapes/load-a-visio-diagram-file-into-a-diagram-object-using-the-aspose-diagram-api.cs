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
            // Load the Visio diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Example operation: output the number of pages in the diagram.
                Console.WriteLine($"Diagram loaded successfully. Page count: {diagram.Pages.Count}");
            }
        }
        catch (Exception ex)
        {
            // Write any loading errors to the error console.
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}