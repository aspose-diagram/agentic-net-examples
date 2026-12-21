using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page and one shape
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram contains no pages.");
                    return;
                }

                Page page = diagram.Pages[0];
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("First page contains no shapes.");
                    return;
                }

                // Retrieve the first shape on the first page
                Shape shape = page.Shapes[0];

                // Apply a theme to the shape
                bool success = ApplyTheme(shape, "Bubbles");
                Console.WriteLine($"Theme applied: {success}");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    /// <summary>
    /// Applies a preset theme to the given shape based on the theme name.
    /// Returns true if the theme was recognized and applied; otherwise false.
    /// </summary>
    /// <param name="shape">The shape to modify.</param>
    /// <param name="themeName">The name of the theme (e.g., "Bubbles", "Clouds").</param>
    /// <returns>True if applied successfully; false otherwise.</returns>
    static bool ApplyTheme(Shape shape, string themeName)
    {
        if (shape == null || string.IsNullOrWhiteSpace(themeName))
            return false;

        try
        {
            // Normalize the theme name for case‑insensitive comparison
            string name = themeName.Trim().ToLowerInvariant();

            // Map the theme name to a PresetThemeValue enum member
            switch (name)
            {
                case "bubbles":
                    shape.PresetTheme = PresetThemeValue.Bubble;
                    break;
                case "clouds":
                    shape.PresetTheme = PresetThemeValue.Clouds;
                    break;
                default:
                    // Theme not supported
                    return false;
            }

            // Apply a default variant and quick style
            shape.PresetThemeVariant = PresetThemeVariantValue.Variant1;
            shape.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;

            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error applying theme '{themeName}': {ex.Message}");
            return false;
        }
    }
}