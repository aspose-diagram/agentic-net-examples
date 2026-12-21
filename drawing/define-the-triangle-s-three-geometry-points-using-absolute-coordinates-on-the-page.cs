using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output Visio file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            using (Diagram diagram = new Diagram())
            {
                // Get the first page of the diagram.
                Page page = diagram.Pages[0];

                // Define absolute coordinates for the triangle vertices (in inches).
                double x1 = 1.0, y1 = 1.0; // Vertex 1
                double x2 = 5.0, y2 = 1.0; // Vertex 2
                double x3 = 3.0, y3 = 4.0; // Vertex 3

                // Draw the triangle using a polyline. Close the shape by repeating the first point.
                long triangleShapeId = page.DrawPolyline(new double[]
                {
                    x1, y1,
                    x2, y2,
                    x3, y3,
                    x1, y1 // Closing point
                });

                // (Optional) Retrieve the shape object if further modifications are needed.
                Shape triangleShape = page.Shapes.GetShape(triangleShapeId);
                // Example: set line weight (optional demonstration).
                triangleShape.Line.LineWeight.Value = 0.02; // 0.02 inches

                // Save the diagram to the specified file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}