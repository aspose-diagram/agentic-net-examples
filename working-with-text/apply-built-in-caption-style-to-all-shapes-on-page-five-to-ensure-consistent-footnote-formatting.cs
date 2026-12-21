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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least five pages (zero‑based index 4)
                if (diagram.Pages.Count < 5)
                {
                    Console.Error.WriteLine("The diagram does not contain a page five.");
                    return;
                }

                // Retrieve page five
                Page pageFive = diagram.Pages[4];

                // Locate the built‑in "Caption" style sheet
                StyleSheet captionStyle = null;
                foreach (StyleSheet ss in diagram.StyleSheets)
                {
                    // NameU holds the style name; compare directly
                    if (!string.IsNullOrEmpty(ss.NameU) && ss.NameU == "Caption")
                    {
                        captionStyle = ss;
                        break;
                    }
                }

                // If the Caption style is not present, create a simple fallback style
                if (captionStyle == null)
                {
                    Console.Error.WriteLine("Caption style not found; creating a fallback style.");
                    captionStyle = new StyleSheet();
                    captionStyle.NameU = "Caption";

                    // Define a basic character format for the fallback style
                    Aspose.Diagram.Char ch = new Aspose.Diagram.Char();
                    ch.FontName.Value = "Arial";               // Set font name
                    ch.Size.Value = 8;                         // Font size (points, converted as needed)
                    ch.Style.Value = StyleValue.Italic;        // Apply italic style
                    ch.Color.Value = "#808080";                // Set text color
                    captionStyle.Chars.Add(ch);

                    // Add the new style to the diagram's style collection
                    diagram.StyleSheets.Add(captionStyle);
                }

                // Apply the Caption style to every non‑deleted shape on page five
                foreach (Shape shape in pageFive.Shapes)
                {
                    // Skip shapes that are marked as deleted
                    if (shape.Del == BOOL.True) continue;

                    // Apply the style to text, line, and fill aspects of the shape
                    shape.TextStyle = captionStyle;
                    shape.LineStyle = captionStyle;
                    shape.FillStyle = captionStyle;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
