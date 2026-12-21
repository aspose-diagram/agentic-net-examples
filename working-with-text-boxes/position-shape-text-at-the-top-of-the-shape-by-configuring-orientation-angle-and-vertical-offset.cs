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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Assume we work with the first page
            Page page = diagram.Pages[0];

            // Identify the shape to modify (example uses shape ID 1)
            long shapeId = 1;
            Shape shape = page.Shapes.GetShape(shapeId);

            // Ensure the shape is not deleted
            if (shape.Del == BOOL.True)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} is deleted.");
                return;
            }

            // Set text orientation angle to 0 radians (no rotation)
            shape.TextXForm.TxtAngle.Value = 0;

            // Position text at the top of the shape
            // TxtLocPinY defines the local Y offset of the text block; set to 0 (top)
            shape.TextXForm.TxtLocPinY.Value = 0;
            // TxtPinY defines the Y coordinate of the text block origin; set to shape height
            shape.TextXForm.TxtPinY.Value = shape.XForm.Height.Value;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}