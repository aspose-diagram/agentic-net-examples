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
                // Create a stylesheet for the light gray background
                StyleSheet bgStyle = new StyleSheet();
                // Assign a unique ID based on existing styles
                bgStyle.ID = diagram.StyleSheets.Count + 1;
                // Set solid fill pattern
                bgStyle.Fill.FillPattern.Value = 1;
                // Set light gray fill color
                bgStyle.Fill.FillForegnd.Value = "#D3D3D3";
                // Add the stylesheet to the diagram
                diagram.StyleSheets.Add(bgStyle);

                // Apply the stylesheet to every page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    page.ApplyStyle(bgStyle.ID, bgStyle.ID, bgStyle.ID);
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