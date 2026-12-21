using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the active page where the shape will be added
                Page page = diagram.ActivePage;

                // Define the position for the new rectangle shape (in inches)
                double pinX = 2.0;
                double pinY = 2.0;

                // Add a rectangle shape to the page; the overload returns the shape ID (long)
                long shapeId = page.AddShape(pinX, pinY, "Rectangle", false);

                // Retrieve the newly added shape using its ID
                Shape shape = page.Shapes.GetShape(shapeId);

                // Output basic shape placement information
                Console.WriteLine($"Added shape ID: {shapeId}");
                Console.WriteLine($"PinX: {shape.XForm.PinX.Value}, PinY: {shape.XForm.PinY.Value}");
                Console.WriteLine($"Width: {shape.XForm.Width.Value}, Height: {shape.XForm.Height.Value}");

                // Retrieve and display geometry data for the shape
                // Each shape can have one or more geometry sections (Geom objects)
                foreach (Geom geom in shape.Geoms)
                {
                    // Geometry index is not exposed via a property; omitted.

                    // Process MoveTo commands (starting points)
                    foreach (MoveTo move in geom.CoordinateCol.MoveToCol)
                    {
                        Console.WriteLine($"  MoveTo - X: {move.X.Value}, Y: {move.Y.Value}");
                    }

                    // Process LineTo commands (straight line segments)
                    foreach (LineTo line in geom.CoordinateCol.LineToCol)
                    {
                        Console.WriteLine($"  LineTo - X: {line.X.Value}, Y: {line.Y.Value}");
                    }

                    // Process ArcTo commands (if present)
                    foreach (ArcTo arc in geom.CoordinateCol.ArcToCol)
                    {
                        // B property is not available; only X, Y, and A are displayed
                        Console.WriteLine($"  ArcTo - X: {arc.X.Value}, Y: {arc.Y.Value}, A: {arc.A.Value}");
                    }

                    // Process EllipticalArcTo commands (if present)
                    foreach (EllipticalArcTo eArc in geom.CoordinateCol.EllipticalArcToCol)
                    {
                        Console.WriteLine($"  EllipticalArcTo - X: {eArc.X.Value}, Y: {eArc.Y.Value}, A: {eArc.A.Value}, B: {eArc.B.Value}");
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
