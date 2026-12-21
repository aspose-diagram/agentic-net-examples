using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the target fill color (hex string, case-insensitive)
            string targetFillColor = "#FF0000";

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve the shape's foreground fill color
                    string fillColor = shape.Fill.FillForegnd.Value;

                    // If the fill color matches the target, apply a preset theme
                    if (!string.IsNullOrWhiteSpace(fillColor) &&
                        string.Equals(fillColor, targetFillColor, StringComparison.OrdinalIgnoreCase))
                    {
                        // Apply a preset theme to the shape
                        shape.PresetTheme = PresetThemeValue.Bubble;

                        // Optionally set a theme variant and quick style if needed
                        // These properties are write‑only; they will be ignored if the enum values are unavailable
                        shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                        shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}