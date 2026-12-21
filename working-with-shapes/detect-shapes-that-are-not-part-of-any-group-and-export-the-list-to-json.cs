using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output JSON file
        string outputPath = "output.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // List to hold information about shapes not in any group
                List<SimpleShapeInfo> ungroupedShapes = new List<SimpleShapeInfo>();

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip group shapes themselves
                        if (shape.Type == TypeValue.Group)
                            continue;

                        // If the shape is not inside a group, add it to the result list
                        if (shape.IsInGroup() == false)
                        {
                            ungroupedShapes.Add(new SimpleShapeInfo
                            {
                                Page = page.Name,
                                ShapeId = shape.ID
                            });
                        }
                    }
                }

                // Serialize the result to JSON with indentation
                string json = JsonSerializer.Serialize(ungroupedShapes, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to output file
                File.WriteAllText(outputPath, json);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Simple DTO for JSON output
    private class SimpleShapeInfo
    {
        public string Page { get; set; } = string.Empty;
        public long ShapeId { get; set; }
    }
}