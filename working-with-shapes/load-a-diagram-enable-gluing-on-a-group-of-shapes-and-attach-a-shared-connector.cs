using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Get the first page of the diagram
            Page page = diagram.Pages[0];

            // Find the first group shape on the page
            Shape? groupShape = null;
            foreach (Shape shape in page.Shapes)
            {
                if (shape.Type == TypeValue.Group)
                {
                    groupShape = shape;
                    break;
                }
            }

            if (groupShape == null)
            {
                Console.Error.WriteLine("No group shape found on the page.");
                return;
            }

            // Add a dynamic connector shape to the page
            // Parameters: pinX, pinY, width, height, master name, isCalculate
            long connectorId = page.AddShape(1.0, 1.0, 0.5, 0.5, "Dynamic connector", false);
            Shape connector = page.Shapes.GetShape(connectorId);

            // Ensure the connector is treated as a shape (optional, usually default)
            connector.Type = TypeValue.Shape;

            // Glue the connector to the center of the group shape
            page.GlueShapes(connectorId, ConnectionPointPlace.Center, groupShape.ID);

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}