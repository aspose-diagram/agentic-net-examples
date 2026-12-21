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
            // Load the diagram from the specified file
            Diagram diagram = new Diagram(inputPath);

            // Unique identifier of the shape to retrieve (example value)
            long shapeId = 1;

            // Access the first page of the diagram
            Page page = diagram.Pages[0];

            // Retrieve the shape by its unique ID
            Shape shape = page.Shapes.GetShape(shapeId);

            // Check whether the shape was found
            if (shape == null)
            {
                Console.WriteLine($"Shape with ID {shapeId} was not found on page 0.");
            }
            else
            {
                // Output some basic information about the retrieved shape
                Console.WriteLine($"Shape ID: {shape.ID}");
                Console.WriteLine($"Shape NameU: {shape.NameU}");
                if (shape.Master != null)
                {
                    Console.WriteLine($"Master Name: {shape.Master.Name}");
                }
                else
                {
                    Console.WriteLine("Shape does not have an associated master.");
                }

                // Additional processing of the shape can be placed here
                // For demonstration, we simply output that processing is complete
                Console.WriteLine("Shape retrieval and processing completed.");
            }

            // Save the diagram (unchanged) to an output file
            string outputPath = "output.vsdx";
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}