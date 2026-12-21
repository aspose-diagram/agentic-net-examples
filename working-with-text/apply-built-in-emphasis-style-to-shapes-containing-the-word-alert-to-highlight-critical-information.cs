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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Locate the built‑in 'Emphasis' style sheet
                StyleSheet emphasisStyle = null;
                foreach (StyleSheet ss in diagram.StyleSheets)
                {
                    if (ss.Name != null && ss.Name.Equals("Emphasis", StringComparison.OrdinalIgnoreCase))
                    {
                        emphasisStyle = ss;
                        break;
                    }
                }

                if (emphasisStyle == null)
                {
                    Console.Error.WriteLine("Emphasis style sheet not found in the diagram.");
                    return;
                }

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve shape text safely
                        string shapeText = shape.Text?.Value?.ToString() ?? string.Empty;

                        // Check if the text contains the word 'Alert'
                        if (shapeText.IndexOf("Alert", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Apply the Emphasis style to text, fill, and line
                            shape.TextStyle = emphasisStyle;
                            shape.FillStyle = emphasisStyle;
                            shape.LineStyle = emphasisStyle;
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