using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // ID of the shape to remove (example value)
        long targetShapeId = 12345;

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
                bool shapeFound = false;

                // Iterate through all pages to locate the shape by its ID
                foreach (Page page in diagram.Pages)
                {
                    // Attempt to retrieve the shape; GetShape returns null if not found
                    Shape shape = page.Shapes.GetShape(targetShapeId);
                    if (shape != null)
                    {
                        // Mark the shape as deleted
                        shape.Del = BOOL.True;
                        shapeFound = true;
                        break; // Shape IDs are unique, stop after finding
                    }
                }

                if (!shapeFound)
                {
                    Console.Error.WriteLine($"Shape with ID {targetShapeId} was not found in the diagram.");
                    return;
                }

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Shape with ID {targetShapeId} removed and diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}