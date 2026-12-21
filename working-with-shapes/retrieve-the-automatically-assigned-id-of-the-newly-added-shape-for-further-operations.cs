using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the first page of the diagram
            Page page = diagram.Pages[0];

            // Add a new rectangle shape to the page
            // Parameters: pinX, pinY, width, height, master name
            long newShapeId = page.AddShape(2.0, 2.0, 2.0, 1.0, "Rectangle");

            // Retrieve the newly added shape using its automatically assigned ID
            Shape newShape = page.Shapes.GetShape(newShapeId);

            // Output the ID of the newly added shape
            Console.WriteLine($"Added shape ID: {newShape.ID}");

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine("Diagram saved successfully.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}