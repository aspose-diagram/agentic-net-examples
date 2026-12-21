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

        // The ID of the shape we want to access
        long shapeId = 123; // Replace with the actual shape ID

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages.");
                    return;
                }

                // Access the first page (index 0)
                Page page = diagram.Pages[0];

                // Retrieve the shape by its ID
                Shape shape = page.Shapes.GetShape(shapeId);

                // Validate that the shape was found
                if (shape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {shapeId} was not found on page 0.");
                    return;
                }

                // Output some basic information about the shape
                Console.WriteLine($"Shape ID: {shape.ID}");
                Console.WriteLine($"Shape Name: {shape.Name}");
                Console.WriteLine($"Master Name: {shape.Master?.Name ?? "None"}");
                Console.WriteLine($"Position (PinX, PinY): ({shape.XForm.PinX.Value}, {shape.XForm.PinY.Value})");
                Console.WriteLine($"Size (Width, Height): ({shape.XForm.Width.Value}, {shape.XForm.Height.Value})");
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}