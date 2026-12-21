using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output SVG file path
        string outputPath = "output.svg";
        // Page name and shape ID to export
        string pageName = "Page-1";
        long shapeId = 1;

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Retrieve the specified page
            Page page = diagram.Pages.GetPage(pageName);
            if (page == null)
            {
                Console.Error.WriteLine($"Page not found: {pageName}");
                return;
            }

            // Retrieve the specified shape
            Shape shape = page.Shapes.GetShape(shapeId);
            if (shape == null)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} not found on page {pageName}");
                return;
            }

            // Skip logically deleted shapes
            if (shape.Del == BOOL.True)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} is marked as deleted.");
                return;
            }

            // Set line dash pattern to preserve it in SVG
            shape.Line.LinePattern.Value = LinePatternValue.Dash;

            // Prepare SVG save options (default settings)
            SVGSaveOptions svgOptions = new SVGSaveOptions();

            // Export the shape to SVG
            shape.ToSvg(outputPath, svgOptions);

            Console.WriteLine($"Shape exported to SVG successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}