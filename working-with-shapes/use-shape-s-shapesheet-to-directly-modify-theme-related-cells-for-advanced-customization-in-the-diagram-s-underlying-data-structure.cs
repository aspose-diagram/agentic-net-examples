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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Example: Directly modify theme-related cells via ShapeSheet properties
                    // Set custom fill foreground color (theme customization)
                    // The ColorValue expects a string like "RGB(255,0,0)" for red
                    shape.Fill.FillForegnd.Value = "RGB(255,0,0)";

                    // Set custom line color
                    shape.Line.LineColor.Value = "RGB(0,0,255)";

                    // Optionally modify line weight (theme-related visual property)
                    shape.Line.LineWeight.Value = 0.03; // inches

                    // Example: Modify the shape's quick style index to a custom value
                    // QuickStyle is stored in the ShapeSheet as a cell; use the QuickStyle property if available
                    // Since direct cell access is not provided, we simulate by setting the line pattern
                    shape.Line.LinePattern.Value = LinePatternValue.Dash;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}