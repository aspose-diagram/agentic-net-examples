using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";
        string outputPath = "output.vsdx";

        // Verify that input files exist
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
            // Load the first diagram as the target diagram
            using (Diagram targetDiagram = new Diagram(inputPath))
            {
                // Load the second diagram to be merged into the target
                using (Diagram sourceDiagram = new Diagram(secondPath))
                {
                    // Combine all pages and masters from source into target
                    targetDiagram.Combine(sourceDiagram);
                }

                // Save the merged diagram to the output file
                targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error during diagram merge: {ex.Message}");
        }
    }
}