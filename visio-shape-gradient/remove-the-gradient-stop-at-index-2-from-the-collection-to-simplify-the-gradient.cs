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

            // Ensure there is at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Ensure there is at least one shape on the page
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The first page contains no shapes.");
                return;
            }

            // Get the first shape (you can adjust selection logic as needed)
            Shape shape = page.Shapes[0];

            // Access the gradient fill stops collection
            GradientStopCollection stops = shape.Fill.GradientFill.GradientStops;

            // If there are fewer than 3 stops, nothing to remove at index 2
            if (stops.Count <= 2)
            {
                Console.WriteLine("The shape has fewer than three gradient stops; no removal performed.");
            }
            else
            {
                // Collect stops to keep (all except the one at index 2)
                List<GradientStop> keepers = new List<GradientStop>();
                int index = 0;
                foreach (GradientStop stop in stops)
                {
                    if (index != 2)
                    {
                        keepers.Add(stop);
                    }
                    index++;
                }

                // Clear existing stops
                stops.Clear();

                // Re-add the kept stops
                foreach (GradientStop stop in keepers)
                {
                    // Add using the original position and color values
                    stops.Add(stop.Position, stop.Color);
                }

                Console.WriteLine("Removed gradient stop at index 2.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}