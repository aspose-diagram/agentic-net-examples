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

        Diagram diagram = null;
        try
        {
            // Load the diagram from the input file
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Ensure the diagram has at least one page and one shape
        if (diagram.Pages.Count == 0)
        {
            Console.Error.WriteLine("The diagram contains no pages.");
            return;
        }

        var page = diagram.Pages[0];
        if (page.Shapes.Count == 0)
        {
            Console.Error.WriteLine("The first page contains no shapes.");
            return;
        }

        // Retrieve the first shape on the page
        Shape shape = page.Shapes[0];

        try
        {
            // Attempt to apply a preset theme, variant, and quick style to the shape
            // These properties are write‑only; they may throw if the shape lacks style data
            shape.PresetTheme = PresetThemeValue.Bubble;
            shape.PresetThemeVariant = PresetThemeVariantValue.Variant3;
            shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle2;
        }
        catch (Exception ex)
        {
            // Handle exceptions that occur when the shape does not have style data
            Console.Error.WriteLine($"Error applying theme to shape ID {shape.ID}: {ex.Message}");
            // Continue without applying the theme or exit as needed; here we choose to exit
            return;
        }

        try
        {
            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}