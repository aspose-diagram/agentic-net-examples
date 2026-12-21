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

            // Retrieve the first page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }
            Page page = diagram.Pages[0];

            // Retrieve the first shape on the page
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The page contains no shapes.");
                return;
            }
            // Shapes are accessed via GetShape using the shape ID
            long shapeId = page.Shapes[0].ID;
            Shape shape = page.Shapes.GetShape(shapeId);

            // Apply the preset theme "Bubble" to the shape
            shape.PresetTheme = PresetThemeValue.Bubble;

            // Optionally, set a variant and quick style to demonstrate further changes
            shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
            shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;

            // Confirmation message (properties are write‑only, so we log the actions)
            Console.WriteLine("Preset theme 'Bubble' applied to shape ID " + shapeId);
            Console.WriteLine("PresetThemeVariant set to Variant1");
            Console.WriteLine("PresetThemeQuickStyle set to VariantStyle1");

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred: " + ex.Message);
        }
    }
}