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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape has a gradient fill
                        if (shape.Fill != null && shape.Fill.GradientFill != null)
                        {
                            // Access the collection of gradient stops
                            GradientStopCollection stops = shape.Fill.GradientFill.GradientStops;

                            // Iterate through each gradient stop
                            foreach (GradientStop stop in stops)
                            {
                                // Retrieve color and position values
                                string color = stop.Color.Value;
                                double position = stop.Position.Value;

                                // Log the stop information
                                Console.WriteLine($"Shape ID {shape.ID}: Stop Color = {color}, Position = {position}");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}