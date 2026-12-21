using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Work with the first page of the diagram
                Page page = diagram.Pages[0];

                // Collect all shapes whose master name is "Diamond"
                List<Shape> diamondShapes = new List<Shape>();
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Master != null && shape.Master.Name == "Diamond")
                    {
                        diamondShapes.Add(shape);
                    }
                }

                // Ensure there are at least two diamonds to create a group
                if (diamondShapes.Count < 2)
                {
                    Console.Error.WriteLine("Not enough diamond shapes to form a group.");
                    return;
                }

                // Group the diamond shapes; the method returns the new group shape
                Shape groupShape = page.Shapes.Group(diamondShapes.ToArray());

                // Export the group shape as a single SVG document
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                groupShape.ToSvg(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}