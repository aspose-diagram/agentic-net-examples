using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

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

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Apply the standard geometry template to the shape
                    AddStandardGeometry(shape);
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    /// <summary>
    /// Replaces the shape's geometry with a standard rectangle geometry.
    /// </summary>
    /// <param name="shape">The shape to modify.</param>
    private static void AddStandardGeometry(Shape shape)
    {
        try
        {
            // Clear existing geometries if possible
            shape.Geoms.Clear();

            // Create a new geometry object
            Geom geom = new Geom();

            // Define rectangle corners based on shape size
            double width = shape.XForm.Width.Value;
            double height = shape.XForm.Height.Value;

            // Move to the origin (0,0)
            MoveTo move = new MoveTo();
            move.X.Value = 0;
            move.Y.Value = 0;
            geom.CoordinateCol.Add(move);

            // Line to top-right corner (width,0)
            LineTo line1 = new LineTo();
            line1.X.Value = width;
            line1.Y.Value = 0;
            geom.CoordinateCol.Add(line1);

            // Line to bottom-right corner (width,height)
            LineTo line2 = new LineTo();
            line2.X.Value = width;
            line2.Y.Value = height;
            geom.CoordinateCol.Add(line2);

            // Line to bottom-left corner (0,height)
            LineTo line3 = new LineTo();
            line3.X.Value = 0;
            line3.Y.Value = height;
            geom.CoordinateCol.Add(line3);

            // Close the rectangle by returning to the origin
            LineTo line4 = new LineTo();
            line4.X.Value = 0;
            line4.Y.Value = 0;
            geom.CoordinateCol.Add(line4);

            // Add the geometry to the shape
            shape.Geoms.Add(geom);
        }
        catch (Exception ex)
        {
            // Log geometry modification errors but continue processing other shapes
            Console.Error.WriteLine($"Failed to apply geometry to shape ID {shape.ID}: {ex.Message}");
        }
    }
}