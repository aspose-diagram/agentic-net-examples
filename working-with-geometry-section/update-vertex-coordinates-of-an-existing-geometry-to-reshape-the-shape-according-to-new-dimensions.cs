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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Find the first shape that contains at least one geometry
                Shape targetShape = null;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Geoms != null && shape.Geoms.Count > 0)
                        {
                            targetShape = shape;
                            break;
                        }
                    }
                    if (targetShape != null)
                        break;
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No shape with geometry found in the diagram.");
                    return;
                }

                // Define new dimensions for the shape (in inches)
                double newWidth = 4.0;
                double newHeight = 2.0;

                // Update the shape's width and height cells
                targetShape.XForm.Width.Value = newWidth;
                targetShape.XForm.Height.Value = newHeight;

                // Update the vertex coordinates of the first geometry to match the new dimensions
                var geometry = targetShape.Geoms[0];

                // Clear existing vertices
                geometry.CoordinateCol.Clear();

                // Move to the origin (0,0)
                var moveTo = new MoveTo();
                moveTo.X.Value = 0.0;
                moveTo.Y.Value = 0.0;
                geometry.CoordinateCol.Add(moveTo);

                // Line to (newWidth, 0)
                var lineTo1 = new LineTo();
                lineTo1.X.Value = newWidth;
                lineTo1.Y.Value = 0.0;
                geometry.CoordinateCol.Add(lineTo1);

                // Line to (newWidth, newHeight)
                var lineTo2 = new LineTo();
                lineTo2.X.Value = newWidth;
                lineTo2.Y.Value = newHeight;
                geometry.CoordinateCol.Add(lineTo2);

                // Line to (0, newHeight)
                var lineTo3 = new LineTo();
                lineTo3.X.Value = 0.0;
                lineTo3.Y.Value = newHeight;
                geometry.CoordinateCol.Add(lineTo3);

                // Close the shape by returning to the origin
                var lineTo4 = new LineTo();
                lineTo4.X.Value = 0.0;
                lineTo4.Y.Value = 0.0;
                geometry.CoordinateCol.Add(lineTo4);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}