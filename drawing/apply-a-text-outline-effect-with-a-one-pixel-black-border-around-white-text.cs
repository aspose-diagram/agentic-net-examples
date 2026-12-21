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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page to work with
                Page page;
                if (diagram.Pages.Count > 0)
                {
                    page = diagram.Pages[0];
                }
                else
                {
                    // Create a new empty page and add it to the diagram
                    Page newPage = new Page();
                    diagram.Pages.Add(newPage);
                    page = newPage;
                }

                // Text parameters
                string text = "Sample Text";
                double pinX = 2.0;   // X position (in inches)
                double pinY = 2.0;   // Y position (in inches)
                double width = 4.0;  // Width of the text box (in inches)
                double height = 1.0; // Height of the text box (in inches)

                // Font sizes (points converted to inches)
                double fontSizePoints = 12.0;          // Desired visible font size
                double outlineIncreasePoints = 1.0;   // Extra size for outline effect
                double fontSizeInches = fontSizePoints / 72.0;
                double outlineSizeInches = (fontSizePoints + outlineIncreasePoints) / 72.0;

                // ------------------------------------------------------------
                // Add black outline text (slightly larger font)
                // ------------------------------------------------------------
                Shape outlineShape = page.AddText(pinX, pinY, width, height, text);
                // Create a character run for the outline
                Aspose.Diagram.Char outlineChar = new Aspose.Diagram.Char();
                outlineChar.IX = 0;                         // Index of the character run
                outlineChar.Color.Value = "#000000";        // Black color for outline
                outlineChar.Size.Value = outlineSizeInches; // Larger size to act as border
                // Add the character run to the shape
                outlineShape.Chars.Add(outlineChar);

                // ------------------------------------------------------------
                // Add white main text on top (normal font size)
                // ------------------------------------------------------------
                Shape mainShape = page.AddText(pinX, pinY, width, height, text);
                // Create a character run for the main text
                Aspose.Diagram.Char mainChar = new Aspose.Diagram.Char();
                mainChar.IX = 0;                     // Index of the character run
                mainChar.Color.Value = "#FFFFFF";    // White color for main text
                mainChar.Size.Value = fontSizeInches; // Normal font size
                // Add the character run to the shape
                mainShape.Chars.Add(mainChar);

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