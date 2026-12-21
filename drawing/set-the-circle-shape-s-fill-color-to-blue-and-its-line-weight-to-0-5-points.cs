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

            // Assume the circle shape is on the first page with shape ID 1
            // Adjust the page name or shape ID as needed for your diagram
            Page page = diagram.Pages[0];
            Shape shape = page.Shapes.GetShape(1);

            // Ensure the shape is not deleted
            if (shape.Del == BOOL.True)
            {
                Console.Error.WriteLine("The target shape is marked as deleted.");
                return;
            }

            // Set fill pattern to solid (value 1) and fill color to blue
            shape.Fill.FillPattern.Value = 1; // solid fill
            shape.Fill.FillForegnd.Value = "#0000FF"; // blue color

            // Set line weight to 0.5 points (0.5/72 inches)
            shape.Line.LineWeight.Value = 0.5 / 72.0;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}