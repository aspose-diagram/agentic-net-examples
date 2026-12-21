using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the triangle shape.
        string inputPath = "input.vsdx";
        // Output SVG file for the extracted triangle.
        string outputPath = "triangle.svg";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Flag to indicate whether the triangle was found.
            bool triangleFound = false;

            // Iterate through all pages and shapes to locate a triangle shape.
            for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
            {
                Page page = diagram.Pages[pageIndex];

                for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
                {
                    Shape shape = page.Shapes[shapeIndex];

                    // Check if the shape is based on a master whose name contains "Triangle".
                    if (shape.Master != null && !string.IsNullOrEmpty(shape.Master.Name) &&
                        shape.Master.Name.IndexOf("Triangle", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        // Export the found triangle shape to SVG.
                        SVGSaveOptions svgOptions = new SVGSaveOptions();
                        shape.ToSvg(outputPath, svgOptions);
                        triangleFound = true;
                        break;
                    }
                }

                if (triangleFound)
                    break;
            }

            if (!triangleFound)
            {
                Console.Error.WriteLine("No triangle shape was found in the diagram.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}