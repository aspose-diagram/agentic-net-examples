using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect IDs of shapes whose universal name starts with "Node_"
                List<long> matchingIds = new List<long>();

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape is not marked for deletion
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check the universal name (NameU) for the required pattern
                        if (!string.IsNullOrEmpty(shape.NameU) && shape.NameU.StartsWith("Node_"))
                        {
                            matchingIds.Add(shape.ID);
                        }
                    }
                }

                // Write the collected IDs to a CSV file
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    // CSV header
                    writer.WriteLine("ShapeID");
                    // Write each ID on its own line
                    foreach (long id in matchingIds)
                    {
                        writer.WriteLine(id);
                    }
                }

                Console.WriteLine($"Extracted {matchingIds.Count} shape IDs to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}