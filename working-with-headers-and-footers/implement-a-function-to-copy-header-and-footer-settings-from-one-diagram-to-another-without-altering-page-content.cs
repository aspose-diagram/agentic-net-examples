using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram (source of header/footer) and target diagram (receives settings)
        string inputPath = "source.vsdx";
        string secondPath = "target.vsdx";
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load source diagram
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Load target diagram
                using (Diagram targetDiagram = new Diagram(secondPath))
                {
                    // Copy header text
                    targetDiagram.HeaderFooter.HeaderLeft = sourceDiagram.HeaderFooter.HeaderLeft;
                    targetDiagram.HeaderFooter.HeaderCenter = sourceDiagram.HeaderFooter.HeaderCenter;
                    targetDiagram.HeaderFooter.HeaderRight = sourceDiagram.HeaderFooter.HeaderRight;

                    // Copy footer text
                    targetDiagram.HeaderFooter.FooterLeft = sourceDiagram.HeaderFooter.FooterLeft;
                    targetDiagram.HeaderFooter.FooterCenter = sourceDiagram.HeaderFooter.FooterCenter;
                    targetDiagram.HeaderFooter.FooterRight = sourceDiagram.HeaderFooter.FooterRight;

                    // Copy margins
                    targetDiagram.HeaderFooter.HeaderMargin.Value = sourceDiagram.HeaderFooter.HeaderMargin.Value;
                    targetDiagram.HeaderFooter.FooterMargin.Value = sourceDiagram.HeaderFooter.FooterMargin.Value;

                    // Copy font settings
                    var srcFont = sourceDiagram.HeaderFooter.HeaderFooterFont;
                    var tgtFont = targetDiagram.HeaderFooter.HeaderFooterFont;
                    tgtFont.FaceName = srcFont.FaceName;
                    tgtFont.Height = srcFont.Height;
                    tgtFont.Weight = srcFont.Weight;
                    tgtFont.Italic = srcFont.Italic;
                    tgtFont.Underline = srcFont.Underline;

                    // Copy header/footer color
                    targetDiagram.HeaderFooter.HeaderFooterColor = sourceDiagram.HeaderFooter.HeaderFooterColor;

                    // Save the modified target diagram
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}