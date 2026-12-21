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

        // Index of the page whose background will be changed (0‑based)
        int pageIndex = 0;

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the requested page index is valid
                if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
                {
                    Console.Error.WriteLine($"Page index {pageIndex} is out of range.");
                    return;
                }

                // Retrieve the target page
                Page page = diagram.Pages[pageIndex];

                // Create a new style sheet for the background color
                StyleSheet bgStyle = new StyleSheet();

                // Set a solid fill pattern
                bgStyle.Fill.FillPattern.Value = 1; // Solid fill

                // Set the fill foreground color to light gray (#D3D3D3)
                bgStyle.Fill.FillForegnd.Value = "#D3D3D3";

                // Add the style sheet to the diagram's collection
                diagram.StyleSheets.Add(bgStyle);

                // Apply the style sheet to the page (character, line, and fill)
                page.ApplyStyle(bgStyle.ID, bgStyle.ID, bgStyle.ID);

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