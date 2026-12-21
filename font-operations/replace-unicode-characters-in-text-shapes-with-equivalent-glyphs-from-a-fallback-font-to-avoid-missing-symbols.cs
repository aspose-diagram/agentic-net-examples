using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;
using Aspose.Drawing.Text;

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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the fallback font name
            string fallbackFontName = "Arial Unicode MS";

            // Validate that the fallback font is installed on the system
            InstalledFontCollection fontCollection = new InstalledFontCollection();
            bool fontFound = fontCollection.Families.Any(f => f.Name.Equals(fallbackFontName, StringComparison.OrdinalIgnoreCase));
            if (!fontFound)
            {
                Console.Error.WriteLine($"Warning: Fallback font \"{fallbackFontName}\" is not installed. Rendering may still miss symbols.");
            }

            // Set the default font for the diagram to the fallback font
            FontConfigs.DefaultFontName = fallbackFontName;

            // Iterate through all pages and shapes to ensure text objects exist
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip shapes without text
                    if (shape.Text == null || string.IsNullOrEmpty(shape.Text.Value.Text))
                        continue;

                    // Iterate over character runs and assign the fallback font where needed
                    for (int i = 0; i < shape.Chars.Count; i++)
                    {
                        // Set the font name to the fallback font
                        shape.Chars[i].FontName.Value = fallbackFontName;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}