using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

        // Target font name for kerning adjustment (Kerning not directly supported; using bold as a visual alternative)
        string targetFontName = "Arial";

        try
        {
            // Load diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape contains text
                        if (shape.Text == null || string.IsNullOrEmpty(shape.Text.Value.Text))
                            continue;

                        // Iterate through all character runs in the shape
                        for (int charIndex = 0; charIndex < shape.Chars.Count; charIndex++)
                        {
                            // Retrieve the character run
                            Aspose.Diagram.Char ch = shape.Chars[charIndex];

                            // Get the font index used by this character run
                            int fontIdx = ch.Font.Value;

                            // Validate font index range
                            if (fontIdx <= 0 || fontIdx > diagram.Fonts.Count)
                                continue;

                            // Retrieve the actual font object from the diagram's font collection
                            Aspose.Diagram.Font font = diagram.Fonts[fontIdx - 1];

                            // Check if the character uses the target font
                            if (font.Name.Equals(targetFontName, StringComparison.OrdinalIgnoreCase))
                            {
                                // Apply a bold style as a visual substitute for kerning adjustment
                                ch.Style.Value |= StyleValue.Bold;
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}