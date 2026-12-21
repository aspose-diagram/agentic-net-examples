using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing.Text;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output preview image path
        string outputPath = "output.png";
        // User‑specified font name to apply to all captions
        string fontName = "Arial";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Validate that the requested font is installed on the system
        try
        {
            InstalledFontCollection fontCollection = new InstalledFontCollection();
            bool fontExists = fontCollection.Families.Any(f => string.Equals(f.Name, fontName, StringComparison.OrdinalIgnoreCase));
            if (!fontExists)
            {
                Console.Error.WriteLine($"Warning: Font \"{fontName}\" is not installed on the system. Fallback font will be used.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error while checking installed fonts: {ex.Message}");
            // Continue execution; font validation failure should not stop processing
        }

        // Set the default font for Aspose.Diagram rendering (fallback)
        FontConfigs.DefaultFontName = fontName;

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over all pages and shapes to apply the font to every character
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Apply font to each character run in the shape
                        for (int i = 0; i < shape.Chars.Count; i++)
                        {
                            // Set the FontName property for the character
                            shape.Chars[i].FontName.Value = fontName;
                        }
                    }
                }

                // Prepare image save options for PNG preview (first page only)
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                saveOptions.PageIndex = 0;   // first page
                saveOptions.PageCount = 1;   // export only one page

                // Save the preview image
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}