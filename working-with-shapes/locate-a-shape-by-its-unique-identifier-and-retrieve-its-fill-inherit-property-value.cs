using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Unique shape identifier to locate
        long shapeId = 12345L;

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
                // Locate the shape by its ID across all pages
                Shape targetShape = null;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        if (shape.ID == shapeId)
                        {
                            targetShape = shape;
                            break;
                        }
                    }

                    if (targetShape != null)
                        break;
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {shapeId} not found.");
                    return;
                }

                // Retrieve inherited fill values from the InheritFill property
                // Example: foreground color and fill pattern inherited from parent style/master
                string inheritForegnd = targetShape.InheritFill.FillForegnd.Value;
                int inheritPattern = targetShape.InheritFill.FillPattern.Value;

                // Output the retrieved inherited fill information
                Console.WriteLine($"Inherited Fill for shape ID {shapeId}:");
                Console.WriteLine($"  FillForegnd (color): {inheritForegnd}");
                Console.WriteLine($"  FillPattern (index): {inheritPattern}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}