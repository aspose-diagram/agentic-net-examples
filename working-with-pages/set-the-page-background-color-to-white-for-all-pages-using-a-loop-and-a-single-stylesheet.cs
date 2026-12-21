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
                // Create a single stylesheet for white background
                StyleSheet whiteStyle = new StyleSheet();
                // Assign a unique ID
                whiteStyle.ID = diagram.StyleSheets.Count + 1;
                // Set solid fill pattern
                whiteStyle.Fill.FillPattern.Value = 1;
                // Set fill foreground color to white
                whiteStyle.Fill.FillForegnd.Value = "#FFFFFF";

                // Add the stylesheet to the diagram
                diagram.StyleSheets.Add(whiteStyle);

                // Apply the stylesheet to every page
                foreach (Page page in diagram.Pages)
                {
                    // Apply the style to the page (character, paragraph, and shape styles)
                    page.ApplyStyle(whiteStyle.ID, whiteStyle.ID, whiteStyle.ID);
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}