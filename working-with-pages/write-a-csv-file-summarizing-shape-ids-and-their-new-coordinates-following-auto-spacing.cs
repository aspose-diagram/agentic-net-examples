using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Configure auto-spacing options (default distances)
        AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
        // Example distances; adjust as needed
        autoSpaceOptions.DistanceInHorizontal = 0.5;
        autoSpaceOptions.DistanceInVertical = 0.5;

        try
        {
            // Apply auto-spacing to each page
            foreach (Page page in diagram.Pages)
            {
                // Auto-space all shapes on the page using the configured options
                page.AutoSpaceShapes(page.Shapes, autoSpaceOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Auto-spacing failed: {ex.Message}");
            return;
        }

        try
        {
            // Write CSV header and shape data
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // CSV header
                writer.WriteLine("ShapeID,PinX,PinY");

                // Iterate through pages and shapes to capture new coordinates
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve shape ID and coordinates
                        long shapeId = shape.ID;
                        double pinX = shape.XForm.PinX.Value;
                        double pinY = shape.XForm.PinY.Value;

                        // Write a CSV line
                        writer.WriteLine($"{shapeId},{pinX},{pinY}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV file: {ex.Message}");
            return;
        }

        Console.WriteLine($"CSV file created successfully at: {outputPath}");
    }
}