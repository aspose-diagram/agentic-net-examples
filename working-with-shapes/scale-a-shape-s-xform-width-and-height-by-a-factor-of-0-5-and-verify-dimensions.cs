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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Define the shape ID to scale (example uses ID = 1)
            long targetShapeId = 1;

            // Flag to indicate whether the shape was found
            bool shapeFound = false;

            // Iterate through all pages to locate the shape
            foreach (Page page in diagram.Pages)
            {
                // Retrieve the shape by ID; GetShape returns null if not found
                Shape shape = page.Shapes.GetShape(targetShapeId);
                if (shape == null || shape.Del == BOOL.True)
                {
                    continue;
                }

                shapeFound = true;

                // Store original dimensions
                double originalWidth = shape.XForm.Width.Value;
                double originalHeight = shape.XForm.Height.Value;

                // Scale dimensions by a factor of 0.5
                double scaleFactor = 0.5;
                shape.XForm.Width.Value = originalWidth * scaleFactor;
                shape.XForm.Height.Value = originalHeight * scaleFactor;

                // Verify the new dimensions
                double expectedWidth = originalWidth * scaleFactor;
                double expectedHeight = originalHeight * scaleFactor;
                double tolerance = 0.0001;

                if (Math.Abs(shape.XForm.Width.Value - expectedWidth) > tolerance ||
                    Math.Abs(shape.XForm.Height.Value - expectedHeight) > tolerance)
                {
                    throw new Exception("Scaled dimensions do not match expected values.");
                }

                // Since the shape is found and processed, exit the loop
                break;
            }

            if (!shapeFound)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} was not found or is deleted.");
                return;
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine("Shape scaling completed successfully.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}