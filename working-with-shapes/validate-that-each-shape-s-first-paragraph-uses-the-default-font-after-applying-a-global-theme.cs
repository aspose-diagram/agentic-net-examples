using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram path
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Set a default fallback font name (used by the theme and validation)
        FontConfigs.DefaultFontName = "Arial";

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Apply a preset theme to each page (global theme effect)
            foreach (Page page in diagram.Pages)
            {
                // Example theme – Bubble with Variant1
                page.PresetTheme = PresetThemeValue.Bubble;
                page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
            }

            // Validate that each shape's first paragraph uses the default font
            bool hasMismatch = false;
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has at least one paragraph and one character
                    if (shape.Paras.Count == 0 || shape.Chars.Count == 0)
                        continue;

                    // Get the font name of the first character (representing the first paragraph)
                    string fontName = shape.Chars[0].FontName.Value;

                    // Compare with the default font name
                    if (!string.Equals(fontName, FontConfigs.DefaultFontName, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"Font mismatch in shape ID {shape.ID}: '{fontName}' != default '{FontConfigs.DefaultFontName}'");
                        hasMismatch = true;
                    }
                }
            }

            // Report result
            if (hasMismatch)
                throw new Exception("One or more shapes do not use the default font in their first paragraph.");
            else
                Console.WriteLine("All shapes' first paragraphs use the default font.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}