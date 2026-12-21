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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define which pages (zero‑based indices) should receive the custom border
        int[] selectedPageIndices = new int[] { 0, 2 }; // example: first and third pages

        // Define border style parameters
        double lineWeight = 2.0; // thickness in points
        // Dash pattern is set via LinePatternValue.Dash

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Create a new stylesheet that defines the border line style
            StyleSheet borderStyle = new StyleSheet();
            borderStyle.ID = diagram.StyleSheets.Count + 1;
            borderStyle.Name = "CustomPageBorder";

            // Configure line pattern (dashed) and thickness
            borderStyle.Line.LinePattern.Value = LinePatternValue.Dash;
            borderStyle.Line.LineWeight.Value = lineWeight;

            // Optionally set a line color (e.g., black)
            borderStyle.Line.LineColor.Value = "#000000";

            // Add the stylesheet to the document
            diagram.StyleSheets.Add(borderStyle);

            // Apply the stylesheet to each selected page
            foreach (int pageIndex in selectedPageIndices)
            {
                // Ensure the page index is within range
                if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
                {
                    Console.Error.WriteLine($"Page index out of range: {pageIndex}");
                    continue;
                }

                // Retrieve the page
                Page page = diagram.Pages[pageIndex];

                // Apply the line, fill, and text styles (using the same stylesheet ID for all)
                page.ApplyStyle(borderStyle.ID, borderStyle.ID, borderStyle.ID);
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}