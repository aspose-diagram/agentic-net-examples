using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input file and parameters.
        string inputPath = "input.vsdx";
        string shapeName = "MyShape";
        long expectedId = 5L;

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first (active) page.
                Page page = diagram.ActivePage;

                // Retrieve the shape by its name.
                Shape shape = page.Shapes.GetShape(shapeName);

                // If the shape is not found, GetShape returns null.
                if (shape == null)
                {
                    Console.Error.WriteLine($"Shape with name \"{shapeName}\" not found.");
                    return;
                }

                // Compare the shape's ID with the expected identifier.
                if (shape.ID == expectedId)
                {
                    Console.WriteLine($"Shape \"{shapeName}\" has the expected ID: {expectedId}.");
                }
                else
                {
                    Console.WriteLine($"Shape \"{shapeName}\" ID mismatch. Actual ID: {shape.ID}, Expected ID: {expectedId}.");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}