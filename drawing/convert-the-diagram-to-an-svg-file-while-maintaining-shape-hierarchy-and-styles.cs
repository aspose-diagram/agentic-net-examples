using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.AutoLayout; // Required for AutoSpaceOptions

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output SVG file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.svg";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Auto-space shapes on each page to preserve layout before export
                AutoSpaceOptions autoSpace = new AutoSpaceOptions();
                autoSpace.DistanceInHorizontal = 0.5; // default horizontal spacing
                autoSpace.DistanceInVertical = 0.5;   // default vertical spacing

                foreach (Page page in diagram.Pages)
                {
                    // Apply auto-spacing to all shapes on the page
                    page.AutoSpaceShapes(page.Shapes, autoSpace);
                }

                // Configure SVG save options to keep hierarchy and styles
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                svgOptions.SVGFitToViewPort = true;      // Fit SVG to viewport (bool, not BOOL)
                svgOptions.ExportGuideShapes = true;     // Export guide shapes (bool, not BOOL)
                svgOptions.IsExportComments = true;      // Include comments/alt text (bool, not BOOL)
                svgOptions.ExportHiddenPage = false;     // Do not export hidden pages (bool, not BOOL)

                // Save the diagram as an SVG file using the configured options
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}
