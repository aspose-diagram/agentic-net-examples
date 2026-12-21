using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;
        try
        {
            // Load the diagram from the input file.
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Ensure the diagram has at least one page and one shape.
        if (diagram.Pages.Count == 0)
        {
            Console.Error.WriteLine("Diagram contains no pages.");
            return;
        }

        var page = diagram.Pages[0];
        if (page.Shapes.Count == 0)
        {
            Console.Error.WriteLine("First page contains no shapes.");
            return;
        }

        // Retrieve the first shape on the page.
        Shape shape = page.Shapes[0];

        // Attempt to apply a preset theme to the shape.
        try
        {
            // Set the preset theme, variant, and quick style.
            shape.PresetTheme = PresetThemeValue.Bubble;
            shape.PresetThemeVariant = PresetThemeVariantValue.Variant3;
            shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle2;
        }
        catch (Exception ex)
        {
            // Handle cases where the shape type does not support theming.
            Console.Error.WriteLine($"Failed to apply theme to shape ID {shape.ID}: {ex.Message}");
        }

        try
        {
            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}