using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram into memory using a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Output basic information about the loaded diagram
                Console.WriteLine($"Diagram loaded successfully. Page count: {diagram.Pages.Count}");
            }
        }
        catch (Exception ex)
        {
            // Write any loading errors to the error console
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}