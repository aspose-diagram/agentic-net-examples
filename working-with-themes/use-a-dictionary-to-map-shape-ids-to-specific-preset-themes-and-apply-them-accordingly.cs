using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Dictionary mapping shape IDs to preset theme values
            // For demonstration, map a few shape IDs to the Bubble theme
            var themeMap = new Dictionary<long, PresetThemeValue>
            {
                { 1, PresetThemeValue.Bubble },
                { 2, PresetThemeValue.Bubble },
                { 3, PresetThemeValue.Bubble }
            };

            // Apply the mapped preset themes to the corresponding shapes
            foreach (KeyValuePair<long, PresetThemeValue> entry in themeMap)
            {
                long shapeId = entry.Key;
                PresetThemeValue theme = entry.Value;

                // Retrieve the shape by its ID from the first page
                Shape shape = diagram.Pages[0].Shapes.GetShape(shapeId);
                if (shape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {shapeId} not found.");
                    continue;
                }

                // Apply the preset theme to the shape
                shape.PresetTheme = theme;

                // Optionally set a variant and quick style (using default values)
                shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}