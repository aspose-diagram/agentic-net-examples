using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    // Model representing inheritance flags for a shape
    private class ShapeConfig
    {
        public long ShapeId { get; set; }
        public bool InheritLine { get; set; }
        public bool InheritFill { get; set; }
        public bool InheritText { get; set; }
    }

    static void Main(string[] args)
    {
        // Input diagram, configuration JSON, and output diagram paths
        string inputPath = "input.vsdx";
        string jsonPath = "config.json";
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {jsonPath}");
            return;
        }

        // Read and deserialize JSON configuration
        List<ShapeConfig> configs;
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            configs = JsonSerializer.Deserialize<List<ShapeConfig>>(jsonContent);
            if (configs == null)
            {
                Console.Error.WriteLine("Failed to deserialize configuration.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading configuration: {ex.Message}");
            return;
        }

        // Load the diagram and apply inheritance flags
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                foreach (var cfg in configs)
                {
                    // Find the shape by ID across all pages
                    Shape? shape = FindShapeById(diagram, cfg.ShapeId);
                    if (shape == null)
                    {
                        Console.Error.WriteLine($"Shape with ID {cfg.ShapeId} not found.");
                        continue;
                    }

                    // Apply line inheritance flag
                    if (cfg.InheritLine)
                    {
                        // Use Visio formula to inherit line color
                        shape.Line.LineColor.Ufe.F = "INHERITED()";
                    }
                    else
                    {
                        // Set a default line color when not inheriting
                        shape.Line.LineColor.Value = "#000000";
                    }

                    // Apply fill inheritance flag
                    if (cfg.InheritFill)
                    {
                        // Use Visio formula to inherit fill foreground color
                        shape.Fill.FillForegnd.Ufe.F = "INHERITED()";
                    }
                    else
                    {
                        // Set a default fill foreground color when not inheriting
                        shape.Fill.FillForegnd.Value = "#FFFFFF";
                    }

                    // Text inheritance is not directly supported via a property.
                    // If needed, custom logic can be added here.
                    if (cfg.InheritText)
                    {
                        // TODO: Implement text inheritance handling if required.
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper method to locate a shape by its ID in any page
    private static Shape? FindShapeById(Diagram diagram, long shapeId)
    {
        foreach (Page page in diagram.Pages)
        {
            try
            {
                Shape shape = page.Shapes.GetShape(shapeId);
                return shape;
            }
            catch
            {
                // Shape not on this page; continue searching
            }
        }
        return null;
    }
}