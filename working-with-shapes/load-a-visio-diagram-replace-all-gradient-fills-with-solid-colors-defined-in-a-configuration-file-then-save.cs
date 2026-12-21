using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Configuration file mapping shape universal names to solid fill colors (hex strings)
        string configPath = "config.txt";
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {configPath}");
            return;
        }

        // Output Visio file
        string outputPath = "output.vsdx";

        // Load configuration into a dictionary (case‑insensitive)
        var colorMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var line in File.ReadAllLines(configPath))
            {
                // Skip empty lines and comments
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                    continue;

                var parts = line.Split(new[] { '=' }, 2);
                if (parts.Length == 2)
                {
                    string shapeName = parts[0].Trim();
                    string colorHex = parts[1].Trim();
                    if (!string.IsNullOrEmpty(shapeName) && !string.IsNullOrEmpty(colorHex))
                    {
                        colorMap[shapeName] = colorHex;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading configuration: {ex.Message}");
            return;
        }

        // Load the Visio diagram and replace gradient fills with solid colors
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify shapes that use a gradient fill (FillPattern value 25)
                        if (shape.Fill != null && shape.Fill.FillPattern != null && shape.Fill.FillPattern.Value == 25)
                        {
                            // Determine the replacement solid color based on the shape's universal name
                            string shapeName = shape.NameU ?? string.Empty;
                            string solidColor;
                            if (!colorMap.TryGetValue(shapeName, out solidColor))
                            {
                                // Default to white if no mapping is found
                                solidColor = "#FFFFFF";
                            }

                            // Change fill pattern to solid (value 1)
                            shape.Fill.FillPattern.Value = 1;

                            // Apply the solid fill color
                            shape.Fill.FillForegnd.Value = solidColor;

                            // Disable any existing gradient and clear gradient stops
                            if (shape.Fill.GradientFill != null)
                            {
                                shape.Fill.GradientFill.GradientEnabled.Value = BOOL.False;
                                shape.Fill.GradientFill.GradientStops.Clear();
                            }
                        }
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
}