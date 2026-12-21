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
        // Configuration file path (JSON)
        string configPath = "themeConfig.json";
        // Output diagram path
        string outputPath = "output.vsdx";

        // Verify input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify configuration file exists
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {configPath}");
            return;
        }

        // Load theme configuration
        List<ThemeMapping> mappings;
        try
        {
            string json = File.ReadAllText(configPath);
            mappings = JsonSerializer.Deserialize<List<ThemeMapping>>(json);
            if (mappings == null)
            {
                Console.Error.WriteLine("Failed to parse configuration file.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading configuration: {ex.Message}");
            return;
        }

        // Load the diagram
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
            return;
        }

        // Apply themes based on shape type
        try
        {
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Find a mapping for the current shape's TypeValue
                    ThemeMapping? map = mappings.Find(m => 
                        string.Equals(m.ShapeType, shape.Type.ToString(), StringComparison.OrdinalIgnoreCase));

                    if (map == null)
                        continue; // No mapping for this shape type

                    // Apply preset theme if specified
                    if (!string.IsNullOrWhiteSpace(map.PresetTheme) &&
                        Enum.TryParse<PresetThemeValue>(map.PresetTheme, true, out var themeValue))
                    {
                        shape.PresetTheme = themeValue;
                    }

                    // Apply preset theme variant if specified
                    if (!string.IsNullOrWhiteSpace(map.PresetThemeVariant) &&
                        Enum.TryParse<PresetThemeVariantValue>(map.PresetThemeVariant, true, out var variantValue))
                    {
                        shape.PresetThemeVariant = variantValue;
                    }

                    // Apply quick style if specified
                    if (!string.IsNullOrWhiteSpace(map.PresetQuickStyle) &&
                        Enum.TryParse<PresetQuickStyleValue>(map.PresetQuickStyle, true, out var quickStyleValue))
                    {
                        shape.PresetThemeQuickStyle = quickStyleValue;
                    }

                    // Example of applying style matrix (optional, based on config)
                    if (!string.IsNullOrWhiteSpace(map.StyleMatrics) &&
                        Enum.TryParse<PresetStyleMatricsValue>(map.StyleMatrics, true, out var styleMatrics) &&
                        !string.IsNullOrWhiteSpace(map.ColorMatrics) &&
                        Enum.TryParse<PresetColorMatricsValue>(map.ColorMatrics, true, out var colorMatrics))
                    {
                        shape.SetPresetThemeStyleMatrics(styleMatrics, colorMatrics);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error applying themes: {ex.Message}");
            return;
        }

        // Save the modified diagram
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
        }
    }

    // Helper class representing a mapping from shape type to theme settings
    private class ThemeMapping
    {
        public string ShapeType { get; set; } = string.Empty;               // e.g., "Rectangle", "Ellipse"
        public string PresetTheme { get; set; } = string.Empty;            // e.g., "Bubble"
        public string PresetThemeVariant { get; set; } = string.Empty;     // e.g., "Variant1"
        public string PresetQuickStyle { get; set; } = string.Empty;       // e.g., "VariantStyle2"
        public string StyleMatrics { get; set; } = string.Empty;           // e.g., "Style2"
        public string ColorMatrics { get; set; } = string.Empty;           // e.g., "Color7"
    }
}