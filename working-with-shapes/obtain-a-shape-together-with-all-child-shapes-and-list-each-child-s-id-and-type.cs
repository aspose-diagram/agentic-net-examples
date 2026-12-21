using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Name of the shape whose children we want to list
                string targetShapeName = "ParentShape";

                // Attempt to retrieve the shape, searching within groups as well
                Shape parentShape = null;
                foreach (Page page in diagram.Pages)
                {
                    // GetShapeIncludingChild searches the page's shape collection including nested group shapes
                    parentShape = page.Shapes.GetShapeIncludingChild(targetShapeName);
                    if (parentShape != null)
                        break;
                }

                if (parentShape == null)
                {
                    Console.WriteLine($"Shape named '{targetShapeName}' was not found.");
                    return;
                }

                // List each child shape's ID and type
                // For group shapes, child shapes are accessible via the Shapes collection of the parent shape
                foreach (Shape child in parentShape.Shapes)
                {
                    // Skip logically deleted shapes
                    if (child.Del == BOOL.True)
                        continue;

                    // Output child information
                    Console.WriteLine($"Child ID: {child.ID}, Type: {child.Type}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}