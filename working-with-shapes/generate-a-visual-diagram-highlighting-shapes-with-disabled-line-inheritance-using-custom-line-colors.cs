using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
                        // Check if the shape's line does NOT inherit from its parent (custom line)
                        // Inherited line color is stored in shape.InheritLine.LineColor.Value
                        // Current line color is stored in shape.Line.LineColor.Value
                        if (shape.Line.LineColor.Value != shape.InheritLine.LineColor.Value)
                        {
                            // Highlight the shape by setting a custom line color (bright red) and a thicker weight
                            shape.Line.LineColor.Value = "#FF0000"; // Red color
                            shape.Line.LineWeight.Value = 0.03; // Thicker line (in inches)
                            // Optionally set a solid line pattern
                            shape.Line.LinePattern.Value = LinePatternValue.Solid;
                        }
                    }
                }

                // Save the modified diagram to the output file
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