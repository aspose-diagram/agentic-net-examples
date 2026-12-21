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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // ID of the shape whose width should be locked
        long targetShapeId = 5; // replace with the actual shape ID

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Flag to indicate whether the shape was found
            bool shapeFound = false;

            // Iterate through all pages to locate the shape by its ID
            foreach (Page page in diagram.Pages)
            {
                // Attempt to retrieve the shape; GetShape returns null if not found
                Shape shape = page.Shapes.GetShape(targetShapeId);
                if (shape != null)
                {
                    // Lock the width attribute of the shape
                    shape.Protection.LockWidth.Value = BOOL.True;

                    shapeFound = true;
                    break; // Shape found and modified; exit the loop
                }
            }

            if (!shapeFound)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} was not found in the diagram.");
                return;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any Aspose or I/O errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}