using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PNG file path
        string outputPath = "output.png";
        // ID of the shape to extract
        long shapeId = 1;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Locate the shape with the specified ID across all pages
        Shape targetShape = null;
        foreach (Page page in diagram.Pages)
        {
            try
            {
                // Attempt to get the shape by ID from the current page
                Shape shape = page.Shapes.GetShape(shapeId);
                if (shape != null)
                {
                    targetShape = shape;
                    break;
                }
            }
            catch
            {
                // GetShape throws if the ID is not present on this page; ignore and continue
            }
        }

        if (targetShape == null)
        {
            Console.Error.WriteLine($"Shape with ID {shapeId} was not found in the diagram.");
            return;
        }

        try
        {
            // Configure image save options for PNG with 300 DPI resolution
            ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
            saveOptions.Resolution = 300f; // DPI

            // Export the shape to a PNG file
            targetShape.ToImage(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to export shape to PNG: {ex.Message}");
            return;
        }

        Console.WriteLine($"Shape {shapeId} successfully exported to {outputPath}");
    }
}