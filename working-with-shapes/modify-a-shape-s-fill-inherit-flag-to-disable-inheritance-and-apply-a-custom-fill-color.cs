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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Get the first page (index 0)
            Page page = diagram.Pages[0];

            // Retrieve the shape with ID 1
            Shape shape = page.Shapes.GetShape(1);

            // Disable fill inheritance by assigning the current fill foreground value to itself
            shape.Fill.FillForegnd.Value = shape.Fill.FillForegnd.Value;

            // Ensure the fill pattern is solid
            shape.Fill.FillPattern.Value = 1;

            // Apply a custom fill color (red)
            shape.Fill.FillForegnd.Value = "#FF0000";

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}