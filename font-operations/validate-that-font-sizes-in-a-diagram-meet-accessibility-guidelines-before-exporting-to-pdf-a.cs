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
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Set a default fallback font for rendering
        FontConfigs.DefaultFontName = "Arial";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // -------------------------------------------------
                // Validate that all fonts used in the diagram are installed on the system
                // -------------------------------------------------
                bool missingFont = false;
                InstalledFontCollection installedFonts = new InstalledFontCollection();
                var installedNames = installedFonts.Families
                    .Select(f => f.Name)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                foreach (Aspose.Diagram.Font font in diagram.Fonts)
                {
                    if (!installedNames.Contains(font.Name))
                    {
                        Console.WriteLine($"Warning: Font \"{font.Name}\" used in diagram is not installed on the system.");
                        missingFont = true;
                    }
                }

                // -------------------------------------------------
                // Validate that all character font sizes meet the minimum accessibility size (12 pt)
                // -------------------------------------------------
                bool sizeIssue = false;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Iterate over character runs
                        for (int i = 0; i < shape.Chars.Count; i++)
                        {
                            Aspose.Diagram.Char ch = shape.Chars[i];
                            double fontSize = ch.Size.Value;
                            if (fontSize < 12.0)
                            {
                                Console.WriteLine($"Warning: Shape ID {shape.ID} contains a character with font size {fontSize} pt (minimum 12 pt required).");
                                sizeIssue = true;
                            }
                        }
                    }
                }

                // -------------------------------------------------
                // If there are issues, decide whether to abort or continue.
                // Here we continue but inform the user.
                // -------------------------------------------------
                if (missingFont)
                {
                    Console.WriteLine("Some fonts are missing. The default fallback font will be used where necessary.");
                }

                if (sizeIssue)
                {
                    Console.WriteLine("Some font sizes are below the recommended minimum.");
                }

                // -------------------------------------------------
                // Configure PDF/A export options
                // -------------------------------------------------
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.Compliance = PdfCompliance.PdfA1b; // Export as PDF/A-1b
                pdfOptions.DefaultFont = "Arial"; // Fallback font for missing glyphs

                // -------------------------------------------------
                // Save the diagram as PDF/A
                // -------------------------------------------------
                diagram.Save(outputPath, pdfOptions);
                Console.WriteLine($"Diagram successfully saved to PDF/A at: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}