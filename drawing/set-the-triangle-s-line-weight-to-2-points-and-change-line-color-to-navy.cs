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

            // Assume the triangle shape has ID 1 on the first page
            // Adjust the ID or selection logic as needed for your diagram
            Aspose.Diagram.Page page = diagram.Pages[0];
            Shape triangle = page.Shapes.GetShape(1);

            // Set line weight to 2 points (2/72 inches)
            triangle.Line.LineWeight.Value = 2.0 / 72.0;

            // Set line color to navy (#000080)
            triangle.Line.LineColor.Value = "#000080";

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}