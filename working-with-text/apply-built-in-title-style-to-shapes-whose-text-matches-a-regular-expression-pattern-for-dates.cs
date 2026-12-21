using System;
using System.IO;
using System.Text.RegularExpressions;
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
                // Find the built‑in "Title" style sheet
                StyleSheet? titleStyle = null;
                foreach (StyleSheet ss in diagram.StyleSheets)
                {
                    if (ss.Name != null && ss.Name.Equals("Title", StringComparison.OrdinalIgnoreCase))
                    {
                        titleStyle = ss;
                        break;
                    }
                }

                if (titleStyle == null)
                {
                    Console.Error.WriteLine("Title style sheet not found in the diagram.");
                    return;
                }

                // Regular expression to match dates (e.g., 12/31/2023 or 2023-12-31)
                Regex dateRegex = new Regex(@"\b(\d{2}[\/\-]\d{2}[\/\-]\d{4}|\d{4}[\/\-]\d{2}[\/\-]\d{2})\b", RegexOptions.Compiled);

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Retrieve the plain text of the shape
                        string shapeText = shape.Text?.Value?.Text ?? string.Empty;

                        // Apply the Title style if the text matches the date pattern
                        if (dateRegex.IsMatch(shapeText))
                        {
                            shape.TextStyle = titleStyle;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}