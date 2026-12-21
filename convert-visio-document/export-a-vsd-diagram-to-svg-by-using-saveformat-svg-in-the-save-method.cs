using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsd";
        string outputPath = "output.svg";

        // Verify that the input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Export the diagram to SVG format
                diagram.Save(outputPath, SaveFileFormat.Svg);
                Console.WriteLine($"Diagram successfully exported to SVG: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or saving
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}