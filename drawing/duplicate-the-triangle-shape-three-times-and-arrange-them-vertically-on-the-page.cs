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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Assume the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Find the first shape whose name contains "Triangle"
            Shape triangleShape = null;
            foreach (Shape shape in page.Shapes)
            {
                if (!string.IsNullOrEmpty(shape.NameU) && shape.NameU.Contains("Triangle"))
                {
                    triangleShape = shape;
                    break;
                }
            }

            if (triangleShape == null)
            {
                Console.Error.WriteLine("No triangle shape found in the diagram.");
                return;
            }

            // Retrieve master name to reuse for duplicates
            string masterName = triangleShape.Master?.NameU ?? triangleShape.NameU;

            // Original position and size
            double originalPinX = triangleShape.XForm.PinX.Value;
            double originalPinY = triangleShape.XForm.PinY.Value;
            double originalWidth = triangleShape.XForm.Width.Value;
            double originalHeight = triangleShape.XForm.Height.Value;

            // Define vertical spacing (original height + extra gap)
            double verticalSpacing = originalHeight + 0.5; // 0.5 inches gap

            // Duplicate the triangle three times, arranging vertically
            for (int i = 1; i <= 3; i++)
            {
                // Calculate new Y position
                double newPinY = originalPinY + i * verticalSpacing;

                // Add a new shape based on the same master
                long newShapeId = page.AddShape(originalPinX, newPinY, masterName, false);

                // Retrieve the newly added shape to copy size
                Shape newShape = page.Shapes.GetShape(newShapeId);
                newShape.XForm.Width.Value = originalWidth;
                newShape.XForm.Height.Value = originalHeight;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}