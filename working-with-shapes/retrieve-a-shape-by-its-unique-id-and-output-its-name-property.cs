using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Unique shape ID to retrieve. Adjust this value to the desired shape ID.
        long shapeId = 1;

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through pages to find the shape with the specified ID.
            Shape? targetShape = null;
            foreach (Page page in diagram.Pages)
            {
                try
                {
                    // Attempt to get the shape by ID on the current page.
                    Shape shape = page.Shapes.GetShape(shapeId);
                    targetShape = shape;
                    break; // Shape found; exit the loop.
                }
                catch (Exception)
                {
                    // Shape not found on this page; continue searching.
                }
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} was not found in the diagram.");
                return;
            }

            // Output the Name property of the found shape.
            Console.WriteLine($"Shape ID: {shapeId}, Name: {targetShape.Name}");
        }
        catch (Exception ex)
        {
            // Write any Aspose or I/O errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}