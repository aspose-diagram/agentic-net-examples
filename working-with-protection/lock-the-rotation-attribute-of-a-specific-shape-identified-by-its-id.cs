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

        // ID of the shape whose rotation attribute should be locked
        long targetShapeId = 1; // adjust this ID as needed

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Locate the shape with the specified ID across all pages
            Shape targetShape = null;
            foreach (Page page in diagram.Pages)
            {
                // GetShape returns null if the ID is not present on this page
                targetShape = page.Shapes.GetShape(targetShapeId);
                if (targetShape != null)
                {
                    break;
                }
            }

            // Verify that the shape was found
            if (targetShape == null)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} was not found in the diagram.");
                return;
            }

            // Ensure the shape is not logically deleted
            if (targetShape.Del == BOOL.True)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} is deleted and cannot be modified.");
                return;
            }

            // Lock the rotation attribute of the shape
            targetShape.Protection.LockRotate.Value = BOOL.True;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}