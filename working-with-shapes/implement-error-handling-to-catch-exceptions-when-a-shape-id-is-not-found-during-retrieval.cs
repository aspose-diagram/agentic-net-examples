using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the shape ID we want to retrieve.
        long shapeId = 123; // Example ID; replace with a valid ID as needed.

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page.
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page.
            Page page = diagram.Pages[0];

            // Attempt to retrieve the shape by its ID.
            Shape shape = null;
            try
            {
                shape = page.Shapes.GetShape(shapeId);
                if (shape == null)
                {
                    Console.Error.WriteLine($"Shape with ID {shapeId} was not found on page \"{page.NameU}\".");
                }
                else
                {
                    // Shape was found – perform any desired operations here.
                    Console.WriteLine($"Shape with ID {shapeId} retrieved successfully. NameU: {shape.NameU}");
                }
            }
            catch (Exception ex)
            {
                // Catch exceptions that may be thrown during shape retrieval.
                Console.Error.WriteLine($"Exception while retrieving shape ID {shapeId}: {ex.Message}");
            }

            // Save the diagram (unchanged or after modifications).
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Catch any other Aspose.Diagram related exceptions.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}