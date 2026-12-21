using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Retrieve the actual rotation angle from the shape's Angle cell
                    double actualAngle = shape.XForm.Angle.Value;

                    // Look for a user-defined cell named "IntendedAngle"
                    bool hasIntended = false;
                    double intendedAngle = 0.0;

                    foreach (User user in shape.Users)
                    {
                        if (user.Name.Equals("IntendedAngle", StringComparison.OrdinalIgnoreCase))
                        {
                            if (double.TryParse(user.Value.Val, out double parsed))
                            {
                                intendedAngle = parsed;
                                hasIntended = true;
                            }
                            break;
                        }
                    }

                    // If an intended angle is defined, verify it matches the actual angle
                    if (hasIntended)
                    {
                        const double tolerance = 0.0001;
                        if (Math.Abs(actualAngle - intendedAngle) > tolerance)
                        {
                            Console.WriteLine($"Shape ID {shape.ID} on page {page.ID} angle mismatch. Actual: {actualAngle}, Intended: {intendedAngle}");
                        }
                        else
                        {
                            Console.WriteLine($"Shape ID {shape.ID} angle matches intended value {intendedAngle}.");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}