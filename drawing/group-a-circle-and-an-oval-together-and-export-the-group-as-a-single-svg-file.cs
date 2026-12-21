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
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output SVG file for the grouped shapes
        string outputPath = "output.svg";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Draw a circle (equal width and height) – returns shape ID
                long circleId = page.DrawEllipse(1.0, 1.0, 2.0, 2.0);
                // Retrieve the Shape object for the circle
                Shape circle = page.Shapes.GetShape(circleId);

                // Draw an oval (different width and height) – returns shape ID
                long ovalId = page.DrawEllipse(4.0, 1.0, 6.0, 3.0);
                // Retrieve the Shape object for the oval
                Shape oval = page.Shapes.GetShape(ovalId);

                // Group the two shapes together
                Shape group = page.Shapes.Group(new Shape[] { circle, oval });

                // Export the group as a single SVG file
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                group.ToSvg(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}