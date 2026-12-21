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
        // Font name to target
        string targetFontName = "Arial";

        // Verify input file exists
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
                // Find the font ID that matches the target font name
                int targetFontId = -1;
                foreach (Font font in diagram.Fonts)
                {
                    if (font.Name != null && font.Name.Equals(targetFontName, StringComparison.OrdinalIgnoreCase))
                    {
                        targetFontId = font.ID;
                        break;
                    }
                }

                if (targetFontId == -1)
                {
                    Console.Error.WriteLine($"Target font \"{targetFontName}\" not found in the diagram.");
                }
                else
                {
                    // Iterate through all pages
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through all shapes on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Iterate through all character runs in the shape
                            for (int i = 0; i < shape.Chars.Count; i++)
                            {
                                Aspose.Diagram.Char ch = shape.Chars[i];

                                // Check if the character uses the target font
                                if (ch.Font != null && ch.Font.Value == targetFontId)
                                {
                                    // Preserve existing style (or use Undefined if none)
                                    StyleValue existingStyle = ch.Style != null ? ch.Style.Value : StyleValue.Undefined;
                                    // Apply bold style
                                    ch.Style.Value = existingStyle | StyleValue.Bold;
                                }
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
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}