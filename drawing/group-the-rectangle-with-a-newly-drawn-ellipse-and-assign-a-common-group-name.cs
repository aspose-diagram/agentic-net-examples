using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output Visio file
        string outputPath = "output.vsdx";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the active page where shapes will be added
                Page page = diagram.ActivePage;

                // Draw a rectangle (pinX, pinY, width, height)
                long rectId = page.DrawRectangle(2.0, 2.0, 3.0, 2.0);

                // Draw an ellipse (pinX, pinY, width, height)
                long ellipseId = page.DrawEllipse(6.0, 2.0, 3.0, 2.0);

                // Retrieve the created shapes
                Shape rectShape = page.Shapes.GetShape(rectId);
                Shape ellipseShape = page.Shapes.GetShape(ellipseId);

                // Group the rectangle and ellipse together
                Shape[] shapesToGroup = new Shape[] { rectShape, ellipseShape };
                Shape groupShape = page.Shapes.Group(shapesToGroup);

                // Assign a common name to the group
                groupShape.Name = "MyGroup";

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}