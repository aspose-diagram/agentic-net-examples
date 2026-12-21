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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Offset values for the copied shape
        double offsetX = 2.0;
        double offsetY = 1.0;

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Assume we work with the first page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Find the first hexagon shape on the page
                Shape? hexagon = null;
                foreach (Shape shape in page.Shapes)
                {
                    // Check the master name; typical hexagon master name is "Hexagon"
                    if (shape.Master != null && shape.Master.NameU == "Hexagon")
                    {
                        hexagon = shape;
                        break;
                    }
                }

                if (hexagon == null)
                {
                    Console.Error.WriteLine("No hexagon shape found on the page.");
                    return;
                }

                // Retrieve original position and size
                double originalPinX = hexagon.XForm.PinX.Value;
                double originalPinY = hexagon.XForm.PinY.Value;
                double originalWidth = hexagon.XForm.Width.Value;
                double originalHeight = hexagon.XForm.Height.Value;

                // Calculate new position using the offset
                double newPinX = originalPinX + offsetX;
                double newPinY = originalPinY + offsetY;

                // Add a new shape using the same master name at the new location
                long newShapeId = page.AddShape(newPinX, newPinY, hexagon.Master.NameU);
                Shape newShape = page.Shapes.GetShape(newShapeId);

                // Apply the same size as the original hexagon
                newShape.XForm.Width.Value = originalWidth;
                newShape.XForm.Height.Value = originalHeight;

                // Optionally copy other formatting (fill, line) if needed
                // newShape.InheritFill = hexagon.InheritFill;
                // newShape.InheritLine = hexagon.InheritLine;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}