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

        // Prompt user for line thickness (in inches)
        Console.Write("Enter line thickness (in inches): ");
        string? answer = Console.ReadLine();
        double lineWeight = 0.2; // default thickness
        if (!string.IsNullOrWhiteSpace(answer) && double.TryParse(answer, out double parsedWeight))
        {
            lineWeight = parsedWeight;
        }

        try
        {
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page (assumes at least one page exists)
                Page page = diagram.Pages[0];

                // Retrieve shape with ID 1 (assumed to be the circle)
                Shape shape = page.Shapes.GetShape(1);

                // Ensure the shape is not deleted before modifying
                if (shape.Del == BOOL.False)
                {
                    // Set the line thickness
                    shape.Line.LineWeight.Value = lineWeight;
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