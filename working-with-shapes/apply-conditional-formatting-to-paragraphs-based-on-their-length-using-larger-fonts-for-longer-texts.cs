using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages.
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Iterate through all shapes on the page.
                    for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
                    {
                        Shape shape = page.Shapes[shapeIndex];

                        // Skip deleted shapes.
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve plain text of the shape.
                        string plainText = shape.Text?.Value?.Text ?? string.Empty;
                        int length = plainText.Length;

                        // Determine font size (points) based on text length.
                        double fontSizePoints;
                        if (length > 50)
                            fontSizePoints = 14.0; // Larger font for long texts.
                        else if (length > 20)
                            fontSizePoints = 12.0; // Medium font.
                        else
                            fontSizePoints = 10.0; // Small font.

                        // Convert points to inches (Aspose.Diagram uses inches for size).
                        double fontSizeInches = fontSizePoints / 72.0;

                        // Apply formatting to each character in the shape.
                        for (int charIndex = 0; charIndex < shape.Chars.Count; charIndex++)
                        {
                            // Use fully qualified Aspose.Diagram.Char to avoid ambiguity.
                            Aspose.Diagram.Char ch = shape.Chars[charIndex];

                            // Set the font size.
                            ch.Size.Value = fontSizeInches;

                            // Apply bold style while preserving existing styles.
                            ch.Style.Value |= StyleValue.Bold;
                        }
                    }
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}