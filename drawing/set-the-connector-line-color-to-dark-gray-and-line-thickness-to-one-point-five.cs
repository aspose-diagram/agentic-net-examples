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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Define dark gray color and line weight (1.5 points = 1.5/72 inches)
            string darkGrayHex = "#A9A9A9";
            double lineWeightInInches = 1.5 / 72.0;

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Process only connector shapes (1-D shapes)
                    if (shape.OneD)
                    {
                        // Set line color to dark gray
                        shape.Line.LineColor.Value = darkGrayHex;

                        // Set line thickness to 1.5 points
                        shape.Line.LineWeight.Value = lineWeightInInches;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}