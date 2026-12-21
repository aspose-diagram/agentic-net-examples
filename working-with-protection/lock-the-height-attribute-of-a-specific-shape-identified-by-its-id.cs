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

        // ID of the shape whose height should be locked
        long targetShapeId = 12345;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            bool shapeFound = false;

            // Iterate through pages to locate the shape by its ID
            foreach (Page page in diagram.Pages)
            {
                // Retrieve the shape; GetShape returns null if not found
                Shape shape = page.Shapes.GetShape(targetShapeId);
                if (shape != null)
                {
                    // Lock the height attribute of the shape
                    shape.Protection.LockHeight.Value = BOOL.True;
                    shapeFound = true;
                    break;
                }
            }

            if (!shapeFound)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} was not found in the diagram.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}