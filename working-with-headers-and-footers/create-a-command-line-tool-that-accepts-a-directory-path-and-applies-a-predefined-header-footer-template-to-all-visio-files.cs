using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input and output folder paths
        string inputFolder = "input";
        string outputFolder = "output";

        // Header/footer template strings
        string headerLeft = "Company Confidential";
        string headerCenter = "Document Title";
        string headerRight = "Date: &d";
        string footerLeft = "Prepared by: John Doe";
        string footerCenter = "";
        string footerRight = "Page &p of &P";

        // Header/footer margins (in inches)
        double headerMargin = 0.25;
        double footerMargin = 0.25;

        // Header/footer font settings
        string fontFace = "Arial";
        int fontWeight = 700; // Bold
        // Height uses a negative integer mapping (desired point size * -1.333, rounded)
        int fontHeight = -13; // Approx. 10pt
        BOOL fontItalic = BOOL.False;
        BOOL fontUnderline = BOOL.False;

        // Header/footer color
        Aspose.Drawing.Color fontColor = Aspose.Drawing.Color.FromArgb(0, 0, 0);

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Process each Visio file in the input folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");
        foreach (string inputPath in visioFiles)
        {
            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Apply header text
                    diagram.HeaderFooter.HeaderLeft = headerLeft;
                    diagram.HeaderFooter.HeaderCenter = headerCenter;
                    diagram.HeaderFooter.HeaderRight = headerRight;

                    // Apply footer text
                    diagram.HeaderFooter.FooterLeft = footerLeft;
                    diagram.HeaderFooter.FooterCenter = footerCenter;
                    diagram.HeaderFooter.FooterRight = footerRight;

                    // Set margins
                    diagram.HeaderFooter.HeaderMargin.Value = headerMargin;
                    diagram.HeaderFooter.FooterMargin.Value = footerMargin;

                    // Configure font
                    diagram.HeaderFooter.HeaderFooterFont.FaceName = fontFace;
                    diagram.HeaderFooter.HeaderFooterFont.Weight = fontWeight;
                    diagram.HeaderFooter.HeaderFooterFont.Height = fontHeight;
                    diagram.HeaderFooter.HeaderFooterFont.Italic = fontItalic;
                    diagram.HeaderFooter.HeaderFooterFont.Underline = fontUnderline;

                    // Set font color
                    diagram.HeaderFooter.HeaderFooterColor = fontColor;

                    // Save the modified diagram to the output folder
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}