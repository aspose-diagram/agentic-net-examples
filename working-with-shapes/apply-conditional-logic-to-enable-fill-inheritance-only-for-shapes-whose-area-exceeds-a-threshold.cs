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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Area threshold (in square inches) for enabling fill inheritance
        double areaThreshold = 1000.0;

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Retrieve shape dimensions
                    double width = shape.XForm.Width.Value;
                    double height = shape.XForm.Height.Value;

                    // Calculate shape area
                    double area = width * height;

                    // Enable fill inheritance for shapes exceeding the threshold
                    if (area > areaThreshold)
                    {
                        // Set the fill foreground to inherit from parent/master
                        shape.Fill.FillForegnd.Ufe.F = "INHERITED()";
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}