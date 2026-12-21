using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Work with the active page (the page that is currently displayed).
                Page page = diagram.ActivePage;

                // Retrieve the page dimensions (in inches).
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Calculate the center point of the page where the watermark will be placed.
                double pinX = pageWidth / 2.0;
                double pinY = pageHeight / 2.0;

                // Define watermark appearance.
                string watermarkText = "CONFIDENTIAL";
                string fontName = "Calibri";
                string fontColor = "#a5a5a5";
                double fontSize = 0.5; // Size in inches.

                // Add a text shape that spans the full page. This shape will act as the watermark.
                Shape watermarkShape = page.AddText(pinX, pinY, pageWidth, pageHeight,
                    watermarkText, fontName, fontColor, fontSize);

                // Set the watermark opacity (0.0 = fully opaque, 1.0 = fully transparent).
                watermarkShape.Fill.FillForegndTrans.Value = 0.5; // 50% transparent.

                // Rotate the watermark to create a diagonal effect.
                watermarkShape.XForm.Angle.Value = 45.0;

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Watermark added successfully. Saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}