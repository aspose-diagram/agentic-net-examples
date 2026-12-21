using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio files and output file
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load the first diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load the second diagram to be merged
                using (Diagram secondDiagram = new Diagram(secondPath))
                {
                    // Merge the second diagram into the first, preserving layers and connections
                    diagram.Combine(secondDiagram);
                }

                // Save the combined diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during merging diagrams: {ex.Message}");
        }
    }
}