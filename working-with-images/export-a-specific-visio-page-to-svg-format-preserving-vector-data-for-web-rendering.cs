using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        // Output SVG file
        string outputPath = "output.svg";
        // Zero‑based index of the page to export
        int pageIndex = 0;

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure SVG export options for a single page
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                svgOptions.SaveFormat = SaveFileFormat.Svg;          // Target format
                svgOptions.PageIndex = pageIndex;                    // Export this page only
                svgOptions.ExportHiddenPage = false;                 // Do not export hidden pages
                svgOptions.ExportGuideShapes = false;                // Exclude guide shapes
                svgOptions.SVGFitToViewPort = true;                 // Preserve viewbox
                svgOptions.ExportElementAsRectTag = true;           // Export elements as <rect> where appropriate

                // Save the selected page as SVG
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error during SVG export: {ex.Message}");
        }
    }
}