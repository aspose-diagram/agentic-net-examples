using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for SVG files
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            int processedCount = 0;
            Stopwatch stopwatch = new Stopwatch();

            // Start timing
            stopwatch.Start();

            // Iterate through pages and shapes, exporting up to 100 shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Build SVG file path for the current shape
                    string svgPath = Path.Combine(outputFolder, $"shape_{processedCount + 1}.svg");

                    try
                    {
                        // Export the shape to SVG using default options
                        shape.ToSvg(svgPath, new SVGSaveOptions());
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error exporting shape ID {shape.ID}: {ex.Message}");
                    }

                    processedCount++;

                    // Stop after 100 shapes have been processed
                    if (processedCount >= 100)
                        break;
                }

                if (processedCount >= 100)
                    break;
            }

            // Stop timing
            stopwatch.Stop();

            // Log the duration
            Console.WriteLine($"Converted {processedCount} shapes to SVG in {stopwatch.Elapsed}.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}