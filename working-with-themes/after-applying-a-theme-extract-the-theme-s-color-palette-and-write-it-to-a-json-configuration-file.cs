using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path for the theme color palette
        string outputPath = "themePalette.json";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Apply a preset theme to the first page (example: Bubble theme with Variant1)
            if (diagram.Pages.Count > 0)
            {
                // Apply theme to the page
                diagram.Pages[0].PresetTheme = PresetThemeValue.Bubble;
                diagram.Pages[0].PresetThemeVariant = PresetThemeVariantValue.Variant1;
            }

            // Extract the diagram's color palette
            List<object> palette = new List<object>();
            foreach (ColorEntry entry in diagram.Colors)
            {
                // Convert Aspose.Drawing.Color to hex string
                string hex = $"#{entry.Color.R:X2}{entry.Color.G:X2}{entry.Color.B:X2}";
                palette.Add(new { Index = entry.IX, Hex = hex });
            }

            // Serialize the palette to JSON with indentation
            string json = JsonSerializer.Serialize(palette, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}