using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";

        // Guard to ensure the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Name of the shape whose ID we want to retrieve.
        string targetShapeName = "MyShape";

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                long foundShapeId = -1;

                // Iterate through all pages.
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Aspose.Diagram.Page page = diagram.Pages[pageIndex];

                    // Iterate through all shapes on the current page.
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Compare the shape's universal name with the target name.
                        if (shape.NameU != null && shape.NameU.Equals(targetShapeName, StringComparison.OrdinalIgnoreCase))
                        {
                            foundShapeId = shape.ID;
                            break;
                        }
                    }

                    if (foundShapeId != -1)
                    {
                        break;
                    }
                }

                // Output the result.
                if (foundShapeId != -1)
                {
                    Console.WriteLine($"Shape \"{targetShapeName}\" found with ID: {foundShapeId}");
                }
                else
                {
                    Console.WriteLine($"Shape \"{targetShapeName}\" not found in the diagram.");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}