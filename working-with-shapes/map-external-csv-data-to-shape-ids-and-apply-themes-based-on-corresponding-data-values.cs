using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // CSV file containing shape ID and theme name
        string csvPath = "data.csv";
        // Output Visio diagram path
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(csvPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {csvPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read all CSV lines
                string[] lines = File.ReadAllLines(csvPath);
                foreach (string line in lines)
                {
                    // Skip empty lines
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    // Expected format: ShapeId,ThemeName
                    string[] parts = line.Split(',');
                    if (parts.Length < 2)
                        continue; // Invalid line, ignore

                    // Parse shape ID
                    if (!long.TryParse(parts[0].Trim(), out long shapeId))
                        continue; // Invalid ID, ignore

                    // Theme name (case‑insensitive)
                    string themeName = parts[1].Trim().ToLowerInvariant();

                    // Locate the shape across all pages
                    Shape targetShape = null;
                    foreach (Page page in diagram.Pages)
                    {
                        Shape shape = page.Shapes.GetShape(shapeId);
                        if (shape != null)
                        {
                            targetShape = shape;
                            break;
                        }
                    }

                    // If shape not found, continue to next record
                    if (targetShape == null)
                        continue;

                    // Apply theme based on CSV value
                    // Currently only the "bubble" theme is supported by the API
                    if (themeName == "bubble")
                    {
                        // Assign a preset theme and its variant/quickstyle
                        targetShape.PresetTheme = PresetThemeValue.Bubble;
                        targetShape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                        targetShape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;
                    }
                    // Additional theme mappings can be added here when supported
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