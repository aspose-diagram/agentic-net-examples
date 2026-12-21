using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // JSON configuration file path
        string jsonPath = "config.json";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify JSON configuration file exists
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {jsonPath}");
            return;
        }

        // Load color mapping from JSON (shape ID -> hex color)
        Dictionary<string, string> colorMap;
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            colorMap = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonContent);
            if (colorMap == null)
            {
                Console.Error.WriteLine("Failed to parse JSON configuration.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading JSON configuration: {ex.Message}");
            return;
        }

        // Load the Visio diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape currently uses a gradient fill (pattern value 25)
                        if (shape.Fill.FillPattern.Value == 25)
                        {
                            // Determine if a replacement color is defined for this shape
                            string shapeIdKey = shape.ID.ToString();
                            if (colorMap.TryGetValue(shapeIdKey, out string hexColor))
                            {
                                // Replace gradient with solid fill
                                shape.Fill.FillPattern.Value = 1; // Solid fill
                                shape.Fill.FillForegnd.Value = hexColor; // Set solid color
                                // Disable gradient fill explicitly
                                shape.Fill.GradientFill.GradientEnabled.Value = BOOL.False;
                                // Clear any existing gradient stops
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