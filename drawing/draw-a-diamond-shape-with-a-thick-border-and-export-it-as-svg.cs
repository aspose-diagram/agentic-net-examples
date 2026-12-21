using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output SVG file path
        string outputPath = "output.svg";

        try
        {
            // Create a new empty diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Get the first page of the diagram
                Page page = diagram.Pages[0];

                // Define points for a diamond shape (closed polyline) using a flat double array
                // The points form a diamond: (2,0) -> (4,2) -> (2,4) -> (0,2) -> (2,0)
                double[] diamondPoints = new double[]
                {
                    2, 0,
                    4, 2,
                    2, 4,
                    0, 2,
                    2, 0 // close the shape
                };

                // Draw the diamond polyline on the page; returns the shape ID
                long shapeId = page.DrawPolyline(diamondPoints);

                // Retrieve the shape object using the returned ID
                Shape diamondShape = page.Shapes.GetShape(shapeId);

                // Set a thick border (line weight) for the diamond (value in inches)
                diamondShape.Line.LineWeight.Value = 2.0;

                // Prepare SVG save options (export hidden pages disabled)
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                svgOptions.ExportHiddenPage = false;

                // Save the diagram as SVG using the save options
                diagram.Save(outputPath, svgOptions);

                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}