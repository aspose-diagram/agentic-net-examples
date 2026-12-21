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

        // Define a user‑defined color palette (hex strings)
        string[] palette = new string[] { "#FF0000", "#00FF00", "#0000FF", "#FFA500", "#800080" };

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page to add a watermark with a palette color
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    var page = diagram.Pages[i];

                    // Determine page dimensions
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Choose a color from the palette based on page index
                    string watermarkColor = palette[i % palette.Length];

                    // Add watermark text that covers the full page
                    // Parameters: pinX, pinY, width, height, text, fontName, fontColor, fontSize
                    page.AddText(0, 0, pageWidth, pageHeight, "Watermark", "Calibri", watermarkColor, 0.25);
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}