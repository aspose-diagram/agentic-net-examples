using System;
using System.IO;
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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Access the gradient fill if it exists
                        var gradientFill = shape.Fill?.GradientFill;
                        if (gradientFill == null)
                            continue;

                        // Adjust each gradient stop position by +0.1, clamping to 1.0
                        foreach (GradientStop stop in gradientFill.GradientStops)
                        {
                            double currentPos = stop.Position.Value;
                            double newPos = currentPos + 0.1;
                            if (newPos > 1.0)
                                newPos = 1.0;
                            stop.Position.Value = newPos;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}