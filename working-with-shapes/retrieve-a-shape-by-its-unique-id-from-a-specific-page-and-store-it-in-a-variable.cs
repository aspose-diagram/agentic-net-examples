using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the page index and shape ID to retrieve.
        int pageIndex = 0;          // Zero‑based index of the page.
        long shapeId = 1;           // Unique ID of the shape on the page.

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Retrieve the specified page.
            Page page = diagram.Pages[pageIndex];

            // Retrieve the shape by its unique ID from the page.
            Shape shape = page.Shapes.GetShape(shapeId);

            // Store the shape in a variable (already stored in 'shape').
            // Example usage: output some basic information.
            Console.WriteLine($"Shape retrieved: ID={shape.ID}, NameU={shape.NameU}, Master={shape.Master?.NameU}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}