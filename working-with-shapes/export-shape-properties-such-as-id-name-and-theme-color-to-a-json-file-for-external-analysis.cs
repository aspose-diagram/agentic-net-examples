using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.json";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare a list to hold shape information.
                var shapeInfos = new List<ShapeInfo>();

                // Iterate through all pages in the diagram.
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Iterate through all shapes on the current page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve shape ID.
                        long shapeId = shape.ID;

                        // Retrieve shape name; fallback to empty string if null.
                        string shapeName = shape.Name ?? string.Empty;

                        // Retrieve theme color (using FillForegnd value as the color string).
                        // If the Fill or FillForegnd is null, use empty string.
                        string themeColor = string.Empty;
                        if (shape.Fill != null && shape.Fill.FillForegnd != null && shape.Fill.FillForegnd.Value != null)
                        {
                            themeColor = shape.Fill.FillForegnd.Value;
                        }

                        // Add the collected information to the list.
                        shapeInfos.Add(new ShapeInfo
                        {
                            Id = shapeId,
                            Name = shapeName,
                            ThemeColor = themeColor
                        });
                    }
                }

                // Serialize the shape information to JSON with indentation.
                string json = JsonSerializer.Serialize(shapeInfos, new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON content to the output file.
                File.WriteAllText(outputPath, json);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Simple DTO class for JSON serialization of shape properties.
    private class ShapeInfo
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string ThemeColor { get; set; }
    }
}