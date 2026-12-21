using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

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

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.WriteLine("The diagram contains no pages.");
                return;
            }

            // Access the first page
            Page page = diagram.Pages[0];

            // Ensure the page has at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.WriteLine("The page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the page
            long firstShapeId = 0;
            foreach (Shape s in page.Shapes)
            {
                firstShapeId = s.ID;
                break;
            }
            Shape shape = page.Shapes.GetShape(firstShapeId);

            // Retrieve IDs of shapes connected to the selected shape
            long[] connectedIds = shape.ConnectedShapes(ConnectedShapesFlags.ConnectedShapesAllNodes, null);

            // Output the results
            Console.WriteLine($"Shape ID {shape.ID} (NameU: {shape.NameU}) is connected to {connectedIds.Length} shape(s):");
            foreach (long id in connectedIds)
            {
                // Retrieve each connected shape to display additional info
                Shape connectedShape = page.Shapes.GetShape(id);
                Console.WriteLine($" - Connected Shape ID: {connectedShape.ID}, NameU: {connectedShape.NameU}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}