using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Create a new stylesheet that will be applied to all pages
                StyleSheet commonStyle = new StyleSheet();

                // Assign a unique ID for the stylesheet
                commonStyle.ID = diagram.StyleSheets.Count + 1;

                // Define character (text) style
                Aspose.Diagram.Char charStyle = new Aspose.Diagram.Char();
                charStyle.IX = 0; // character index
                charStyle.FontName.Value = "Arial";
                charStyle.Color.Value = "#000000"; // Black text
                commonStyle.Chars.Add(charStyle);

                // Define line style by modifying the read‑only Line object
                commonStyle.Line.LineColor.Value = "#FF0000"; // Red line color
                commonStyle.Line.LineWeight.Value = 0.5; // Thin line (in inches)

                // Define fill style by modifying the read‑only Fill object
                commonStyle.Fill.FillForegnd.Value = "#FFFF00"; // Yellow fill

                // Add the stylesheet to the diagram's collection
                diagram.StyleSheets.Add(commonStyle);

                // Iterate over all pages and apply the common stylesheet
                foreach (Page page in diagram.Pages)
                {
                    // Apply the same style IDs for character, line, and fill
                    page.ApplyStyle(commonStyle.ID, commonStyle.ID, commonStyle.ID);
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                // Write any errors that occur during processing
                Console.Error.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}