using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram file
        string inputPath = "input.vsdx";

        // Output SVG file
        string outputPath = "output.svg";

        // Verify that the input file exists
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
                // Perform auto‑spacing to refresh geometries on each page
                AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
                foreach (Page page in diagram.Pages)
                {
                    page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
                }

                // Configure SVG save options
                SVGSaveOptions svgOptions = new SVGSaveOptions
                {
                    // Export starting from the first page
                    PageIndex = 0,

                    // Fit the SVG to the viewport
                    SVGFitToViewPort = true,

                    // Do not export guide shapes or comments
                    ExportGuideShapes = false,
                    IsExportComments = false
                };

                // Save the diagram as SVG using the configured options
                diagram.Save(outputPath, svgOptions);
            }

            Console.WriteLine($"Diagram successfully exported to SVG: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
