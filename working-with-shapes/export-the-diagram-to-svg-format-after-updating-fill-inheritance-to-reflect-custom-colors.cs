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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages and shapes to ensure custom fill colors are not inherited
                foreach (Page page in diagram.Pages)
                {
                    // Iterate over each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // If the shape has a fill foreground color defined, assign it explicitly
                        // This disables inheritance and preserves the custom color
                        if (!string.IsNullOrEmpty(shape.Fill?.FillForegnd?.Value))
                        {
                            shape.Fill.FillForegnd.Value = shape.Fill.FillForegnd.Value;
                        }

                        // Similarly, handle fill background color if needed
                        if (!string.IsNullOrEmpty(shape.Fill?.FillBkgnd?.Value))
                        {
                            shape.Fill.FillBkgnd.Value = shape.Fill.FillBkgnd.Value;
                        }
                    }
                }

                // Configure SVG save options
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                svgOptions.ExportHiddenPage = false;          // Do not export hidden pages
                svgOptions.ExportGuideShapes = false;        // Do not export guide shapes
                svgOptions.SVGFitToViewPort = true;          // Fit SVG to viewport
                svgOptions.ExportElementAsRectTag = true;    // Export elements as <rect> where appropriate

                // Save the diagram as SVG using the configured options
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}