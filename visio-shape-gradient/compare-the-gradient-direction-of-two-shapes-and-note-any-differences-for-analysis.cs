using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load first diagram
            using (Diagram diagram1 = new Diagram(inputPath))
            // Load second diagram
            using (Diagram diagram2 = new Diagram(secondPath))
            {
                // Get first page of each diagram
                Page page1 = diagram1.Pages[0];
                Page page2 = diagram2.Pages[0];

                // Retrieve the first shape on each page
                Shape shape1 = null;
                foreach (Shape s in page1.Shapes)
                {
                    shape1 = s;
                    break;
                }

                Shape shape2 = null;
                foreach (Shape s in page2.Shapes)
                {
                    shape2 = s;
                    break;
                }

                // Validate that shapes were found
                if (shape1 == null || shape2 == null)
                {
                    Console.Error.WriteLine("Could not find a shape on one of the diagrams.");
                    return;
                }

                // Access gradient fill information
                var gradFill1 = shape1.Fill?.GradientFill;
                var gradFill2 = shape2.Fill?.GradientFill;

                // Check if gradient fill is enabled for each shape
                BOOL gradEnabled1 = gradFill1?.GradientEnabled?.Value ?? BOOL.False;
                BOOL gradEnabled2 = gradFill2?.GradientEnabled?.Value ?? BOOL.False;

                // Report gradient enable status differences
                if (gradEnabled1 != gradEnabled2)
                {
                    Console.WriteLine($"Gradient enabled mismatch: Shape1 is {(gradEnabled1 == BOOL.True ? "enabled" : "disabled")}, Shape2 is {(gradEnabled2 == BOOL.True ? "enabled" : "disabled")}.");
                }

                // If both have gradient enabled, compare direction
                if (gradEnabled1 == BOOL.True && gradEnabled2 == BOOL.True)
                {
                    double dir1 = gradFill1?.GradientDir?.Value ?? 0.0;
                    double dir2 = gradFill2?.GradientDir?.Value ?? 0.0;

                    const double epsilon = 0.0001;
                    if (Math.Abs(dir1 - dir2) > epsilon)
                    {
                        Console.WriteLine($"Gradient direction differs: Shape1 = {dir1}, Shape2 = {dir2}");
                    }
                    else
                    {
                        Console.WriteLine($"Gradient direction is the same: {dir1}");
                    }
                }
                else
                {
                    Console.WriteLine("At least one shape does not have gradient fill enabled; direction comparison skipped.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}