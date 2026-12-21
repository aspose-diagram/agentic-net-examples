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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Assume the shape we want to modify is on the first page with ID 1
                // Retrieve the first page
                Page page = diagram.Pages[0];

                // Retrieve the shape by its ID (long)
                long shapeId = 1;
                Shape shape = page.Shapes.GetShape(shapeId);

                // Convert 2.5 centimeters to inches (1 inch = 2.54 cm)
                double heightInInches = 2.5 / 2.54;

                // Set the height of the shape using SetHeight
                shape.SetHeight(heightInInches);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}