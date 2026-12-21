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

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page (index 0)
            Page page = diagram.Pages[0];

            // Shape ID to locate (example ID)
            long shapeId = 1;

            // Retrieve the shape using GetShape with the shape ID
            Shape shape = page.Shapes.GetShape(shapeId);

            // Check if the shape was found
            if (shape == null)
            {
                Console.WriteLine($"Shape with ID {shapeId} was not found on the page.");
            }
            else
            {
                // Output basic information about the found shape
                Console.WriteLine($"Shape found. ID: {shape.ID}, NameU: {shape.NameU}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}