using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the document title and version (fallback to empty strings if null)
                string title = diagram.DocumentProps.Title ?? string.Empty;
                string version = diagram.Version ?? string.Empty;

                // Compose the footer watermark text (e.g., "My Diagram v1.0")
                string footerText = $"{title} v{version}";

                // Set the centered footer text
                diagram.HeaderFooter.FooterCenter = footerText;

                // Adjust the distance of the footer from the bottom edge (in inches)
                diagram.HeaderFooter.FooterMargin.Value = 0.2;

                // Configure the footer font appearance
                var footerFont = diagram.HeaderFooter.HeaderFooterFont;
                footerFont.FaceName = "Arial";   // Font family
                footerFont.Height = 12;          // Font size in points
                footerFont.Weight = 700;         // 700 = bold
                footerFont.Underline = BOOL.False; // No underline

                // Set the footer text color to a light gray
                diagram.HeaderFooter.HeaderFooterColor = Color.FromArgb(200, 200, 200);
                
                // Save the modified diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}