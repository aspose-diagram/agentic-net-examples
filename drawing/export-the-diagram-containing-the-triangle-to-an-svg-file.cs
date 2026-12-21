using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file containing the triangle and output SVG file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.svg";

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
                // Export the entire diagram to SVG format
                diagram.Save(outputPath, SaveFileFormat.Svg);
                Console.WriteLine($"Diagram successfully exported to SVG: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or saving
            Console.Error.WriteLine($"Error during SVG export: {ex.Message}");
        }
    }
}