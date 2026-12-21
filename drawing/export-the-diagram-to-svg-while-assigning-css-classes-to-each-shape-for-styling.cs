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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Assign a CSS‑like class name to each shape by setting its Name property.
            // The Name will appear as an identifier in the exported SVG and can be used for styling.
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Example class name: "shape_123" where 123 is the shape ID
                    shape.Name = $"shape_{shape.ID}";
                }
            }

            // Configure SVG export options
            SVGSaveOptions svgOptions = new SVGSaveOptions();
            svgOptions.ExportHiddenPage = false;          // Do not export hidden pages
            svgOptions.ExportGuideShapes = false;        // Do not export guide shapes
            svgOptions.IsExportComments = false;         // Do not export comments
            svgOptions.SVGFitToViewPort = true;          // Fit SVG to viewport

            // Export the entire diagram to a single SVG file
            diagram.Save(outputPath, svgOptions);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}