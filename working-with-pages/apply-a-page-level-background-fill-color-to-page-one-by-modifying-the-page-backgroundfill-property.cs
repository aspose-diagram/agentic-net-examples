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

            // Get the first page (page one)
            Page page = diagram.Pages[0];

            // Create a new stylesheet for the background fill
            StyleSheet bgStyle = new StyleSheet();

            // Assign a unique ID for the stylesheet
            bgStyle.ID = diagram.StyleSheets.Count + 1;

            // Set solid fill pattern
            bgStyle.Fill.FillPattern.Value = 1; // Solid fill

            // Set the desired background color (hex format)
            bgStyle.Fill.FillForegnd.Value = "#FFCC00"; // Example color

            // Add the stylesheet to the diagram
            diagram.StyleSheets.Add(bgStyle);

            // Apply the stylesheet to the page (line, fill, text styles)
            page.ApplyStyle(bgStyle.ID, bgStyle.ID, bgStyle.ID);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}