using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file
        string outputPath = "output.vsdx";
        // Configurable watermark opacity (10% to 90%)
        double watermarkOpacity = 0.5; // Example value; adjust as needed

        // Validate input file existence
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Clamp opacity to allowed range (0.1 = 10%, 0.9 = 90%)
        if (watermarkOpacity < 0.1) watermarkOpacity = 0.1;
        if (watermarkOpacity > 0.9) watermarkOpacity = 0.9;

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Work with the first page
            Page page = diagram.Pages[0];

            // Retrieve page dimensions (in inches)
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

            // Center position for the watermark
            double pinX = pageWidth / 2.0;
            double pinY = pageHeight / 2.0;

            // Add a full‑page text shape as the watermark
            // Parameters: pinX, pinY, width, height, text, fontName, fontColor, fontSize (in inches)
            Shape watermarkShape = page.AddText(pinX, pinY, pageWidth, pageHeight,
                "CONFIDENTIAL", "Calibri", "#808080", 0.25);

            // Set fill foreground transparency to simulate opacity
            // Transparency = 1 - opacity (0 = opaque, 1 = fully transparent)
            double transparency = 1.0 - watermarkOpacity;
            watermarkShape.Fill.FillForegndTrans.Value = transparency;

            // Optionally set a simple shadow to make the watermark more visible
            watermarkShape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;
            watermarkShape.Fill.ShdwForegnd.Value = "#000000";
            watermarkShape.Fill.ShdwForegndTrans.Value = 0.5; // 50% shadow transparency

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}