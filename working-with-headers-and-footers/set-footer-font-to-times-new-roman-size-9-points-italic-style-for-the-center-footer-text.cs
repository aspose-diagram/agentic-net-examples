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
                // Set center footer text (optional placeholder)
                diagram.HeaderFooter.FooterCenter = "Center Footer Text";

                // Configure footer font: Times New Roman, 9pt, italic
                HeaderFooterFont footerFont = diagram.HeaderFooter.HeaderFooterFont;
                footerFont.FaceName = "Times New Roman";

                // Height uses negative value conversion: (points * -1.333) rounded
                footerFont.Height = -12; // Approx. 9pt

                // Set italic style
                footerFont.Italic = BOOL.True;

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