using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool stopModified = false;

                // Iterate through pages and shapes to locate a gradient fill with at least two stops
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape has a gradient fill
                        if (shape.Fill != null && shape.Fill.GradientFill != null)
                        {
                            var gradientFill = shape.Fill.GradientFill;

                            // Verify there are at least two gradient stops
                            if (gradientFill.GradientStops != null && gradientFill.GradientStops.Count > 1)
                            {
                                // Retrieve the stop at index 1 (second stop)
                                GradientStop stop = gradientFill.GradientStops[1];

                                // Change its position to the midpoint (0.5)
                                stop.Position.Value = 0.5;

                                stopModified = true;
                                break; // Exit after modifying the first applicable shape
                            }
                        }
                    }

                    if (stopModified)
                        break;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}