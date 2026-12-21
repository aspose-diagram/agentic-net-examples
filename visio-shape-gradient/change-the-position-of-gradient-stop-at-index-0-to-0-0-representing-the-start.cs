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
                        // Check if the shape has a gradient fill (FillPattern value 25)
                        if (shape.Fill != null && shape.Fill.FillPattern != null && shape.Fill.FillPattern.Value == 25)
                        {
                            // Ensure GradientFill and GradientStops are available
                            if (shape.Fill.GradientFill != null && shape.Fill.GradientFill.GradientStops != null)
                            {
                                var gradientStops = shape.Fill.GradientFill.GradientStops;
                                // Modify the position of the first gradient stop if it exists
                                if (gradientStops.Count > 0)
                                {
                                    // Access the first stop (index 0)
                                    GradientStop firstStop = gradientStops[0];
                                    // Set its position to 0.0 (start)
                                    firstStop.Position.Value = 0.0;
                                }
                            }
                        }
                    }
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