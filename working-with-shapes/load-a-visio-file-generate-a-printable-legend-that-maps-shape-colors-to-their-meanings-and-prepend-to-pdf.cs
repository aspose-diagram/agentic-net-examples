using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output PDF file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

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
                // Collect unique fill foreground colors and assign placeholder meanings
                var colorMap = new Dictionary<string, string>();
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Get fill foreground color (hex string like "#FF0000")
                        string color = shape.Fill?.FillForegnd?.Value;
                        if (string.IsNullOrWhiteSpace(color))
                            continue;

                        if (!colorMap.ContainsKey(color))
                        {
                            // Placeholder meaning – can be customized as needed
                            colorMap[color] = $"Meaning of {color}";
                        }
                    }
                }

                // Create a new page for the legend
                Page legendPage = new Page();
                // Add the legend page to the diagram (added at the end)
                diagram.Pages.Add(legendPage);

                // Layout parameters for the legend (in inches)
                double startX = 1.0;          // left margin
                double startY = 9.0;          // top position
                double boxSize = 0.5;         // size of color swatch
                double spacingY = 0.7;        // vertical spacing between entries
                double textOffsetX = 0.7;     // offset for text next to swatch

                // Add title text shape
                Shape titleShape = legendPage.AddText(startX, startY + spacingY, 5.0, 0.5, "Legend");
                // Set title font size (points)
                if (titleShape.Chars.Count > 0)
                    titleShape.Chars[0].Size.Value = 14.0;

                // Position for the first legend entry
                double currentY = startY;

                // Create legend entries for each collected color
                foreach (var kvp in colorMap)
                {
                    string colorValue = kvp.Key;
                    string meaning = kvp.Value;

                    // Draw a solid rectangle as the color swatch
                    long rectId = legendPage.DrawRectangle(startX, currentY, startX + boxSize, currentY - boxSize);
                    Shape rectShape = legendPage.Shapes.GetShape(rectId);
                    rectShape.Fill.FillForegnd.Value = colorValue;
                    rectShape.Fill.FillPattern.Value = 1; // solid fill

                    // Add text describing the meaning
                    Shape textShape = legendPage.AddText(startX + textOffsetX, currentY, 4.0, 0.3, meaning);
                    if (textShape.Chars.Count > 0)
                        textShape.Chars[0].Size.Value = 10.0;

                    // Move down for the next entry
                    currentY -= spacingY;
                }

                // Configure PDF save options for print quality
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                pdfOptions.JpegQuality = 100;

                // Save the diagram (including the legend page) as a PDF
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}