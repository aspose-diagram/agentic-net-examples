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
                // Create a new stylesheet for highlighting shapes
                StyleSheet highlightStyle = new StyleSheet();
                highlightStyle.ID = diagram.StyleSheets.Count + 1;

                // Define character (text) style – red color
                Aspose.Diagram.Char charStyle = new Aspose.Diagram.Char();
                charStyle.IX = 0;
                charStyle.Color.Value = "#FF0000"; // Red text
                highlightStyle.Chars.Add(charStyle);

                // Define line style – red border with weight
                highlightStyle.Line.LineColor.Value = "#FF0000"; // Red line
                highlightStyle.Line.LineWeight.Value = 2.0; // 2 pt weight

                // Define fill style – yellow background
                highlightStyle.Fill.FillForegnd.Value = "#FFFF00"; // Yellow fill

                // Add the stylesheet to the diagram
                diagram.StyleSheets.Add(highlightStyle);

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve plain text from the shape safely
                        string shapeText = shape.Text?.Value?.Text ?? string.Empty;

                        // Check if the text contains the word "Important" (case‑insensitive)
                        if (shapeText.IndexOf("Important", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Apply the highlight stylesheet to the shape
                            shape.TextStyle = highlightStyle;
                            shape.LineStyle = highlightStyle;
                            shape.FillStyle = highlightStyle;
                        }
                    }
                }

                // Save the modified diagram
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
