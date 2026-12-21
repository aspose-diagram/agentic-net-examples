using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Get all Visio files in the folder (VSDX format)
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string filePath in diagramFiles)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Set identical header/footer text (optional, can be customized)
                    diagram.HeaderFooter.HeaderLeft = "Header Left";
                    diagram.HeaderFooter.HeaderCenter = "Header Center";
                    diagram.HeaderFooter.HeaderRight = "Header Right";
                    diagram.HeaderFooter.FooterLeft = "Footer Left";
                    diagram.HeaderFooter.FooterCenter = "Footer Center";
                    diagram.HeaderFooter.FooterRight = "Page: &p of &P";

                    // Configure the global header/footer font
                    var headerFooterFont = diagram.HeaderFooter.HeaderFooterFont;
                    headerFooterFont.FaceName = "Arial";          // Font family
                    headerFooterFont.Height = -16;                // Height (negative value per API convention)
                    headerFooterFont.Weight = 700;                // Bold weight
                    headerFooterFont.Italic = BOOL.False;        // Italic flag
                    headerFooterFont.Underline = BOOL.False;     // Underline flag
                    headerFooterFont.StrikeOut = BOOL.False;     // Strikeout flag

                    // Save the modified diagram, overwriting the original file
                    diagram.Save(filePath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}