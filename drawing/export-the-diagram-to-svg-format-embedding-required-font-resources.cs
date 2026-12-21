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
        // Output SVG file
        string outputPath = "output.svg";
        // Optional folder containing additional fonts
        string fontFolder = "fonts";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Set a default fallback font
            FontConfigs.DefaultFontName = "Arial";

            // Add a custom font folder if it exists
            if (Directory.Exists(fontFolder))
            {
                FontConfigs.SetFontFolder(fontFolder, true);
            }

            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Validate that fonts used in the diagram are installed on the system
                try
                {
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
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Font validation error: {ex.Message}");
                }

                // Configure SVG save options
                SVGSaveOptions svgOptions = new SVGSaveOptions
                {
                    // Fit the SVG to the viewport (preserve viewbox)
                    SVGFitToViewPort = true,
                    // Do not export guide shapes
                    ExportGuideShapes = false,
                    // Do not export comments
                    IsExportComments = false,
                    // Export starting from the first page
                    PageIndex = 0
                    // PageCount property is not required; default behavior exports all pages
                };

                // Export the diagram to SVG, embedding required font resources
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
