using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files (source diagrams)
        string sourcePath1 = "source1.vsdx";
        string sourcePath2 = "source2.vsdx";

        // Output diagram file (target diagram)
        string outputPath = "output.vsdx";

        // Verify that source files exist
        if (!File.Exists(sourcePath1))
        {
            Console.Error.WriteLine($"Input file does not exist: {sourcePath1}");
            return;
        }
        if (!File.Exists(sourcePath2))
        {
            Console.Error.WriteLine($"Input file does not exist: {sourcePath2}");
            return;
        }

        try
        {
            // Create an empty target diagram
            using (Diagram targetDiagram = new Diagram())
            {
                // Load first source diagram and combine its pages into the target
                using (Diagram sourceDiagram1 = new Diagram(sourcePath1))
                {
                    targetDiagram.Combine(sourceDiagram1);
                }

                // Load second source diagram and combine its pages into the target
                using (Diagram sourceDiagram2 = new Diagram(sourcePath2))
                {
                    targetDiagram.Combine(sourceDiagram2);
                }

                // Save the merged diagram to the output file
                targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Merged diagram saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}