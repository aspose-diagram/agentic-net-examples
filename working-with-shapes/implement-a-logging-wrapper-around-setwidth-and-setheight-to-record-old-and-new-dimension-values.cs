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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Assume we work with the first page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Diagram contains no pages.");
                    return;
                }

                Page page = diagram.Pages[0];

                // Shape ID to modify (example uses ID 1)
                long shapeId = 1;

                // Retrieve the shape; ensure it exists
                Shape shape = page.Shapes.GetShape(shapeId);
                if (shape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {shapeId} not found.");
                    return;
                }

                // New dimensions
                double newWidth = 2.0;   // inches
                double newHeight = 1.0;  // inches

                // Apply width and height with logging
                SetWidthWithLog(shape, newWidth);
                SetHeightWithLog(shape, newHeight);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Wrapper to set width with logging of old and new values
    static void SetWidthWithLog(Shape shape, double newWidth)
    {
        // Log old width
        double oldWidth = shape.XForm.Width.Value;
        Console.WriteLine($"Setting Width: Old={oldWidth}, New={newWidth}");

        // Set new width
        shape.SetWidth(newWidth);

        // Log new width after setting
        double updatedWidth = shape.XForm.Width.Value;
        Console.WriteLine($"Width after set: {updatedWidth}");
    }

    // Wrapper to set height with logging of old and new values
    static void SetHeightWithLog(Shape shape, double newHeight)
    {
        // Log old height
        double oldHeight = shape.XForm.Height.Value;
        Console.WriteLine($"Setting Height: Old={oldHeight}, New={newHeight}");

        // Set new height
        shape.SetHeight(newHeight);

        // Log new height after setting
        double updatedHeight = shape.XForm.Height.Value;
        Console.WriteLine($"Height after set: {updatedHeight}");
    }
}