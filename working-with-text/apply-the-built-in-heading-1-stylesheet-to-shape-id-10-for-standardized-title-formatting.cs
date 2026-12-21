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

            // Retrieve the first page (assuming the shape is on page 0)
            Page page = diagram.Pages[0];

            // Shape ID to format
            long targetShapeId = 10;

            // Get the shape with the specified ID
            Shape shape = page.Shapes.GetShape(targetShapeId);
            if (shape == null)
            {
                Console.Error.WriteLine($"Shape with ID {targetShapeId} not found.");
                return;
            }

            // Find the built‑in "Heading 1" stylesheet
            StyleSheet headingStyle = null;
            foreach (StyleSheet ss in diagram.StyleSheets)
            {
                if (ss.Name == "Heading 1")
                {
                    headingStyle = ss;
                    break;
                }
            }

            if (headingStyle == null)
            {
                Console.Error.WriteLine("Built‑in stylesheet 'Heading 1' not found in the document.");
                return;
            }

            // Apply the stylesheet to the shape's text, fill, and line styles
            shape.TextStyle = headingStyle;
            shape.FillStyle = headingStyle;
            shape.LineStyle = headingStyle;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}