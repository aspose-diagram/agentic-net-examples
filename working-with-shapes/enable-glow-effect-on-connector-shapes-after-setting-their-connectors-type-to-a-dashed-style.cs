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

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Process only connector shapes (1‑D shapes)
                    if (shape.OneD)
                    {
                        // Set the connector line pattern to dashed
                        shape.Line.LinePattern.Value = LinePatternValue.Dash;

                        // Apply a glow effect using a bright line color, increased weight, and simple shadow
                        shape.Line.LineColor.Value = "#FFFF00"; // Bright yellow for glow
                        shape.Line.LineWeight.Value = 0.05; // Thicker line to enhance glow
                        shape.Fill.ShdwForegnd.Value = "#FFFF00"; // Shadow color matches glow
                        shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple; // Simple shadow type
                    }
                }
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}