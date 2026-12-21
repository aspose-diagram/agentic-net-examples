using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output diagram paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // User preferences for the watermark
        string watermarkText = "Sample Watermark";
        string fontName = "Calibri";
        double fontSizePoints = 24; // size in points
        double fontSizeInches = fontSizePoints / 72.0; // convert points to inches
        // Combine desired styles (Bold and Italic as an example)
        StyleValue fontStyle = StyleValue.Bold | StyleValue.Italic;
        // Watermark color (light gray)
        string fontColor = "#A5A5A5";

        try
        {
            // Load the diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages to add/modify watermark
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Calculate page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Center position for the watermark
                    double pinX = pageWidth / 2.0;
                    double pinY = pageHeight / 2.0;

                    // Add watermark text covering the full page area
                    // This overload returns a Shape object
                    Shape watermarkShape = page.AddText(pinX, pinY, pageWidth, pageHeight, watermarkText, fontName, fontColor, fontSizeInches);

                    // Apply font style to the first character (the whole text)
                    if (watermarkShape.Chars.Count > 0)
                    {
                        // Set font name (already set by AddText, but ensure)
                        watermarkShape.Chars[0].FontName.Value = fontName;
                        // Set font size (in inches)
                        watermarkShape.Chars[0].Size.Value = fontSizeInches;
                        // Apply combined style while preserving any existing style bits
                        watermarkShape.Chars[0].Style.Value |= fontStyle;
                    }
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