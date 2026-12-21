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
            // Load the existing diagram
            Diagram diagram = new Diagram(inputPath);

            // Define rectangle dimensions and position
            double rectWidth = 2.0;
            double rectHeight = 2.0;
            double pinX = 5.0; // X coordinate of the shape's center
            double pinY = 5.0; // Y coordinate of the shape's center

            // Add a rectangle shape to page 0 using the built‑in "Rectangle" master
            long shapeId = diagram.AddShape(pinX, pinY, rectWidth, rectHeight, "Rectangle", 0);

            // Retrieve the newly added shape to modify its properties if needed
            Shape rectangle = diagram.Pages[0].Shapes.GetShape(shapeId);
            rectangle.XForm.Width.Value = rectWidth;
            rectangle.XForm.Height.Value = rectHeight;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}