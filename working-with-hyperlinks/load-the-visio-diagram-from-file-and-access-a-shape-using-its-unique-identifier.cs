using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Unique identifier of the shape to retrieve (example value)
        long shapeId = 1;

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram does not contain any pages.");
                    return;
                }

                // Access the first page (you can change the index as needed)
                Page page = diagram.Pages[0];

                // Retrieve the shape by its unique identifier
                Shape shape = page.Shapes.GetShape(shapeId);

                // Output basic information about the retrieved shape
                Console.WriteLine($"Shape ID: {shape.ID}");
                Console.WriteLine($"Shape Name: {shape.Name}");
                string masterName = shape.Master != null ? shape.Master.Name : "<no master>";
                Console.WriteLine($"Master Name: {masterName}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}