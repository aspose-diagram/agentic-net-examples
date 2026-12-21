using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the corporate text background color palette (hex strings)
        string[] corporatePalette = new string[]
        {
            "#FFFFFF", // White
            "#FF0000", // Red
            "#00FF00", // Green
            "#0000FF"  // Blue
        };

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each shape on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Retrieve the text background color value (if any)
                    string bgColor = null;
                    if (shape.TextBlock != null && shape.TextBlock.TextBkgnd != null)
                        bgColor = shape.TextBlock.TextBkgnd.Value;

                    // If there is no background color defined, treat it as non‑compliant
                    if (string.IsNullOrWhiteSpace(bgColor))
                    {
                        Console.WriteLine($"Page ID {page.ID}, Shape ID {shape.ID}: Text background color is not set.");
                        continue;
                    }

                    // Check whether the background color matches one of the corporate palette entries
                    bool isCompliant = false;
                    for (int i = 0; i < corporatePalette.Length; i++)
                    {
                        if (string.Equals(bgColor, corporatePalette[i], StringComparison.OrdinalIgnoreCase))
                        {
                            isCompliant = true;
                            break;
                        }
                    }

                    // Report non‑compliant colors
                    if (!isCompliant)
                    {
                        Console.WriteLine($"Page ID {page.ID}, Shape ID {shape.ID}: Text background color '{bgColor}' is not in the corporate palette.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}