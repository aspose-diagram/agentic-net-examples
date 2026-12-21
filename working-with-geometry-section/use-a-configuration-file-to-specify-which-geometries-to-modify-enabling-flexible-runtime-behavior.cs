using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram path
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Configuration file path (JSON)
        string configPath = "config.json";
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {configPath}");
            return;
        }

        // Output diagram path
        string outputPath = "output.vsdx";

        // Read and deserialize configuration
        List<ShapeModification> modifications;
        try
        {
            string json = File.ReadAllText(configPath);
            modifications = JsonSerializer.Deserialize<List<ShapeModification>>(json);
            if (modifications == null)
            {
                Console.Error.WriteLine("Failed to parse configuration.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading configuration: {ex.Message}");
            return;
        }

        // Load the diagram and apply modifications
        try
        {
            Diagram diagram = new Diagram(inputPath);

            foreach (var mod in modifications)
            {
                // Find the shape with the specified ID across all pages
                Shape? targetShape = FindShapeById(diagram, mod.ShapeId);
                if (targetShape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {mod.ShapeId} not found.");
                    continue;
                }

                // Ensure the shape has at least one geometry; create if missing
                if (targetShape.Geoms.Count == 0)
                {
                    // Create a new geometry and add it to the shape
                    Geom newGeom = new Geom();
                    targetShape.Geoms.Add(newGeom);
                }

                // Use the first geometry for modifications
                Geom geom = (Geom)targetShape.Geoms[0];

                // Append each line segment defined in the configuration
                foreach (var line in mod.Lines)
                {
                    LineTo segment = new LineTo();
                    segment.X.Value = line.X;
                    segment.Y.Value = line.Y;
                    // Ensure the segment is active
                    segment.Del = BOOL.False;
                    geom.CoordinateCol.Add(segment);
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper method to locate a shape by its ID across all pages
    private static Shape? FindShapeById(Diagram diagram, int shapeId)
    {
        foreach (Page page in diagram.Pages)
        {
            foreach (Shape shape in page.Shapes)
            {
                if (shape.ID == shapeId)
                {
                    return shape;
                }
            }
        }
        return null;
    }
}

// Classes representing the JSON configuration structure
public class ShapeModification
{
    public int ShapeId { get; set; }
    public List<LineDefinition> Lines { get; set; } = new List<LineDefinition>();
}

public class LineDefinition
{
    public double X { get; set; }
    public double Y { get; set; }
}