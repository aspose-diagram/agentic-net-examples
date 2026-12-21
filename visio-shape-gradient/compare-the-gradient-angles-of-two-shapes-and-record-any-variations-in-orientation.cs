using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram files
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
            {
                // Load second diagram
                using (Diagram diagram2 = new Diagram(secondPath))
                {
                    // Retrieve first shape from each diagram (first page, first shape)
                    Shape shape1 = null;
                    Shape shape2 = null;

                    // Get first shape from diagram1
                    foreach (Page page in diagram1.Pages)
                    {
                        foreach (Shape s in page.Shapes)
                        {
                            shape1 = s;
                            break;
                        }
                        if (shape1 != null) break;
                    }

                    // Get first shape from diagram2
                    foreach (Page page in diagram2.Pages)
                    {
                        foreach (Shape s in page.Shapes)
                        {
                            shape2 = s;
                            break;
                        }
                        if (shape2 != null) break;
                    }

                    if (shape1 == null || shape2 == null)
                    {
                        Console.Error.WriteLine("Could not find a shape in one of the diagrams.");
                        return;
                    }

                    // Retrieve gradient angles if gradient is enabled
                    double? angle1 = null;
                    double? angle2 = null;

                    if (shape1.Fill?.GradientFill?.GradientEnabled?.Value == BOOL.True)
                    {
                        angle1 = shape1.Fill.GradientFill.GradientAngle?.Value;
                    }

                    if (shape2.Fill?.GradientFill?.GradientEnabled?.Value == BOOL.True)
                    {
                        angle2 = shape2.Fill.GradientFill.GradientAngle?.Value;
                    }

                    // Compare angles and report variations
                    if (angle1.HasValue && angle2.HasValue)
                    {
                        if (Math.Abs(angle1.Value - angle2.Value) > 0.0001)
                        {
                            Console.WriteLine($"Gradient angle differs: Diagram1 = {angle1.Value}°, Diagram2 = {angle2.Value}°");
                        }
                        else
                        {
                            Console.WriteLine($"Gradient angles are identical: {angle1.Value}°");
                        }
                    }
                    else if (!angle1.HasValue && !angle2.HasValue)
                    {
                        Console.WriteLine("Neither shape has a gradient fill enabled.");
                    }
                    else
                    {
                        Console.WriteLine("One shape has gradient fill enabled while the other does not.");
                        if (angle1.HasValue)
                            Console.WriteLine($"Diagram1 gradient angle: {angle1.Value}° (gradient enabled)");
                        else
                            Console.WriteLine("Diagram1 gradient not enabled.");

                        if (angle2.HasValue)
                            Console.WriteLine($"Diagram2 gradient angle: {angle2.Value}° (gradient enabled)");
                        else
                            Console.WriteLine("Diagram2 gradient not enabled.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}