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
        // Define input Visio file and output TIFF file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.tiff";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ------------------------------------------------------------
                // Font validation: warn if any fonts used in the diagram are not
                // installed on the system. This helps preserve original font
                // styles and weights during rendering.
                // ------------------------------------------------------------
                InstalledFontCollection installedFonts = new InstalledFontCollection();
                var installedNames = installedFonts.Families
                    .Select(f => f.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                foreach (Font font in diagram.Fonts)
                {
                    if (!installedNames.Contains(font.Name))
                    {
                        Console.WriteLine($"Warning: Font '{font.Name}' used in diagram is not installed on the system.");
                    }
                }

                // ------------------------------------------------------------
                // Configure high‑resolution TIFF export options.
                // - Use LZW compression for efficient file size.
                // - Set DPI via the Resolution property (300 DPI).
                // - Export all pages in the document.
                // ------------------------------------------------------------
                ImageSaveOptions options = new ImageSaveOptions(SaveFileFormat.Tiff);
                options.TiffCompression = TiffCompression.Lzw;
                options.Resolution = 300f;               // 300 DPI
                options.PageIndex = 0;                    // Start from the first page
                options.PageCount = diagram.Pages.Count;  // Export all pages

                // ------------------------------------------------------------
                // Save the diagram as a high‑resolution TIFF image.
                // ------------------------------------------------------------
                diagram.Save(outputPath, options);
                Console.WriteLine($"Diagram successfully saved to TIFF: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}