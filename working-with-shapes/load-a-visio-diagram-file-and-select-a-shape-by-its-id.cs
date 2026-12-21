using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Guard to ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // ID of the shape to select (example value)
        long shapeId = 1;

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Retrieve the first page (you can change the index as needed)
            Page page = diagram.Pages[0];

            // Attempt to get the shape by its structural ID
            Shape shape = page.Shapes.GetShape(shapeId);

            if (shape == null)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} was not found on page 0.");
                return;
            }

            // Output some basic information about the selected shape
            Console.WriteLine($"Shape ID: {shape.ID}");
            Console.WriteLine($"Shape NameU: {shape.NameU}");
            Console.WriteLine($"Shape Type: {shape.Type}");
        }
        catch (Exception ex)
        {
            // Write any Aspose or runtime errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}