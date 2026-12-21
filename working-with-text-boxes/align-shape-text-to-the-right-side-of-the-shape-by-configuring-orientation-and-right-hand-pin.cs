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

            // Define the target shape ID (example uses shape with ID 1)
            long shapeId = 1;

            // Retrieve the first page (assumes at least one page exists)
            Page page = diagram.Pages[0];

            // Get the shape by its ID
            Shape shape = page.Shapes.GetShape(shapeId);

            // Ensure the shape is not deleted before modifying
            if (shape.Del == BOOL.True)
            {
                Console.Error.WriteLine($"Shape with ID {shapeId} is marked as deleted.");
                return;
            }

            // Align text to the right side of the shape
            // Set the text block location pin to the right edge of the shape
            shape.TextXForm.TxtLocPinX.Value = shape.XForm.Width.Value;

            // Set the text block pin to its right edge so the text aligns right
            shape.TextXForm.TxtPinX.Value = shape.XForm.Width.Value;

            // Ensure text orientation is horizontal (angle = 0)
            shape.TextXForm.TxtAngle.Value = 0.0;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}