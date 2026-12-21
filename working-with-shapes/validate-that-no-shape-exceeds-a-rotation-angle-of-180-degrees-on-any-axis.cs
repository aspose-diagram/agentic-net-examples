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

            bool hasViolation = false;
            int pageIndex = 0;

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check 2D rotation angle
                    double angle2D = shape.XForm.Angle.Value;
                    if (Math.Abs(angle2D) > 180)
                    {
                        Console.WriteLine($"Shape ID {shape.ID} on page {pageIndex} exceeds 2D rotation: {angle2D} degrees.");
                        hasViolation = true;
                    }

                    // Check 3D X-axis rotation
                    double rotX = shape.ThreeDFormat.RotationXAngle.Value;
                    if (Math.Abs(rotX) > 180)
                    {
                        Console.WriteLine($"Shape ID {shape.ID} on page {pageIndex} exceeds X-axis rotation: {rotX} degrees.");
                        hasViolation = true;
                    }

                    // Check 3D Y-axis rotation
                    double rotY = shape.ThreeDFormat.RotationYAngle.Value;
                    if (Math.Abs(rotY) > 180)
                    {
                        Console.WriteLine($"Shape ID {shape.ID} on page {pageIndex} exceeds Y-axis rotation: {rotY} degrees.");
                        hasViolation = true;
                    }

                    // Check 3D Z-axis rotation
                    double rotZ = shape.ThreeDFormat.RotationZAngle.Value;
                    if (Math.Abs(rotZ) > 180)
                    {
                        Console.WriteLine($"Shape ID {shape.ID} on page {pageIndex} exceeds Z-axis rotation: {rotZ} degrees.");
                        hasViolation = true;
                    }
                }

                pageIndex++;
            }

            // Report result if no violations found
            if (!hasViolation)
            {
                Console.WriteLine("All shapes have rotation angles within 180 degrees on all axes.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}