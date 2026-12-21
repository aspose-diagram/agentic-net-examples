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
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define a tolerance for detecting overlapping positions (in inches)
                const double tolerance = 0.01;
                // Define the vertical offset to apply for each overlapping comment
                const double offsetStep = 0.2;

                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Collect all annotations (comments) on the current page
                    List<Annotation> annotations = new List<Annotation>(page.PageSheet.Annotations);

                    // Dictionary to track how many times a rounded position has been seen
                    Dictionary<(double, double), int> positionCounts = new Dictionary<(double, double), int>();

                    // Process each annotation
                    foreach (Annotation ann in annotations)
                    {
                        // Attempt to read the X and Y coordinates of the annotation.
                        // The X and Y properties are assumed to be of type DoubleValue.
                        double x = ann.X?.Value ?? 0.0;
                        double y = ann.Y?.Value ?? 0.0;

                        // Round coordinates to reduce floating‑point noise
                        double roundedX = Math.Round(x / tolerance) * tolerance;
                        double roundedY = Math.Round(y / tolerance) * tolerance;
                        var key = (roundedX, roundedY);

                        if (positionCounts.TryGetValue(key, out int existingCount))
                        {
                            // Overlap detected – calculate a new Y position by applying an offset
                            double newY = y + offsetStep * (existingCount + 1);
                            // Update the annotation's Y coordinate
                            if (ann.Y != null)
                            {
                                ann.Y.Value = newY;
                            }

                            // Increment the count for this position
                            positionCounts[key] = existingCount + 1;
                        }
                        else
                        {
                            // First time this position is seen
                            positionCounts[key] = 0;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}