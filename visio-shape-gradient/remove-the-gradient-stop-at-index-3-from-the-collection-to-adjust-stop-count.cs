using System;
using System.IO;
using System.Collections.Generic;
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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            bool stopRemoved = false;

            // Iterate through pages and shapes to find a shape with gradient stops
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has a gradient fill
                    if (shape.Fill == null || shape.Fill.GradientFill == null)
                        continue;

                    var gradientStops = shape.Fill.GradientFill.GradientStops;

                    // Check if there is a stop at index 3 (fourth stop)
                    if (gradientStops.Count > 3)
                    {
                        // Collect stops to keep (all except index 3)
                        List<GradientStop> keepStops = new List<GradientStop>();
                        for (int i = 0; i < gradientStops.Count; i++)
                        {
                            if (i != 3)
                                keepStops.Add(gradientStops[i]);
                        }

                        // Clear existing stops and re-add the kept ones
                        gradientStops.Clear();
                        foreach (GradientStop stop in keepStops)
                        {
                            gradientStops.Add(stop.Position, stop.Color);
                        }

                        stopRemoved = true;
                        // Stop after processing the first matching shape
                        break;
                    }
                }

                if (stopRemoved)
                    break;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}