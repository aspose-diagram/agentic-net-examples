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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Create a custom stylesheet
            StyleSheet customStyle = new StyleSheet();
            customStyle.ID = diagram.StyleSheets.Count + 1;
            customStyle.Name = "CustomLineHeight";

            // (Optional) Configure any character style if needed
            // Example: set character color to black
            Aspose.Diagram.Char charStyle = new Aspose.Diagram.Char();
            charStyle.Color.Value = "#000000";
            charStyle.IX = 0;
            customStyle.Chars.Add(charStyle);

            // Add the stylesheet to the diagram
            diagram.StyleSheets.Add(customStyle);

            // Apply the stylesheet to each page
            foreach (Page page in diagram.Pages)
            {
                // Apply the same style for line, fill, and text
                page.ApplyStyle(customStyle.ID, customStyle.ID, customStyle.ID);
            }

            // Desired line spacing (in lines)
            double desiredLineSpacing = 1.5;

            // Iterate through pages and shapes to set and verify line spacing
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Process only shapes that contain text
                    string shapeText = shape.Text.Value?.ToString() ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(shapeText))
                        continue;

                    // Set line spacing for each paragraph in the shape
                    for (int i = 0; i < shape.Paras.Count; i++)
                    {
                        shape.Paras[i].SpLine.Value = desiredLineSpacing;
                    }

                    // Verify that the line spacing was applied correctly
                    for (int i = 0; i < shape.Paras.Count; i++)
                    {
                        double actualSpacing = shape.Paras[i].SpLine.Value;
                        if (Math.Abs(actualSpacing - desiredLineSpacing) > 0.001)
                        {
                            throw new Exception($"Line spacing verification failed for shape ID {shape.ID} on page {page.ID}.");
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}