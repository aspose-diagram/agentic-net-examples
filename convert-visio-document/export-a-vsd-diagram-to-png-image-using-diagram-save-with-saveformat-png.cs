using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file (VSD format)
        string inputPath = "input.vsd";
        // Output PNG image file
        string outputPath = "output.png";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Export the entire diagram to a PNG image
                diagram.Save(outputPath, SaveFileFormat.Png);
            }

            Console.WriteLine($"Diagram successfully exported to PNG: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or saving
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}