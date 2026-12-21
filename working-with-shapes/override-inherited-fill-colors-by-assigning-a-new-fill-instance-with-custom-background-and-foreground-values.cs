using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the Visio diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page (index 0)
                Page page = diagram.Pages[0];

                // Retrieve a shape by its ID (example uses ID 1)
                long shapeId = 1;
                Shape shape = page.Shapes.GetShape(shapeId);

                // Override inherited fill by setting explicit fill colors
                // Set solid fill pattern (1 = solid)
                shape.Fill.FillPattern.Value = 1;
                // Set foreground (foreground) color
                shape.Fill.FillForegnd.Value = "#FF0000"; // Red
                // Set background color
                shape.Fill.FillBkgnd.Value = "#00FF00"; // Green

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}