using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output JSON report file
        string outputReportPath = "outputReport.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Ensure the page has at least one shape
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Retrieve the first shape (indexer uses int)
                Shape shape = page.Shapes[0];

                // Rotate the shape by 45 degrees
                double rotationDegrees = 45.0;
                shape.XForm.Angle.Value = rotationDegrees;

                // Capture the new bounding box data
                double pinX = shape.XForm.PinX.Value;
                double pinY = shape.XForm.PinY.Value;
                double width = shape.XForm.Width.Value;
                double height = shape.XForm.Height.Value;
                double angle = shape.XForm.Angle.Value;

                // Prepare report object
                var report = new
                {
                    ShapeId = shape.ID,
                    BoundingBox = new
                    {
                        PinX = pinX,
                        PinY = pinY,
                        Width = width,
                        Height = height,
                        Angle = angle
                    }
                };

                // Serialize report to JSON with indentation
                string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to the output file
                File.WriteAllText(outputReportPath, json);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}