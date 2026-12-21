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
                // Diagram successfully loaded; you can now work with the 'diagram' object.
                Console.WriteLine("Diagram loaded successfully.");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading.
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}