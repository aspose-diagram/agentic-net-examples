using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page to add a diagonal watermark
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Center position for the watermark shape
                    double pinX = pageWidth / 2.0;
                    double pinY = pageHeight / 2.0;

                    // Font size in inches (36 points = 0.5 inches)
                    double fontSizeInches = 36.0 / 72.0;

                    // Add a full‑page text shape that will serve as the watermark
                    // Overload includes font name, font color (hex), and font size
                    Shape watermark = page.AddText(pinX, pinY, pageWidth, pageHeight,
                        "Watermark", "Calibri", "#808080", fontSizeInches);

                    // Rotate the text 45 degrees (Aspose expects radians)
                    watermark.TextXForm.TxtAngle.Value = Math.PI / 4;

                    // Set the text background transparency to achieve 30% opacity (70% transparent)
                    watermark.TextBlock.TextBkgndTrans.Value = 0.7;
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