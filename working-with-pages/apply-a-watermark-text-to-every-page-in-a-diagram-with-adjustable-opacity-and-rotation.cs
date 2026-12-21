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

        // Watermark settings
        string watermarkText = "CONFIDENTIAL";
        string fontName = "Arial";
        string fontColor = "#C0C0C0"; // Light gray
        double fontSizePoints = 72; // Points
        double opacity = 0.2; // 0.0 = fully opaque, 1.0 = fully transparent
        double rotationDegrees = 45; // Rotation angle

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
                // Iterate over each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Calculate center position for the watermark shape
                    double pinX = pageWidth / 2.0;
                    double pinY = pageHeight / 2.0;

                    // Add a full‑page text shape as the watermark
                    Shape watermarkShape = page.AddText(
                        pinX: pinX,
                        pinY: pinY,
                        width: pageWidth,
                        height: pageHeight,
                        text: watermarkText);

                    // Clear any existing text runs and add the watermark text
                    watermarkShape.Text.Value.Clear();
                    watermarkShape.Text.Value.Add(new Txt(watermarkText));

                    // Configure character formatting (font name, color, size)
                    watermarkShape.Chars.Clear();
                    Aspose.Diagram.Char ch = new Aspose.Diagram.Char();
                    ch.IX = 0; // character index
                    ch.FontName.Value = fontName;
                    ch.Color.Value = fontColor;
                    // Convert points to inches (1 point = 1/72 inch)
                    ch.Size.Value = fontSizePoints / 72.0;
                    watermarkShape.Chars.Add(ch);

                    // Apply rotation to the watermark shape (degrees)
                    watermarkShape.XForm.Angle.Value = rotationDegrees;

                    // Apply opacity to the shape's fill (foreground transparency)
                    watermarkShape.Fill.FillForegndTrans.Value = opacity;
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