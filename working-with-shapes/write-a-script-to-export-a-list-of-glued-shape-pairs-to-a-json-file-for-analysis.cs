using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path
        string outputPath = "output.json";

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

            // List to hold glued shape pairs
            var gluedPairs = new List<GluedPair>();

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Collect all shapes on the page
                var shapes = new List<Shape>();
                foreach (Shape shape in page.Shapes)
                {
                    shapes.Add(shape);
                }

                // Compare each shape with every other shape to find glued pairs
                for (int i = 0; i < shapes.Count; i++)
                {
                    Shape shapeA = shapes[i];
                    for (int j = i + 1; j < shapes.Count; j++)
                    {
                        Shape shapeB = shapes[j];
                        // Check if the two shapes are glued together
                        bool areGlued = shapeA.IsGlued(shapeB);
                        if (areGlued)
                        {
                            gluedPairs.Add(new GluedPair
                            {
                                Shape1Id = shapeA.ID,
                                Shape1Name = shapeA.Name,
                                Shape2Id = shapeB.ID,
                                Shape2Name = shapeB.Name
                            });
                        }
                    }
                }
            }

            // Serialize the list to JSON with indentation
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(gluedPairs, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper class to represent a glued shape pair
    private class GluedPair
    {
        public long Shape1Id { get; set; }
        public string Shape1Name { get; set; }
        public long Shape2Id { get; set; }
        public string Shape2Name { get; set; }
    }
}