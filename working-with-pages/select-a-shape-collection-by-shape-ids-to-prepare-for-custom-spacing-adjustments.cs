using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the shape IDs to select
            long[] shapeIds = new long[] { 15, 16, 20 };

            // Get the first page (adjust if a specific page is required)
            Page page = diagram.Pages[0];

            // Collect the selected shapes, ignoring deleted ones
            List<Shape> selectedShapes = new List<Shape>();
            foreach (long id in shapeIds)
            {
                Shape shape = page.Shapes.GetShape(id);
                if (shape != null && shape.Del == BOOL.False)
                {
                    selectedShapes.Add(shape);
                }
            }

            // Apply custom line spacing adjustments to each selected shape
            foreach (Shape shape in selectedShapes)
            {
                // Iterate over all paragraphs in the shape
                for (int i = 0; i < shape.Paras.Count; i++)
                {
                    // Set line spacing to 1.5 lines (example value)
                    shape.Paras[i].SpLine.Value = 1.5;
                }
            }

            // Optional: perform auto-spacing on the whole page after adjustments
            AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
            autoSpaceOptions.DistanceInHorizontal = 0.5; // inches
            autoSpaceOptions.DistanceInVertical = 0.5;   // inches
            page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}