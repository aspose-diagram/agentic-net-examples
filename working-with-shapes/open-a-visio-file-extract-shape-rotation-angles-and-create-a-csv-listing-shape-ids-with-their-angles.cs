using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string csvPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram = null;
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

        try
        {
            // Prepare CSV content
            var sb = new StringBuilder();
            sb.AppendLine("ShapeID,Angle");

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve shape ID
                    long shapeId = shape.ID;

                    // Retrieve rotation angle (in degrees)
                    double angle = shape.XForm.Angle.Value;

                    // Append CSV line
                    sb.AppendLine($"{shapeId},{angle}");
                }
            }

            // Write CSV to file
            File.WriteAllText(csvPath, sb.ToString());
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error while extracting angles or writing CSV: {ex.Message}");
        }
    }
}