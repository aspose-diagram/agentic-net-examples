using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the created diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Get the first (default) page
                Page page = diagram.Pages[0];

                // Define triangle vertices and close the shape by repeating the first point
                double[] points = new double[] { 1, 1, 5, 1, 3, 4, 1, 1 };

                // Draw the triangle polyline; returns the shape ID
                long shapeId = page.DrawPolyline(points);

                // Retrieve the shape for optional further modifications
                Shape triangle = page.Shapes.GetShape(shapeId);
                // Example: set line weight (optional)
                triangle.Line.LineWeight.Value = 0.03;

                // Save the diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}