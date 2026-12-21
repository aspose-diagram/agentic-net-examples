using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists before attempting to load.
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
                // The diagram object is now available for further processing.
                // Example: output basic information about the loaded diagram.
                int pageCount = diagram.Pages.Count;
                Console.WriteLine($"Diagram loaded successfully. Page count: {pageCount}");

                // Additional processing can be performed here using the 'diagram' variable.
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during loading.
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}