using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Guard to ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Assume we are interested in the first page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }
            Page page = diagram.Pages[0];

            // Define the ID of the shape whose glued shapes we want to enumerate
            long targetShapeId = 1; // adjust this ID as needed

            // Retrieve the target shape; ensure it exists
            Shape targetShape = page.Shapes.GetShape(targetShapeId);
            if (targetShape == null)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} not found on page '{page.Name}'.");
                return;
            }

            // Get IDs of all 1D connector shapes glued to the target shape
            long[] gluedShapeIds = targetShape.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);

            // Output the IDs of glued shapes
            Console.WriteLine($"Glued shapes to shape ID {targetShapeId}:");
            if (gluedShapeIds != null && gluedShapeIds.Length > 0)
            {
                foreach (long id in gluedShapeIds)
                {
                    Console.WriteLine($"- Shape ID: {id}");
                }
            }
            else
            {
                Console.WriteLine("No glued shapes found.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}