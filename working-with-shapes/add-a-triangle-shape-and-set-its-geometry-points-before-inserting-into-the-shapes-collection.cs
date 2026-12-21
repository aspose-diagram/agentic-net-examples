using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram inside a using block as required.
            using (Diagram diagram = new Diagram())
            {
                // Get the active page where the triangle will be added.
                Page page = diagram.ActivePage;

                // Add a placeholder rectangle shape to obtain a shape ID.
                // The geometry will be replaced to form a triangle.
                long shapeId = page.AddShape(2.0, 2.0, "Rectangle", false);

                // Retrieve the shape instance using the returned ID.
                Shape triangleShape = page.Shapes.GetShape(shapeId);

                // Remove any existing geometry sections.
                triangleShape.Geoms.Clear();

                // Create a new geometry (Geom) for the triangle.
                Geom geom = new Geom();
                triangleShape.Geoms.Add(geom);

                // Define the triangle vertices using MoveTo and LineTo commands.

                // Move to the first vertex (0,0).
                MoveTo moveTo = new MoveTo();
                moveTo.X.Value = 0.0;
                moveTo.Y.Value = 0.0;
                geom.CoordinateCol.Add(moveTo);

                // Line to the second vertex (2,0).
                LineTo lineTo1 = new LineTo();
                lineTo1.X.Value = 2.0;
                lineTo1.Y.Value = 0.0;
                geom.CoordinateCol.Add(lineTo1);

                // Line to the third vertex (1,2).
                LineTo lineTo2 = new LineTo();
                lineTo2.X.Value = 1.0;
                lineTo2.Y.Value = 2.0;
                geom.CoordinateCol.Add(lineTo2);

                // Close the triangle by returning to the first vertex (0,0).
                LineTo lineTo3 = new LineTo();
                lineTo3.X.Value = 0.0;
                lineTo3.Y.Value = 0.0;
                geom.CoordinateCol.Add(lineTo3);

                // Save the diagram with the new triangle shape.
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