using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        // Output merged diagram path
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
            using (Diagram diagram1 = new Diagram(inputPath))
            {
                // Load the second diagram to be merged
                using (Diagram diagram2 = new Diagram(secondPath))
                {
                    // Combine the second diagram into the first one.
                    // This merges pages, masters, and resolves duplicate shape IDs automatically.
                    diagram1.Combine(diagram2);
                }

                // Save the merged diagram to the output file in VSDX format
                diagram1.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagrams merged successfully. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}