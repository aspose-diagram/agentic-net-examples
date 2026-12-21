using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // External CSV data file (shapeId,category)
        string csvPath = "data.csv";
        // Output Visio file
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"CSV data file does not exist: {csvPath}");
            return;
        }

        // Define category-to-color mapping (hex color strings)
        var categoryColors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "A", "#FF0000" }, // Red
            { "B", "#00FF00" }, // Green
            { "C", "#0000FF" }  // Blue
        };

        // Load the diagram
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Read CSV and build a map of shape ID to category
        var shapeCategoryMap = new Dictionary<long, string>();
        try
        {
            foreach (var line in File.ReadAllLines(csvPath))
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(',');
                if (parts.Length < 2)
                    continue; // Invalid line

                if (long.TryParse(parts[0].Trim(), out long shapeId))
                {
                    string category = parts[1].Trim();
                    shapeCategoryMap[shapeId] = category;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to read CSV data: {ex.Message}");
            return;
        }

        // Apply fill colors based on categories
        try
        {
            // Iterate over each mapping entry
            foreach (var kvp in shapeCategoryMap)
            {
                long shapeId = kvp.Key;
                string category = kvp.Value;

                // Determine color for the category
                if (!categoryColors.TryGetValue(category, out string colorHex))
                {
                    // No color defined for this category; skip
                    continue;
                }

                // Retrieve the shape from the first page (adjust if needed)
                if (diagram.Pages.Count == 0)
                    continue;

                Shape shape = diagram.Pages[0].Shapes.GetShape(shapeId);
                if (shape == null)
                    continue;

                // Set solid fill pattern
                shape.Fill.FillPattern.Value = 1; // Solid fill

                // Set foreground fill color
                shape.Fill.FillForegnd.Value = colorHex;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error while applying fill colors: {ex.Message}");
            return;
        }

        // Save the modified diagram
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}