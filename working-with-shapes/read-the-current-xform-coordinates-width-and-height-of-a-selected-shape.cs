using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the ID of the shape to inspect
            long targetShapeId = 1; // adjust as needed

            // Locate the shape on the first page
            Shape targetShape = null;
            if (diagram.Pages.Count > 0)
            {
                foreach (Shape shape in diagram.Pages[0].Shapes)
                {
                    if (shape.ID == targetShapeId)
                    {
                        targetShape = shape;
                        break;
                    }
                }
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} not found.");
                return;
            }

            // Read XForm coordinates, width, and height
            double pinX = targetShape.XForm.PinX.Value;
            double pinY = targetShape.XForm.PinY.Value;
            double width = targetShape.XForm.Width.Value;
            double height = targetShape.XForm.Height.Value;

            // Output the retrieved values
            Console.WriteLine($"Shape ID: {targetShapeId}");
            Console.WriteLine($"PinX: {pinX}");
            Console.WriteLine($"PinY: {pinY}");
            Console.WriteLine($"Width: {width}");
            Console.WriteLine($"Height: {height}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}