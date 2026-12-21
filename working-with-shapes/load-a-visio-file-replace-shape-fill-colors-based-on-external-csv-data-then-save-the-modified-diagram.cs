using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file, CSV mapping file, and output file paths
        string inputPath = "input.vsdx";
        string csvPath = "colors.csv";
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"CSV file does not exist: {csvPath}");
            return;
        }

        // Load CSV data into a dictionary: shape ID -> fill color (hex string)
        var colorMap = new Dictionary<long, string>();
        try
        {
            foreach (var line in File.ReadAllLines(csvPath))
            {
                // Skip empty lines
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var parts = line.Split(',');
                if (parts.Length < 2)
                    continue; // Invalid line, ignore

                if (long.TryParse(parts[0].Trim(), out long shapeId))
                {
                    string colorHex = parts[1].Trim();
                    // Ensure color starts with '#'
                    if (!colorHex.StartsWith("#"))
                        colorHex = "#" + colorHex;
                    colorMap[shapeId] = colorHex;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading CSV file: {ex.Message}");
            return;
        }

        // Load the Visio diagram
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading Visio file: {ex.Message}");
            return;
        }

        // Iterate through all pages and apply fill colors based on the CSV mapping
        try
        {
            foreach (Page page in diagram.Pages)
            {
                // Collect shape IDs present on this page
                var shapeIds = new List<long>();
                foreach (Shape shape in page.Shapes)
                {
                    shapeIds.Add(shape.ID);
                }

                // Apply color changes where a mapping exists
                foreach (long shapeId in shapeIds)
                {
                    if (colorMap.TryGetValue(shapeId, out string fillColor))
                    {
                        Shape shape = page.Shapes.GetShape(shapeId);
                        if (shape != null)
                        {
                            // Set solid fill pattern
                            shape.Fill.FillPattern.Value = 1;
                            // Apply the new fill foreground color
                            shape.Fill.FillForegnd.Value = fillColor;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing shapes: {ex.Message}");
            return;
        }

        // Save the modified diagram
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving Visio file: {ex.Message}");
            return;
        }

        Console.WriteLine("Diagram processing completed successfully.");
    }
}