using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output SVG file path
        string outputPath = "output.svg";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Apply a page-level theme to each page
                foreach (Page page in diagram.Pages)
                {
                    // Set a preset theme (e.g., Bubble) and a variant
                    page.PresetTheme = PresetThemeValue.Bubble;
                    page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                }

                // Configure SVG save options
                SVGSaveOptions svgOptions = new SVGSaveOptions
                {
                    // Do not export guide shapes
                    ExportGuideShapes = false,
                    // Do not export comments
                    IsExportComments = false,
                    // Fit the SVG to the viewport (preserves viewbox)
                    SVGFitToViewPort = true,
                    // Export the first page (index 0)
                    PageIndex = 0
                    // PageCount is optional; if needed, uncomment the line below
                    // PageCount = diagram.Pages.Count
                };

                // Save the diagram as SVG using the configured options
                diagram.Save(outputPath, svgOptions);
            }

            Console.WriteLine($"Diagram successfully exported to SVG: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during SVG export: {ex.Message}");
        }
    }
}