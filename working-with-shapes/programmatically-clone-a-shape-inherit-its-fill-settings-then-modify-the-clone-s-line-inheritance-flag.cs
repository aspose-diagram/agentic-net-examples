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
            // Load the diagram inside a using block (mandatory pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Find the first non‑deleted shape on the page
                Shape originalShape = null;
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.False)
                    {
                        originalShape = shape;
                        break;
                    }
                }

                if (originalShape == null)
                {
                    Console.Error.WriteLine("No suitable shape found to clone.");
                    return;
                }

                // Create a new shape instance and copy the original shape's data
                Shape clonedShape = new Shape();
                clonedShape.Copy(originalShape);

                // Add the cloned shape to the same page; Add returns the new shape ID
                long clonedShapeId = page.Shapes.Add(clonedShape);
                Shape clone = page.Shapes.GetShape(clonedShapeId);

                // Enable fill inheritance for the cloned shape
                // This makes the fill foreground inherit from the parent style/master
                clone.Fill.FillForegnd.Ufe.F = "INHERITED()";

                // Enable line inheritance for the cloned shape
                // This makes the line color inherit from the parent style/master
                clone.Line.LineColor.Ufe.F = "INHERITED()";

                // Save the modified diagram as VSDX
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}