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

        // ID of the shape to verify
        long shapeId = 1;

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the active page
                Page page = diagram.ActivePage;

                // Retrieve the shape by its ID
                Shape shape = page.Shapes.GetShape(shapeId);
                if (shape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {shapeId} not found.");
                    return;
                }

                // Check whether the shape belongs to any group
                bool inGroup = shape.IsInGroup();

                if (!inGroup)
                {
                    // Shape is not in a group; create a new group containing this shape
                    Shape[] shapesToGroup = new Shape[] { shape };
                    Shape groupShape = page.Shapes.Group(shapesToGroup);
                    Console.WriteLine($"Shape {shapeId} was not in a group and has been added to a new group.");
                }
                else
                {
                    Console.WriteLine($"Shape {shapeId} is already part of a group.");
                }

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