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

            // Get the first page (assumes at least one page exists)
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }
            Page page = diagram.Pages[0];

            // Find the first diamond shape on the page
            Shape? originalShape = null;
            foreach (Shape shape in page.Shapes)
            {
                // Ensure the shape is not deleted and has a master
                if (shape.Del == BOOL.True)
                    continue;

                if (shape.Master != null && shape.Master.Name == "Diamond")
                {
                    originalShape = shape;
                    break;
                }
            }

            if (originalShape == null)
            {
                Console.Error.WriteLine("No diamond shape found in the diagram.");
                return;
            }

            // Retrieve original shape properties
            double originalPinX = originalShape.XForm.PinX.Value;
            double originalPinY = originalShape.XForm.PinY.Value;
            double originalWidth = originalShape.XForm.Width.Value;
            double originalHeight = originalShape.XForm.Height.Value;
            string masterName = originalShape.Master.Name;

            // Calculate new position (offset 0.5 inches to the right)
            double newPinX = originalPinX + 0.5;
            double newPinY = originalPinY; // same vertical position

            // Add a new shape with the same master at the new location
            long newShapeId = page.AddShape(newPinX, newPinY, masterName, false);
            Shape newShape = page.Shapes.GetShape(newShapeId);

            // Set size to match the original shape
            newShape.XForm.Width.Value = originalWidth;
            newShape.XForm.Height.Value = originalHeight;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}