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
            // Load the source Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least two pages
            if (diagram.Pages.Count < 2)
            {
                // Add a new blank page if needed
                diagram.Pages.Add(new Page());
            }

            // Get references to the first and second pages
            Page firstPage = diagram.Pages[0];
            Page secondPage = diagram.Pages[1];

            // Locate a triangle shape on the first page (by master name containing "Triangle")
            Shape? triangleShape = null;
            foreach (Shape shape in firstPage.Shapes)
            {
                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Check if the shape's master name indicates a triangle
                if (shape.Master != null && shape.Master.NameU != null &&
                    shape.Master.NameU.IndexOf("Triangle", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    triangleShape = shape;
                    break;
                }
            }

            if (triangleShape == null)
            {
                Console.Error.WriteLine("No triangle shape found on the first page.");
                return;
            }

            // Retrieve master name and original position
            string masterName = triangleShape.Master.NameU;
            double originalPinX = triangleShape.XForm.PinX.Value;
            double originalPinY = triangleShape.XForm.PinY.Value;

            // Define offset coordinates for the cloned shape
            double offsetX = 2.0; // horizontal offset in inches
            double offsetY = 2.0; // vertical offset in inches

            // Add a cloned triangle shape to the second page at the offset position
            long newShapeId = secondPage.AddShape(originalPinX + offsetX, originalPinY + offsetY, masterName, false);
            // Optionally retrieve the newly added shape (not required for this task)
            // Shape clonedShape = secondPage.Shapes.GetShape(newShapeId);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}