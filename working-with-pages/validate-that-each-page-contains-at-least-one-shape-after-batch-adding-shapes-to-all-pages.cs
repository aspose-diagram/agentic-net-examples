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

            // Batch add a rectangle shape to each page
            foreach (Page page in diagram.Pages)
            {
                // Add a rectangle at position (1,1). Use false for isCalculate.
                long shapeId = page.AddShape(1.0, 1.0, "Rectangle", false);
                // Retrieve the shape if further modifications are needed (not required here)
                Shape shape = page.Shapes.GetShape(shapeId);
                // Example: ensure the shape is not marked as deleted
                if (shape.Del == BOOL.True)
                {
                    shape.Del = BOOL.False;
                }
            }

            // Validate that each page contains at least one non-deleted shape
            foreach (Page page in diagram.Pages)
            {
                bool hasShape = false;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.False)
                    {
                        hasShape = true;
                        break;
                    }
                }

                if (!hasShape)
                {
                    Console.Error.WriteLine($"Validation failed: Page '{page.Name}' contains no shapes.");
                    // Optionally, throw to stop further processing
                    throw new Exception($"Page '{page.Name}' has no shapes after batch addition.");
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine("Diagram processed and saved successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}