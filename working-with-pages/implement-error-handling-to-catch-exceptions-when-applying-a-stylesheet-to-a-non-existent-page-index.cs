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

        // Guard: ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Target page index (intentionally set to a value that may be out of range)
        int targetPageIndex = 10;

        try
        {
            // Load the Visio diagram inside a using block (mandatory pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new stylesheet and assign a unique ID
                StyleSheet style = new StyleSheet();
                style.ID = diagram.StyleSheets.Count + 1;

                // Configure line color for the stylesheet (read-only Line property, modify its members)
                style.Line.LineColor.Value = "#FF0000"; // Red line color

                // Add the stylesheet to the diagram
                diagram.StyleSheets.Add(style);

                // Attempt to retrieve the page at the specified index
                // This may throw an exception if the index is invalid
                Page page;
                try
                {
                    page = diagram.Pages[targetPageIndex];
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to retrieve page at index {targetPageIndex}: {ex.Message}");
                    return;
                }

                // Apply the stylesheet to the page
                // ApplyStyle takes three style IDs: line, fill, and text
                page.ApplyStyle(style.ID, style.ID, style.ID);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                Console.WriteLine("Stylesheet applied and diagram saved successfully.");
            }
        }
        catch (Exception ex)
        {
            // Handle any errors that occur during loading, styling, or saving
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}