using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Name of the shape to find (case‑insensitive)
        string targetShapeName = "TargetShape";

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Variable to hold the found shape
            Shape foundShape = null;

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Compare shape.Name with the target name, ignoring case
                    if (shape.Name != null && shape.Name.Equals(targetShapeName, StringComparison.OrdinalIgnoreCase))
                    {
                        foundShape = shape;
                        break;
                    }
                }

                if (foundShape != null)
                    break;
            }

            // Output the result
            if (foundShape != null)
            {
                Console.WriteLine($"Shape found: ID = {foundShape.ID}, Name = {foundShape.Name}");
            }
            else
            {
                Console.WriteLine("Shape not found.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}