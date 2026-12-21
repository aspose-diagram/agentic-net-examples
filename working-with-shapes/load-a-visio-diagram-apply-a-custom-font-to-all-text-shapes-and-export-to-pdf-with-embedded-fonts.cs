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
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF file
        string outputPath = "output.pdf";
        // Custom font name to apply
        string customFontName = "CustomFont";
        // Folder containing custom font files (optional)
        string fontFolder = "fonts";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify font folder exists (optional, only if it is expected to contain fonts)
        if (!Directory.Exists(fontFolder))
        {
            Console.Error.WriteLine($"Font folder does not exist: {fontFolder}");
            return;
        }

        try
        {
            // Configure load options to include custom font folder
            LoadOptions loadOptions = new LoadOptions();
            loadOptions.FontConfigs.SetFontFolder(fontFolder, true);

            // Load the diagram with the specified load options
            Diagram diagram = new Diagram(inputPath, loadOptions);

            // Set the default font name for fallback rendering
            FontConfigs.DefaultFontName = customFontName;

            // Verify that the custom font is installed on the system
            InstalledFontCollection installedFonts = new InstalledFontCollection();
            bool fontInstalled = installedFonts.Families.Any(f => string.Equals(f.Name, customFontName, StringComparison.OrdinalIgnoreCase));
            if (!fontInstalled)
            {
                Console.Error.WriteLine($"Warning: The custom font \"{customFontName}\" is not installed on the system. Font substitution may occur.");
            }

            // Iterate through all pages and shapes to apply the custom font to text
            for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
            {
                Page page = diagram.Pages[pageIndex];
                for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
                {
                    Shape shape = page.Shapes[shapeIndex];

                    // Check if the shape contains text
                    if (shape.Text != null && !string.IsNullOrEmpty(shape.Text.Value.Text))
                    {
                        // Apply the custom font to each character run in the shape
                        for (int charIndex = 0; charIndex < shape.Chars.Count; charIndex++)
                        {
                            shape.Chars[charIndex].FontName.Value = customFontName;
                        }
                    }
                }
            }

            // Configure PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.SaveFormat = SaveFileFormat.Pdf; // Explicitly set format tracker
            pdfOptions.DefaultFont = customFontName;   // Fallback font for missing glyphs
            pdfOptions.ExportHiddenPage = false;
            pdfOptions.HorizontalResolution = 300;
            pdfOptions.VerticalResolution = 300;
            pdfOptions.JpegQuality = 100;

            // Save the diagram as PDF
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}