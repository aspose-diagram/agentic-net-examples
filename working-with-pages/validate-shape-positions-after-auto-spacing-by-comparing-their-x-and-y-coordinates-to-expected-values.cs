using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Expected positions after auto-spacing (shape ID -> (PinX, PinY))
        var expectedPositions = new Dictionary<long, (double X, double Y)>
        {
            { 1, (2.0, 3.0) },
            { 2, (4.0, 5.0) }
            // Add more expected entries as needed
        };

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Perform auto-spacing on each page
            foreach (Page page in diagram.Pages)
            {
                AutoSpaceOptions options = new AutoSpaceOptions();
                options.DistanceInHorizontal = 0.5;
                options.DistanceInVertical = 0.5;

                page.AutoSpaceShapes(page.Shapes, options);
            }

            // Validate shape positions
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    if (expectedPositions.TryGetValue(shape.ID, out var expected))
                    {
                        double actualX = shape.XForm.PinX.Value;
                        double actualY = shape.XForm.PinY.Value;

                        const double tolerance = 0.001;
                        bool xMatches = Math.Abs(actualX - expected.X) <= tolerance;
                        bool yMatches = Math.Abs(actualY - expected.Y) <= tolerance;

                        if (!xMatches || !yMatches)
                        {
                            Console.Error.WriteLine(
                                $"Shape ID {shape.ID} position mismatch. Expected (X={expected.X}, Y={expected.Y}), " +
                                $"Actual (X={actualX}, Y={actualY})");
                            // Optionally throw to stop execution
                            throw new Exception($"Validation failed for shape ID {shape.ID}");
                        }
                    }
                }
            }

            Console.WriteLine("All shape positions match expected values after auto-spacing.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}