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

            // Locate the built‑in "Subtitle" style sheet
            StyleSheet subtitleStyle = null;
            foreach (StyleSheet ss in diagram.StyleSheets)
            {
                if (ss.Name == "Subtitle")
                {
                    subtitleStyle = ss;
                    break;
                }
            }

            if (subtitleStyle == null)
            {
                Console.Error.WriteLine("Subtitle style sheet not found in the diagram.");
                // Continue without applying style
            }

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Retrieve plain text of the shape
                    string text = shape.Text.Value.ToString();

                    // Check if text starts with a numeric character (after trimming leading whitespace)
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        string trimmed = text.TrimStart();
                        if (trimmed.Length > 0 && char.IsDigit(trimmed[0]))
                        {
                            // Apply the Subtitle style to the shape's text if the style was found
                            if (subtitleStyle != null)
                            {
                                shape.TextStyle = subtitleStyle;
                            }
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}