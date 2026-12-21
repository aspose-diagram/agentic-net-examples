using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vdx";
        string outputPath = "output.vdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the VDX diagram
            Diagram diagram = new Diagram(inputPath);

            // Assume the shape is on the first page
            Page page = diagram.Pages[0];

            // Shape ID to modify (as a long)
            long shapeId = 5;

            // Retrieve the shape by ID
            Shape shape = page.Shapes.GetShape(shapeId);
            if (shape == null)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} not found.");
                return;
            }

            // Create a dynamic string to replace the shape's text
            string newText = $"Updated at {DateTime.Now:yyyy-MM-dd HH:mm:ss}";

            // Clear existing text and set the new text
            shape.Text.Value.Clear();
            shape.Text.Value.Add(new Txt(newText));

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}