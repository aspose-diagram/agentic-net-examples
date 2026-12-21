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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // ID of the shape whose Height protection should be unlocked
        long targetShapeId = 1;

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Flag to indicate whether the shape was found
            bool shapeFound = false;

            // Iterate through all pages to locate the shape by its ID
            foreach (Page page in diagram.Pages)
            {
                // Attempt to retrieve the shape directly from the page's collection
                Shape shape = page.Shapes.GetShape(targetShapeId);
                if (shape != null)
                {
                    // Ensure the shape is not logically deleted
                    if (shape.Del == BOOL.True)
                    {
                        // Skip deleted shapes
                        continue;
                    }

                    // Unlock the Height attribute by setting the protection flag to FALSE
                    shape.Protection.LockHeight.Value = BOOL.False;

                    shapeFound = true;
                    break; // Shape found and processed; exit the loop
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
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}