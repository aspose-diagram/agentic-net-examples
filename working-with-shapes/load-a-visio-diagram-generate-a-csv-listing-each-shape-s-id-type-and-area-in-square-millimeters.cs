using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Output CSV file path
        string outputPath = "shapes.csv";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Prepare to write CSV
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Write CSV header
                writer.WriteLine("ID,Type,Area_mm2");

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve shape ID
                        long shapeId = shape.ID;

                        // Retrieve shape type as string
                        string shapeType = shape.Type.ToString();

                        // Retrieve width and height (in inches)
                        double widthInches = shape.XForm.Width.Value;
                        double heightInches = shape.XForm.Height.Value;

                        // Calculate area in square millimeters (1 inch = 25.4 mm)
                        double areaMm2 = widthInches * heightInches * 25.4 * 25.4;

                        // Write CSV line
                        writer.WriteLine($"{shapeId},{shapeType},{areaMm2:F2}");
                    }
                }
            }

            Console.WriteLine($"CSV file generated successfully at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}