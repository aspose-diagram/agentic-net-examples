using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Dictionary to store created styles per shape master name.
            Dictionary<string, StyleSheet> styleMap = new Dictionary<string, StyleSheet>(StringComparer.OrdinalIgnoreCase);

            // First pass: create or retrieve a stylesheet for each shape type and apply it.
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes.
                    if (shape.Del == BOOL.True)
                        continue;

                    // Determine the shape type via its master name.
                    string masterName = shape.Master?.Name ?? "Unknown";

                    // Choose a color based on the master name.
                    string colorHex;
                    if (masterName.IndexOf("Rectangle", StringComparison.OrdinalIgnoreCase) >= 0)
                        colorHex = "#FF0000"; // Red for rectangles.
                    else if (masterName.IndexOf("Ellipse", StringComparison.OrdinalIgnoreCase) >= 0)
                        colorHex = "#00FF00"; // Green for ellipses.
                    else
                        colorHex = "#0000FF"; // Blue for other shapes.

                    // If a style for this master name does not exist, create it.
                    if (!styleMap.TryGetValue(masterName, out StyleSheet style))
                    {
                        style = new StyleSheet();
                        style.ID = diagram.StyleSheets.Count + 1;
                        // Optional: set a name if the property exists.
                        // style.Name = $"Style_{masterName}";
                        Aspose.Diagram.Char ch = new Aspose.Diagram.Char();
                        ch.Color.Value = colorHex;
                        style.Chars.Add(ch);
                        diagram.StyleSheets.Add(style);
                        styleMap[masterName] = style;
                    }

                    // Apply the stylesheet to the shape's text.
                    shape.TextStyle = style;
                }
            }

            // Validation pass: ensure each shape's text color matches the expected color.
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.True)
                        continue;

                    string masterName = shape.Master?.Name ?? "Unknown";

                    // Determine expected color using the same logic as before.
                    string expectedColor;
                    if (masterName.IndexOf("Rectangle", StringComparison.OrdinalIgnoreCase) >= 0)
                        expectedColor = "#FF0000";
                    else if (masterName.IndexOf("Ellipse", StringComparison.OrdinalIgnoreCase) >= 0)
                        expectedColor = "#00FF00";
                    else
                        expectedColor = "#0000FF";

                    // Retrieve the applied style.
                    StyleSheet appliedStyle = shape.TextStyle;
                    if (appliedStyle == null || appliedStyle.Chars.Count == 0)
                    {
                        Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} has no text style applied.");
                        continue;
                    }

                    string actualColor = appliedStyle.Chars[0].Color.Value;
                    if (!string.Equals(actualColor, expectedColor, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.Error.WriteLine($"Validation failed for shape ID {shape.ID} on page {page.ID}: expected color {expectedColor}, but found {actualColor}.");
                        // Optionally throw to stop execution.
                        throw new Exception("Color validation error.");
                    }
                }
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}