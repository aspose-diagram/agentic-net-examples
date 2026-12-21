using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            bool hasInvalidRotation = false;
            int pageIndex = 0;

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure ThreeDFormat is available
                    if (shape.ThreeDFormat == null)
                        continue;

                    // Retrieve the Y-axis rotation angle
                    double rotationY = shape.ThreeDFormat.RotationYAngle.Value;

                    // Validate the rotation does not exceed 360 degrees
                    if (rotationY > 360.0)
                    {
                        hasInvalidRotation = true;
                        Console.WriteLine($"Shape ID {shape.ID} on page {pageIndex} has RotationYAngle {rotationY} exceeding 360 degrees.");
                    }
                }

                pageIndex++;
            }

            // Report overall validation result
            if (!hasInvalidRotation)
            {
                Console.WriteLine("All shapes have RotationYAngle within 360 degrees.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}