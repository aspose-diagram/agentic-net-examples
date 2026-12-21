using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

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
                // Set header text to the document title (centered)
                diagram.HeaderFooter.HeaderCenter = diagram.DocumentProps.Title ?? string.Empty;

                // Set footer text to display page number and total pages (right side)
                diagram.HeaderFooter.FooterRight = "Page &p of &P";

                // Configure header and footer margins (in inches)
                diagram.HeaderFooter.HeaderMargin.Value = 0.5;
                diagram.HeaderFooter.FooterMargin.Value = 0.5;

                // Configure header/footer font
                var headerFooterFont = diagram.HeaderFooter.HeaderFooterFont;
                headerFooterFont.FaceName = "Arial";
                headerFooterFont.Height = 12;          // Font size in points
                headerFooterFont.Weight = 700;        // Bold weight
                headerFooterFont.Italic = BOOL.False;
                headerFooterFont.Underline = BOOL.False;
                headerFooterFont.StrikeOut = BOOL.False;

                // Set header/footer text color
                diagram.HeaderFooter.HeaderFooterColor = Color.Black;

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