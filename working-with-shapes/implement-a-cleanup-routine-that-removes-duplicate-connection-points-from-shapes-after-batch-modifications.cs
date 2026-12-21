using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Access the shape's connections collection
                    var connections = shape.Connections;

                    // Use a hash set to track unique connection point definitions
                    HashSet<string> uniquePoints = new HashSet<string>();

                    // Iterate backwards to safely remove duplicates
                    for (int i = connections.Count - 1; i >= 0; i--)
                    {
                        Connection conn = connections[i];

                        // Build a key based on the X and Y formulas (if available)
                        string xFormula = conn.X?.Ufe?.F ?? string.Empty;
                        string yFormula = conn.Y?.Ufe?.F ?? string.Empty;
                        string pointKey = $"{xFormula}|{yFormula}";

                        // If the point already exists, remove the duplicate
                        if (uniquePoints.Contains(pointKey))
                        {
                            connections.RemoveAt(i);
                        }
                        else
                        {
                            uniquePoints.Add(pointKey);
                        }
                    }
                }
            }

            // Save the cleaned diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}