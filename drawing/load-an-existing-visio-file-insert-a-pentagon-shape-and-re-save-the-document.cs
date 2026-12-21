using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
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
            // Load the existing Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page
                Page page = diagram.Pages[0];

                // Define pentagon vertices (closed polygon) as a flat double array
                double[] pentagonPoints = new double[]
                {
                    7.0, 5.0,
                    5.618, 6.902,
                    3.382, 6.176,
                    3.382, 3.824,
                    5.618, 3.098,
                    7.0, 5.0 // close the shape
                };

                // Draw the pentagon on the page; DrawPolyline returns the shape ID
                long shapeId = page.DrawPolyline(pentagonPoints);

                // Retrieve the shape to modify its properties (e.g., fill color)
                Shape pentagonShape = page.Shapes.GetShape(shapeId);
                // Set fill color to light blue (RGB 173,216,230)
                pentagonShape.Fill.FillForegnd.Value = "RGB(173,216,230)";

                // Save the modified diagram back to a VSDX file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}