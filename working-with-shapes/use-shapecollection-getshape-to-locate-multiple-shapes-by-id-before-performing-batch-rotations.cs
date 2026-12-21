using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Define the IDs of the shapes to rotate.
            long[] shapeIds = new long[] { 1, 2, 3 };

            // Iterate over each shape ID, retrieve the shape, and apply rotation.
            foreach (long shapeId in shapeIds)
            {
                // Retrieve the shape using ShapeCollection.GetShape.
                Shape shape = diagram.Pages[0].Shapes.GetShape(shapeId);

                // Skip the shape if it is logically deleted.
                if (shape.Del == BOOL.True)
                    continue;

                // Set the rotation angle (in degrees). Example: 45 degrees.
                shape.XForm.Angle.Value = 45.0;
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}