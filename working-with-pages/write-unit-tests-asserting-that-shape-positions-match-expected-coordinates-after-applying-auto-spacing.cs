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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Expected shape positions after auto-spacing (shape ID -> (PinX, PinY))
        var expectedPositions = new Dictionary<long, (double PinX, double PinY)>
        {
            { 1, (2.0, 3.0) },
            { 2, (4.0, 5.0) }
        };

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure auto-spacing options
            AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
            autoSpaceOptions.DistanceInHorizontal = 0.5;
            autoSpaceOptions.DistanceInVertical = 0.5;

            // Apply auto-spacing to each page
            foreach (Page page in diagram.Pages)
            {
                page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
            }

            // Verify shape positions match expected coordinates
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    if (expectedPositions.TryGetValue(shape.ID, out var expected))
                    {
                        double actualPinX = shape.XForm.PinX.Value;
                        double actualPinY = shape.XForm.PinY.Value;

                        // Allow a small tolerance for floating point comparison
                        const double tolerance = 0.001;

                        bool pinXMatches = Math.Abs(actualPinX - expected.PinX) <= tolerance;
                        bool pinYMatches = Math.Abs(actualPinY - expected.PinY) <= tolerance;

                        if (!pinXMatches || !pinYMatches)
                        {
                            throw new Exception(
                                $"Shape ID {shape.ID} position mismatch. Expected (PinX,PinY)=({expected.PinX},{expected.PinY}) " +
                                $"but got ({actualPinX},{actualPinY}).");
                        }
                    }
                }
            }

            Console.WriteLine("All shape positions are as expected after auto-spacing.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}